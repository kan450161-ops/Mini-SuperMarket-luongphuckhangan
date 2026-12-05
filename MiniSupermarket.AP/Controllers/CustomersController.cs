
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniSupermarket.API.Controllers
{
    // ==========================================
    // CONTROLLER QUẢN LÝ KHÁCH HÀNG THÂN THIẾT
    // ==========================================

    [Route("api/[controller]")]
    [ApiController]

    // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    // Áp dụng cho các chức năng GET, POST, PUT, DELETE
    [Authorize(Roles = "Admin,Cashier")]

    public class CustomersController : ControllerBase
    {
        // ==========================================
        // DỮ LIỆU MẪU IN-MEMORY
        // ==========================================

        // Danh sách khách hàng lưu tạm trong bộ nhớ
        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0901122334",
                Address = "Quận 1, TP. HCM",
                RewardPoints = 150,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0918877665",
                Address = "Quận 3, TP. HCM",
                RewardPoints = 50,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0983344556",
                Address = "Quận Gò Vấp, TP. HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Hồng Nhung",
                PhoneNumber = "0988456789",
                Address = "Quận Bình Thạnh, TP. HCM",
                RewardPoints = 520,
                MembershipRank = "Bạch Kim"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Võ Thành Nam",
                PhoneNumber = "0909567890",
                Address = "Quận Phú Nhuận, TP. HCM",
                RewardPoints = 80,
                MembershipRank = "Bạc"
            }
        };


        // ==========================================
        // 1. READ - LẤY DANH SÁCH KHÁCH HÀNG
        // GET: api/customers
        // ==========================================

        [HttpGet]
        public IActionResult GetAll()
        {
            // Trả về toàn bộ danh sách khách hàng
            return Ok(_customers);
        }


        // ==========================================
        // 2. READ - LẤY KHÁCH HÀNG THEO ID
        // GET: api/customers/{id}
        // ==========================================

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            // Tìm khách hàng theo ID
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            // Kiểm tra khách hàng có tồn tại không
            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            // Trả về thông tin khách hàng
            return Ok(customer);
        }


        // ==========================================
        // 3. SEARCH - TÌM KIẾM KHÁCH HÀNG
        // GET: api/customers/search?keyword=...
        // ==========================================

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            // Kiểm tra từ khóa tìm kiếm
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            // Chuẩn hóa từ khóa tìm kiếm
            keyword = keyword.Trim();

            // Tìm kiếm theo tên hoặc số điện thoại
            var result = _customers
                .Where(c =>
                    c.CustomerName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    c.PhoneNumber.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                .ToList();

            // Trả về kết quả tìm kiếm
            return Ok(result);
        }


        // ==========================================
        // 4. CREATE - THÊM KHÁCH HÀNG
        // POST: api/customers
        // ==========================================

        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            // Data Annotations tự động kiểm tra dữ liệu
            // nhờ thuộc tính [ApiController]

            // Chuẩn hóa dữ liệu đầu vào
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại
            bool isPhoneExists = _customers.Any(
                c => c.PhoneNumber == newCustomer.PhoneNumber
            );

            if (isPhoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // Tự động tăng ID
            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            // Thêm khách hàng vào danh sách
            _customers.Add(newCustomer);

            // Trả về HTTP 201 Created
            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer
            );
        }


        // ==========================================
        // 5. UPDATE - CẬP NHẬT KHÁCH HÀNG
        // PUT: api/customers/{id}
        // ==========================================

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updateCustomer)
        {
            // Tìm khách hàng theo ID
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            // Kiểm tra khách hàng có tồn tại không
            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            // Chuẩn hóa dữ liệu đầu vào
            updateCustomer.CustomerName = updateCustomer.CustomerName.Trim();
            updateCustomer.PhoneNumber = updateCustomer.PhoneNumber.Trim();

            // Kiểm tra số điện thoại có thuộc khách hàng khác không
            bool isPhoneExists = _customers.Any(
                c => c.PhoneNumber == updateCustomer.PhoneNumber
                     && c.CustomerId != id
            );

            if (isPhoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã được khách hàng khác sử dụng!"
                });
            }

            // Cập nhật thông tin khách hàng
            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            // Trả về HTTP 204 No Content
            return NoContent();
        }


        // ==========================================
        // 6. DELETE - XÓA KHÁCH HÀNG
        // DELETE: api/customers/{id}
        // ==========================================

        // Chỉ tài khoản có Role = Admin mới được phép xóa
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            // Tìm khách hàng theo ID
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            // Kiểm tra khách hàng có tồn tại không
            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            // Xóa khách hàng khỏi danh sách
            _customers.Remove(customer);

            // Trả về HTTP 204 No Content
            return NoContent();
        }
    }
}
