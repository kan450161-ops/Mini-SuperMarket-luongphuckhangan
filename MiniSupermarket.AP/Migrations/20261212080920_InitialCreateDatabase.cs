using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau củ & Trái cây xanh", "Rau xanh đạt chuẩn, nông sản sạch và ít bao bì" },
                    { 2, "Đồ uống & Trà thảo mộc", "Trà xanh, nước ép, thức uống lành mạnh và ít đường" },
                    { 3, "Sữa & Chế phẩm hữu cơ", "Sữa tươi, sữa hạt, sữa chua từ nguồn cung sạch" },
                    { 4, "Thực phẩm khô & Ít bao bì", "Gạo lứt, ngũ cốc, bún phở khô đóng gói thân thiện" },
                    { 5, "Chăm sóc nhà cửa sinh học", "Nước rửa chén, nước lau sàn gốc thực vật dễ phân hủy" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8938500010011", 1, 24000m, "Cải bó xôi xanh GreenMart (500g)", 40 },
                    { 2, "8938500010028", 1, 28000m, "Chuối sứ hữu cơ nải (1kg)", 35 },
                    { 3, "8938500010035", 1, 22000m, "Xà lách thủy canh lá xoăn (300g)", 30 },
                    { 4, "8938500010042", 1, 36000m, "Cà chua bi hữu cơ hộp giấy (500g)", 28 },
                    { 5, "8938500020010", 2, 18000m, "Trà xanh thảo mộc không đường chai thủy tinh", 60 },
                    { 6, "8938500020027", 2, 25000m, "Nước ép táo xanh nguyên chất (330ml)", 45 },
                    { 7, "8938500020034", 2, 39000m, "Trà hoa cúc & cam thảo túi lọc giấy (20 gói)", 50 },
                    { 8, "8938500020041", 2, 21000m, "Nước nha đam hạt chia ít đường (350ml)", 42 },
                    { 9, "8938500030017", 3, 42000m, "Sữa hạt óc chó & hạnh nhân GreenMart (1L)", 25 },
                    { 10, "8938500030024", 3, 34000m, "Sữa tươi thanh trùng ít đường (900ml)", 38 },
                    { 11, "8938500030031", 3, 31000m, "Sữa chua ăn vị tự nhiên không chất bảo quản (lốc 4 hộp)", 44 },
                    { 12, "8938500030048", 3, 46000m, "Sữa yến mạch nguyên chất hộp giấy xanh (1L)", 22 },
                    { 13, "8938500040014", 4, 65000m, "Gạo lứt tím than túi giấy (2kg)", 50 },
                    { 14, "8938500040021", 4, 89000m, "Hạt điều rang muối vỏ lụa hũ thủy tinh (250g)", 32 },
                    { 15, "8938500040038", 4, 35000m, "Bún gạo lứt hữu cơ gói giấy (500g)", 48 },
                    { 16, "8938500040045", 4, 54000m, "Yến mạch cán dẹt nguyên cám (500g)", 36 },
                    { 17, "8938500050011", 5, 48000m, "Nước rửa chén chiết xuất bồ hòn (800ml)", 30 },
                    { 18, "8938500050028", 5, 59000m, "Nước lau sàn tinh dầu sả chanh sinh học (1L)", 27 },
                    { 19, "8938500050035", 5, 82000m, "Nước giặt dịu nhẹ gốc thực vật túi refill (1.5L)", 24 },
                    { 20, "8938500050042", 5, 26000m, "Miếng rửa chén xơ mướp tự nhiên (combo 3 miếng)", 55 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
