/*
 * Ho ten sinh vien: Luong Phuc Khang An
 * Ma sinh vien: 2124110257
 * Mo ta: Controller ADO.NET thuc thi Stored Procedure xuat bao cao ca ban
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/reports/revenue-by-cashier
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reportList.Add(MapCashierRevenue(reader));
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.1: GET: api/reports/revenue-by-date-range?fromDate=...&toDate=...
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var start = (fromDate ?? new DateTime(2026, 1, 1)).Date;
            var end = (toDate ?? DateTime.Today).Date.AddDays(1).AddSeconds(-1);

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = start;
                command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = end;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reportList.Add(MapCashierRevenue(reader));
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi sp_GetRevenueByDateRange: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = start.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = end.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.2: GET: api/reports/top5-products
        // =========================================================================
        [HttpGet("top5-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            topProducts.Add(new TopSellingProductDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalQuantitySold"])
                                    : 0,
                                TotalSalesAmount = reader["TotalSalesAmount"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalSalesAmount"])
                                    : 0m
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi sp_GetTop5SellingProducts: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                data = topProducts
            });
        }

        private static CashierRevenueDto MapCashierRevenue(SqlDataReader reader) => new()
        {
            CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
            TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
            TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                ? Convert.ToDecimal(reader["TotalRevenue"])
                : 0m,
            TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                ? Convert.ToInt32(reader["TotalPointsAwarded"])
                : 0
        };
    }
}
