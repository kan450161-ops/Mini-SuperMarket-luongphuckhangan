using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class FullSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bánh kẹo & Đồ ăn vặt", "Snack khoai tây, bánh quy bơ, kẹo trái cây" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước giải khát & Trà", "Nước ngọt lon, nước khoáng thiên nhiên, trà xanh đóng chai" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa & Sản phẩm từ sữa", "Sữa tươi tiệt trùng, sữa đặc, sữa chua ăn, phô mai lát" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, hủ tiếu, phở khô, cháo gói dinh dưỡng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị & Dầu ăn", "Nước mắm cá cơm, hạt nêm, dầu ăn nguyên chất, muối i-ốt" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Đồ hộp & Chế biến sẵn", "Cá hộp sốt cà, thịt heo hầm hộp, pate gan, xúc xích ăn liền" },
                    { 7, "Hóa phẩm tẩy rửa", "Nước giặt xả, nước lau sàn nhà, nước rửa chén, bột tẩy" },
                    { 8, "Chăm sóc cá nhân", "Dầu gội đầu, sữa tắm dưỡng ẩm, kem đánh răng, xà phòng" },
                    { 9, "Đồ gia dụng tiện ích", "Màng bọc thực phẩm, túi rác sinh học, khăn giấy rút, pin tiểu" },
                    { 10, "Rau củ tươi sạch", "Cà chua bi, rau cải xanh, khoai tây, cà rốt Đà Lạt" },
                    { 11, "Thịt tươi & Thủy sản", "Thịt ba chỉ heo, ức gà phi lê, cá phi lê tươi sống" },
                    { 12, "Thực phẩm đông lạnh", "Bánh bao nhân thịt, há cảo hấp, cá viên, bò viên chiên" },
                    { 13, "Cà phê & Ngũ cốc", "Cà phê hòa tan 3in1, bột yến mạch, bột ngũ cốc dinh dưỡng" },
                    { 14, "Văn phòng phẩm mini", "Bút bi bấm, vở viết học sinh, kéo cắt giấy văn phòng" },
                    { 15, "Vật tư đóng gói POS", "Bao xốp quầy thu ngân, giấy in bill nhiệt k80, tem dán nhãn" }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "123 Lê Lợi, Quận 1, TPHCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "45 Điện Biên Phủ, Quận Bình Thạnh, TPHCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", "Lê Minh Trí", "0977345678", 45 });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "102 Quang Trung, Quận Gò Vấp, TPHCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TPHCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TPHCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TPHCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TPHCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, TP. Thủ Đức, TPHCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Quận Tân Phú, TPHCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TPHCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 15, "89 An Dương Vương, Quận 5, TPHCM", "Dương Gia Huy", "Chuẩn", "0977567890" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 57000m, "HD20261001-001", 5, 3 },
                    { 2, "cashier01", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 145000m, "HD20261001-002", 14, 2 },
                    { 3, "cashier02", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 45000m, "HD20261001-003", 4, 10 }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789001", 10000m, "Snack Khoai Tây O'Star Gói 60g", 12500m, 150, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789002", 108000m, "Bánh Quy Bơ Danisa Hộp Thiếc 454g", 135000m, 40, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789003", 12000m, "Kẹo Dẻo Chupa Chups Hương Trái Cây 90g", 15000m, 120, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789004", 43200m, "Bánh Chocopie Orion Hộp 12 Cái", 54000m, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789005", 8000m, "Nước Ngọt Coca Cola Lon 320ml", 10000m, 320, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789006", 4800m, "Nước Khoáng Thiên Nhiên Lavie Chai 500ml", 6000m, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789007", 8800m, "Trà Xanh Không Độ Chai 455ml", 11000m, 180, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789008", 11600m, "Nước Tăng Lực Red Bull Lon 250ml", 14500m, 150, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789009", 27600m, "Sữa Tươi Tiệt Trùng Vinamilk Có Đường 1L", 34500m, 85 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789010", 31200m, "Phô Mai Con Bò Cười Hộp 8 Miếng", 39000m, 60, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789011", 22400m, "Sữa Chua Ăn Vinamilk Có Đường Lốc 4 Hộp", 28000m, 95 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789012", 20800m, "Sữa Đặc Có Đường Ông Thọ Lon 380g", 26000m, 110, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789013", 3600m, "Mì Tôm Hảo Hảo Chua Cay Gói 75g", 4500m, 500, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789014", 6800m, "Phở Bò Đệ Nhất Gói 68g", 8500m, 140, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789015", 11200m, "Mì Trộn Tương Đen Koreno Gói 115g", 14000m, 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789016", 5, 100000m, "Dầu Ăn Simply Nguyên Chất Can 2L", 125000m, 45, "Can" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789017", 24000m, "Nước Mắm Nam Ngư Đệ Nhị Chai 900ml", 30000m, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789018", 28800m, "Hạt Nêm Knorr Từ Thịt Thăn Gói 400g", 36000m, 75, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789019", 6, 15200m, "Cá Nục Sốt Cà Ba Cô Gái Hộp 155g", 19000m, 130, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789020", 7, 23200m, "Nước Rửa Chén Sunlight Chanh Chai 750g", 29000m, 80, "Chai" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Nguyễn Quản Trị", "7676AAAFB027C825BD9ABAB78B234070E702752F625B752E55E55B48E607E358" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Trần Cửa Hàng Trưởng", "324D52EA400E79AE65163F0B369E295C4993D26204C66317EE8E53F31AE003E3", "Admin", "manager01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Lê Thu Ngân 1", "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier01" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 4, "Phạm Thu Ngân 2", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân 3", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier03" },
                    { 6, "Vũ Thu Ngân 4", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier04" },
                    { 7, "Đỗ Thu Ngân 5", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier05" },
                    { 8, "Ngô Thu Ngân 6", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier06" },
                    { 9, "Bùi Thu Ngân 7", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier07" },
                    { 10, "Đặng Thủ Kho 1", true, "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385", "Warehouse", "warehouse01" },
                    { 11, "Trương Thủ Kho 2", true, "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385", "Warehouse", "warehouse02" },
                    { 12, "Lý Kiểm Kê", true, "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385", "Warehouse", "warehouse03" },
                    { 13, "Mai Thu Ngân 8", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier08" },
                    { 14, "Dương Thu Ngân 9", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier09" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { 15, "Hồ Nhân Viên Nghỉ Việc", "CF2D3705A7D1FBAC1A379E63566E40849F10EDE9771EA1FFFDD1A8680F6AB334", "Cashier", "staff_lock" });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 10000m, 1, 5, 1, 10000m },
                    { 2, 12500m, 1, 1, 1, 12500m },
                    { 3, 34500m, 1, 9, 1, 34500m },
                    { 4, 135000m, 2, 2, 1, 135000m },
                    { 5, 10000m, 2, 5, 1, 10000m },
                    { 6, 45000m, 3, 13, 10, 4500m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier02", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 138000m, "HD20261002-001", 13, 4 },
                    { 5, "cashier03", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 69000m, "HD20261002-002", 6, 2 },
                    { 6, "cashier03", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 53500m, "HD20261003-001", 5, 3 },
                    { 7, "cashier04", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 30000m, "HD20261003-002", 3, 5 },
                    { 8, "cashier04", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 155000m, "HD20261004-001", 15, 2 },
                    { 9, "cashier05", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 48500m, "HD20261004-002", 4, 4 },
                    { 10, "cashier05", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 168000m, "HD20261005-001", 16, 6 },
                    { 11, "cashier06", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 36000m, "HD20261005-002", 3, 8 },
                    { 12, "cashier06", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 108000m, "HD20261006-001", 10, 2 },
                    { 13, "cashier07", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 78000m, "HD20261006-002", 7, 3 },
                    { 14, "cashier07", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 125000m, "HD20261007-001", 12, 1 },
                    { 15, "cashier01", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 40000m, "HD20261007-002", 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 7, 138000m, 4, 9, 4, 34500m },
                    { 8, 34500m, 5, 9, 1, 34500m },
                    { 9, 34500m, 5, 9, 1, 34500m },
                    { 10, 53500m, 6, 4, 1, 53500m },
                    { 11, 30000m, 7, 6, 5, 6000m },
                    { 12, 125000m, 8, 16, 1, 125000m },
                    { 13, 30000m, 8, 17, 1, 30000m },
                    { 14, 30000m, 9, 3, 2, 15000m },
                    { 15, 11000m, 9, 7, 1, 11000m },
                    { 16, 108000m, 10, 4, 2, 54000m },
                    { 17, 60000m, 10, 18, 2, 30000m },
                    { 18, 125000m, 14, 16, 1, 125000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau củ & Trái cây xanh", "Rau xanh đạt chuẩn, nông sản sạch và ít bao bì" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ uống & Trà thảo mộc", "Trà xanh, nước ép, thức uống lành mạnh và ít đường" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa & Chế phẩm hữu cơ", "Sữa tươi, sữa hạt, sữa chua từ nguồn cung sạch" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thực phẩm khô & Ít bao bì", "Gạo lứt, ngũ cốc, bún phở khô đóng gói thân thiện" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Chăm sóc nhà cửa sinh học", "Nước rửa chén, nước lau sàn gốc thực vật dễ phân hủy" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "số 1, Lý Tự Trọng, phường 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { "số 2, Nguyễn Huệ, phường 2, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "PhoneNumber", "RewardPoints" },
                values: new object[] { "số 3, Trần Hưng Đạo, phường 3, TP. HCM", "Lê Văn C", "0983344556", 10 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500010011", 19200m, "Cải bó xôi xanh GreenMart (500g)", 24000m, 40, "Bó" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500010028", 22400m, "Chuối sứ hữu cơ nải (1kg)", 28000m, 35, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500010035", 17600m, "Xà lách thủy canh lá xoăn (300g)", 22000m, 30, "Bó" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "8938500010042", 28800m, "Cà chua bi hữu cơ hộp giấy (500g)", 36000m, 28 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500020010", 14400m, "Trà xanh thảo mộc không đường chai thủy tinh", 18000m, 60, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "8938500020027", 20000m, "Nước ép táo xanh nguyên chất (330ml)", 25000m, 45 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500020034", 31200m, "Trà hoa cúc & cam thảo túi lọc giấy (20 gói)", 39000m, 50, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500020041", 16800m, "Nước nha đam hạt chia ít đường (350ml)", 21000m, 42, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "8938500030017", 33600m, "Sữa hạt óc chó & hạnh nhân GreenMart (1L)", 42000m, 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500030024", 27200m, "Sữa tươi thanh trùng ít đường (900ml)", 34000m, 38, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "8938500030031", 24800m, "Sữa chua ăn vị tự nhiên không chất bảo quản (lốc 4 hộp)", 31000m, 44 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500030048", 36800m, "Sữa yến mạch nguyên chất hộp giấy xanh (1L)", 46000m, 22, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500040014", 52000m, "Gạo lứt tím than túi giấy (2kg)", 65000m, 50, "Túi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500040021", 71200m, "Hạt điều rang muối vỏ lụa hũ thủy tinh (250g)", 89000m, 32, "Hũ" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "8938500040038", 28000m, "Bún gạo lứt hữu cơ gói giấy (500g)", 35000m, 48 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500040045", 4, 43200m, "Yến mạch cán dẹt nguyên cám (500g)", 54000m, 36, "Túi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "8938500050011", 38400m, "Nước rửa chén chiết xuất bồ hòn (800ml)", 48000m, 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500050028", 47200m, "Nước lau sàn tinh dầu sả chanh sinh học (1L)", 59000m, 27, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500050035", 5, 65600m, "Nước giặt dịu nhẹ gốc thực vật túi refill (1.5L)", 82000m, 24, "Túi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8938500050042", 5, 20800m, "Miếng rửa chén xơ mướp tự nhiên (combo 3 miếng)", 26000m, 55, "Combo" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Quản trị viên GreenMart", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Nhân viên thu ngân", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Cashier", "cashier" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Nhân viên kho", "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92", "Warehouse", "warehouse" });
        }
    }
}
