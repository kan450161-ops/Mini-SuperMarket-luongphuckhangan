using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private readonly IConfiguration _configuration;

        public OrdersController(
            SupermarketDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(d => d.Product)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("with-details")]
        public async Task<IActionResult> GetWithDetails()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints,
                    Details = o.OrderDetails.Select(d => new
                    {
                        d.OrderDetailId,
                        d.ProductId,
                        ProductName = d.Product != null ? d.Product.ProductName : $"SP #{d.ProductId}",
                        d.Quantity,
                        d.UnitPrice,
                        d.LineTotal
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            return order == null
                ? NotFound(new { message = "Không tìm thấy hóa đơn!" })
                : Ok(order);
        }

        [HttpGet("daily-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDailyReport([FromQuery] DateTime? date)
        {
            var targetDate = (date ?? DateTime.Today).Date;
            var nextDate = targetDate.AddDays(1);

            var ordersOnDay = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDate)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(d => d.Product)
                .ToListAsync();

            var totalOrders = ordersOnDay.Count;
            var totalRevenue = ordersOnDay.Sum(o => o.FinalAmount);
            var bestSeller = ordersOnDay
                .SelectMany(o => o.OrderDetails ?? Enumerable.Empty<OrderDetail>())
                .GroupBy(d => d.Product?.ProductName ?? $"SP #{d.ProductId}")
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .FirstOrDefault();

            return Ok(new
            {
                date = targetDate.ToString("yyyy-MM-dd"),
                totalOrders,
                totalRevenue,
                bestSeller = bestSeller == null
                    ? "Chưa có dữ liệu"
                    : $"{bestSeller.ProductName} ({bestSeller.TotalQuantity})"
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return StatusCode(500, new { message = "Chưa cấu hình chuỗi kết nối SQL Server!" });
            }

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                var customerExists = await ExecuteScalarAsync(
                    connection,
                    transaction,
                    "SELECT COUNT(1) FROM Customers WHERE CustomerId = @CustomerId",
                    ("@CustomerId", request.CustomerId));

                if ((int)customerExists == 0)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { message = "Khách hàng không tồn tại!" });
                }

                var groupedDetails = request.Details
                    .GroupBy(d => d.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        Quantity = g.Sum(d => d.Quantity)
                    })
                    .ToList();

                decimal finalAmount = 0;
                var detailRows = new List<(int ProductId, int Quantity, decimal UnitPrice)>();

                foreach (var detail in groupedDetails)
                {
                    await using var productCommand = new SqlCommand(
                        "SELECT SellingPrice, StockQuantity FROM Products WHERE ProductId = @ProductId",
                        connection,
                        transaction);
                    productCommand.Parameters.AddWithValue("@ProductId", detail.ProductId);

                    await using var reader = await productCommand.ExecuteReaderAsync();
                    if (!await reader.ReadAsync())
                    {
                        await reader.CloseAsync();
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            message = $"Sản phẩm ID {detail.ProductId} không tồn tại!"
                        });
                    }

                    var unitPrice = reader.GetDecimal(0);
                    var stockQuantity = reader.GetInt32(1);
                    await reader.CloseAsync();

                    if (stockQuantity < detail.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            message = $"Sản phẩm ID {detail.ProductId} không đủ tồn kho!"
                        });
                    }

                    finalAmount += unitPrice * detail.Quantity;
                    detailRows.Add((detail.ProductId, detail.Quantity, unitPrice));
                }

                var orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
                var totalItems = detailRows.Sum(d => d.Quantity);
                var rewardPoints = (int)(finalAmount / 10000);

                await using var orderCommand = new SqlCommand(
                    @"INSERT INTO Orders
                      (OrderCode, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                      OUTPUT INSERTED.OrderId
                      VALUES (@OrderCode, @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)",
                    connection,
                    transaction);
                orderCommand.Parameters.AddWithValue("@OrderCode", orderCode);
                orderCommand.Parameters.AddWithValue("@CashierUsername", User.Identity?.Name ?? "unknown");
                orderCommand.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                orderCommand.Parameters.AddWithValue("@TotalItems", totalItems);
                orderCommand.Parameters.AddWithValue("@FinalAmount", finalAmount);
                orderCommand.Parameters.AddWithValue("@RewardPoints", rewardPoints);

                var orderId = (int)(await orderCommand.ExecuteScalarAsync())!;

                foreach (var detail in detailRows)
                {
                    await using var detailCommand = new SqlCommand(
                        @"INSERT INTO OrderDetails
                          (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                          VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)",
                        connection,
                        transaction);
                    detailCommand.Parameters.AddWithValue("@OrderId", orderId);
                    detailCommand.Parameters.AddWithValue("@ProductId", detail.ProductId);
                    detailCommand.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    detailCommand.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                    detailCommand.Parameters.AddWithValue("@LineTotal", detail.UnitPrice * detail.Quantity);
                    await detailCommand.ExecuteNonQueryAsync();

                    await using var stockCommand = new SqlCommand(
                        @"UPDATE Products
                          SET StockQuantity = StockQuantity - @Quantity
                          WHERE ProductId = @ProductId AND StockQuantity >= @Quantity",
                        connection,
                        transaction);
                    stockCommand.Parameters.AddWithValue("@ProductId", detail.ProductId);
                    stockCommand.Parameters.AddWithValue("@Quantity", detail.Quantity);

                    if (await stockCommand.ExecuteNonQueryAsync() != 1)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            message = $"Sản phẩm ID {detail.ProductId} không đủ tồn kho!"
                        });
                    }
                }

                await transaction.CommitAsync();
                return CreatedAtAction(nameof(GetById), new { id = orderId }, new
                {
                    orderId,
                    orderCode,
                    totalItems,
                    finalAmount,
                    rewardPoints
                });
            }
            catch (SqlException ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new
                {
                    message = "Không thể tạo hóa đơn trong SQL Server.",
                    detail = ex.Message
                });
            }
        }

        private static async Task<object> ExecuteScalarAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params (string Name, object Value)[] parameters)
        {
            await using var command = new SqlCommand(sql, connection, transaction);
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Name, parameter.Value);
            }

            return (await command.ExecuteScalarAsync())!;
        }
    }

    public class CreateOrderDto
    {
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [MinLength(1)]
        public List<CreateOrderDetailDto> Details { get; set; } = new();
    }

    public class CreateOrderDetailDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
