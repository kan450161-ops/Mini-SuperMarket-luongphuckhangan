/*
 * Ho ten sinh vien: Luong Phuc Khang An
 * Ma sinh vien: 2124110257
 * Mo ta: Cac lop DTO phuc vu nghiep vu thanh toan gio hang POS (Buoi 5 - Tiet 5)
 */
namespace MiniSupermarket.API.Models
{
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
