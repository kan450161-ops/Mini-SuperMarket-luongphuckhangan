
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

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
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. READ - LẤY DANH SÁCH KHÁCH HÀNG
        // GET: api/customers
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .ToListAsync();

            return Ok(customers);
        }


        // ==========================================
        // 2. READ - LẤY KHÁCH HÀNG THEO ID
        // GET: api/customers/{id}
        // ==========================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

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
        public async Task<IActionResult> Search([FromQuery] string keyword)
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

            var result = await _context.Customers
                .AsNoTracking()
                .Where(c =>
                    c.CustomerName.Contains(keyword)
                    || c.PhoneNumber.Contains(keyword)
                )
                .ToListAsync();

            // Trả về kết quả tìm kiếm
            return Ok(result);
        }


        // ==========================================
        // 4. CREATE - THÊM KHÁCH HÀNG
        // POST: api/customers
        // ==========================================

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            // Data Annotations tự động kiểm tra dữ liệu
            // nhờ thuộc tính [ApiController]

            // Chuẩn hóa dữ liệu đầu vào
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại
            bool isPhoneExists = await _context.Customers.AnyAsync(
                c => c.PhoneNumber == newCustomer.PhoneNumber
            );

            if (isPhoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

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
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);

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
            bool isPhoneExists = await _context.Customers.AnyAsync(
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
            await _context.SaveChangesAsync();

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
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            // Kiểm tra khách hàng có tồn tại không
            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            // Trả về HTTP 204 No Content
            return NoContent();
        }
    }
}
