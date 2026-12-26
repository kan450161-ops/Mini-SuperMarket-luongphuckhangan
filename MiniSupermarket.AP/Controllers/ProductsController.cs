using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CostPrice,
                    p.SellingPrice,
                    p.StockQuantity,
                    p.Unit,
                    p.CategoryId,
                    CategoryName = p.Category!.CategoryName,
                    p.IsLowStock
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            return product == null
                ? NotFound(new { message = "Không tìm thấy sản phẩm!" })
                : Ok(product);
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không hợp lệ!" });
            }

            var normalized = barcode.Trim();
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Barcode == normalized);

            return product == null
                ? NotFound(new { message = "Không tìm thấy sản phẩm theo mã vạch!" })
                : Ok(product);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            keyword = keyword.Trim();
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p =>
                    p.ProductName.Contains(keyword)
                    || p.Barcode.Contains(keyword))
                .ToListAsync();

            return Ok(products);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == product.Barcode))
            {
                return Conflict(new { message = "Mã vạch đã tồn tại!" });
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product update)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == update.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            if (await _context.Products.AnyAsync(
                    p => p.Barcode == update.Barcode && p.ProductId != id))
            {
                return Conflict(new { message = "Mã vạch đã thuộc về sản phẩm khác!" });
            }

            product.Barcode = update.Barcode;
            product.ProductName = update.ProductName;
            product.CostPrice = update.CostPrice;
            product.SellingPrice = update.SellingPrice;
            product.StockQuantity = update.StockQuantity;
            product.Unit = update.Unit;
            product.CategoryId = update.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
