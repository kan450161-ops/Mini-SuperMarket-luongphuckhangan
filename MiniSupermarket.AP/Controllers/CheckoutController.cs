/*
 * Ho ten sinh vien: Luong Phuc Khang An
 * Ma sinh vien: 2124110257
 * Mo ta: API Thanh toan POS da bang & Huy don hang duoc bao ve boi SqlTransaction (ACID)
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // POST: api/checkout
        // =========================================================================
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }

            if (request.Items.Any(i => i.Quantity <= 0))
            {
                return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                    int totalItems = request.Items.Sum(i => i.Quantity);
                    int rewardPoints = (int)(finalAmount / 10000);
                    string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

                    // BƯỚC 1: Tạo hóa đơn tổng thể trong bảng Orders
                    string insertOrderSql = @"
                        INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                        OUTPUT INSERTED.OrderId
                        VALUES (@OrderCode, GETDATE(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)";

                    int orderId;
                    using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                    {
                        cmdOrder.Parameters.Add("@OrderCode", SqlDbType.VarChar, 50).Value = orderCode;
                        cmdOrder.Parameters.Add("@CashierUsername", SqlDbType.NVarChar, 50).Value = request.CashierUsername.Trim();
                        cmdOrder.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId;
                        cmdOrder.Parameters.Add("@TotalItems", SqlDbType.Int).Value = totalItems;
                        cmdOrder.Parameters.Add("@FinalAmount", SqlDbType.Decimal).Value = finalAmount;
                        cmdOrder.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;

                        orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                    }

                    // BƯỚC 2 & 3: Kiểm tra tồn kho, lưu OrderDetails và trừ tồn kho Products
                    foreach (var item in request.Items)
                    {
                        string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                        int currentStock;
                        string productName;

                        using (SqlCommand cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                        {
                            cmdCheck.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;

                            using (SqlDataReader reader = cmdCheck.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                                }
                                currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                productName = reader["ProductName"].ToString() ?? string.Empty;
                            }
                        }

                        if (currentStock < item.Quantity)
                        {
                            throw new InvalidOperationException(
                                $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                        }

                        string insertDetailSql = @"
                            INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";

                        using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                        {
                            cmdDetail.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            cmdDetail.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            cmdDetail.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                            cmdDetail.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = item.UnitPrice;
                            cmdDetail.Parameters.Add("@LineTotal", SqlDbType.Decimal).Value = item.Quantity * item.UnitPrice;
                            cmdDetail.ExecuteNonQuery();
                        }

                        string updateStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity - @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                        {
                            cmdStock.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                            cmdStock.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 4: Cộng điểm tích lũy cho khách hàng
                    if (rewardPoints > 0)
                    {
                        string updatePointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = RewardPoints + @Points
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction))
                        {
                            cmdCustomer.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                            cmdCustomer.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId;
                            cmdCustomer.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 5: Xác nhận lưu vĩnh viễn
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = "Thanh toán hóa đơn POS thành công!",
                        orderId,
                        orderCode,
                        totalItems,
                        finalAmount,
                        rewardPointsAdded = rewardPoints
                    });
                }
                catch (Exception ex)
                {
                    // BƯỚC 6: Hoàn tác toàn bộ dữ liệu khi có lỗi
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                        errorDetail = ex.Message
                    });
                }
            }
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG: DELETE: api/checkout/cancel/{orderId}
        // Hủy đơn hàng, hoàn trả tồn kho & trừ điểm thưởng trong 1 SqlTransaction
        // =========================================================================
        [HttpDelete("cancel/{orderId}")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string getOrderSql = "SELECT CustomerId, RewardPoints FROM Orders WHERE OrderId = @OrderId";
                    int customerId;
                    int pointsToDeduct;

                    using (SqlCommand cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                    {
                        cmdGet.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        using (SqlDataReader reader = cmdGet.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                            }
                            customerId = Convert.ToInt32(reader["CustomerId"]);
                            pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                        }
                    }

                    var itemsToRestore = new List<(int ProductId, int Quantity)>();
                    string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

                    using (SqlCommand cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                    {
                        cmdDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        using (SqlDataReader reader = cmdDetails.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                itemsToRestore.Add((
                                    Convert.ToInt32(reader["ProductId"]),
                                    Convert.ToInt32(reader["Quantity"])
                                ));
                            }
                        }
                    }

                    foreach (var item in itemsToRestore)
                    {
                        string restoreStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity + @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdRestore = new SqlCommand(restoreStockSql, connection, transaction))
                        {
                            cmdRestore.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;
                            cmdRestore.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            cmdRestore.ExecuteNonQuery();
                        }
                    }

                    if (pointsToDeduct > 0)
                    {
                        string deductPointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = CASE
                                WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                ELSE 0
                            END
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction))
                        {
                            cmdDeduct.Parameters.Add("@Pts", SqlDbType.Int).Value = pointsToDeduct;
                            cmdDeduct.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            cmdDeduct.ExecuteNonQuery();
                        }
                    }

                    string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelDetails = new SqlCommand(deleteDetailsSql, connection, transaction))
                    {
                        cmdDelDetails.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        cmdDelDetails.ExecuteNonQuery();
                    }

                    string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelOrder = new SqlCommand(deleteOrderSql, connection, transaction))
                    {
                        cmdDelOrder.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        cmdDelOrder.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                    });
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi Rollback hủy đơn: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                        errorDetail = ex.Message
                    });
                }
            }
        }
    }
}
