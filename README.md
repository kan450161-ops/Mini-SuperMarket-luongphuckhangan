# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)


> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
> **Bài thực hành:** Buổi 3 – Tích hợp SQL Server, EF Core Code-First & Quản lý Khách hàng



---


## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.


---


## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core, SQL Server, LINQ
* **CSDL:** SQL Server với EF Core Code-First và Migrations
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026


---


## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # DbContext và dữ liệu mồi
│   ├── Migrations/                     # Lịch sử thay đổi CSDL
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án
```

🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.
Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.
Chọn mục Startup Project  tích chọn Multiple startup projects.
Thiết lập cột Action cho cả 2 project thành Start:
MiniSupermarket.API  Start
MiniSupermarket.WinForms  Start
Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.
Lưu ý: Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: https://localhost:7257/api/) tại FormCategoryManagement.cs và FormCustomerManagement.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.




||||||||||||||||||||||||||||||||||||||||||||||||||

---

## 🔐 Buổi 2: Bảo mật JWT, Phân quyền & Validation

### 1. Backend (`MiniSupermarket.API`)
- **Xác thực JWT (`AuthController`):** Cung cấp endpoint `POST /api/auth/login`, truy vấn tài khoản từ bảng `Users` và cấp JWT Token:
  - `admin` / `admin@123` (Quyền `Admin`)
  - `manager01` / `manager@123` (Quyền `Admin`)
  - `cashier01` / `cashier@123` (Quyền `Cashier`)
  - `warehouse01` / `wh@123` (Quyền `Warehouse`)
- **Bảo vệ & Phân quyền API (`[Authorize]`):**
  - `CategoriesController`: Yêu cầu đăng nhập, phân quyền riêng `admin-dashboard` (`Admin`) và `staff-pos` (`Admin, Cashier`).
  - `CustomersController`: Cho phép `Admin, Cashier` xem/thêm/sửa/tìm kiếm; chỉ `Admin` được phép xóa (`DELETE`).
- **Validation (Data Annotations):** Ràng buộc dữ liệu đầu vào cho `Customer` (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`).

### 2. WinForms Client (`MiniSupermarket.WinForms`)
- **`FormLogin`:** Màn hình đăng nhập hệ thống, gọi API `/api/auth/login` để lấy JWT Token.
- **`SessionManager`:** Lưu trữ `JwtToken` và `CurrentRole` dùng chung cho toàn ứng dụng.
- **Đính kèm Bearer Token & Phân quyền giao diện:** Cập nhật `FormCategoryManagement` và `FormCustomerManagement` gửi kèm `Authorization: Bearer <token>` khi gọi API; tự động khóa nút Xóa trên `FormCustomerManagement` khi đăng nhập bằng quyền `Cashier`.








## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs
|   └── FormLogin.cs        # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án




## 🗄️ Buổi 3: SQL Server, EF Core Code-First & Quản lý Khách hàng

### 1. Kết nối CSDL
- `SupermarketDbContext` được đăng ký bằng Dependency Injection và sử dụng `UseSqlServer`.
- Chuỗi kết nối `DefaultConnection` được cấu hình trong `appsettings.json`.
- `CategoriesController` và `CustomersController` truy vấn SQL Server bằng EF Core async/await.

### 2. Migration và dữ liệu mồi
- `InitialCreateDatabase` tạo bảng `Categories` và `Products`.
- `AddCustomersTable` tạo bảng `Customers` với khóa chính Identity và nạp 3 khách hàng mẫu.
- `CompleteSixTableSchema` hoàn thiện mô hình 6 bảng:
  - `Users`: tài khoản nhân viên, mật khẩu mã hóa và phân quyền.
  - `Categories`: nhóm hàng và mô tả.
  - `Products`: mã vạch, giá nhập, giá bán, tồn kho, đơn vị và nhóm hàng.
  - `Customers`: thông tin thành viên, SĐT duy nhất và điểm tích lũy.
  - `Orders`: hóa đơn, nhân viên thu ngân, khách hàng và tổng thanh toán.
  - `OrderDetails`: chi tiết sản phẩm, số lượng, đơn giá và thành tiền.
- Cập nhật CSDL bằng lệnh:
  ```powershell
  dotnet-ef database update --project MiniSupermarket.AP/MiniSupermarket.API.csproj
  ```

- `FullSeedData` nạp dữ liệu mồi đầy đủ:
  - `Users`: 15 tài khoản thuộc 3 vai trò.
  - `Categories`: 15 nhóm hàng.
  - `Products`: 20 mặt hàng.
  - `Customers`: 15 khách hàng.
  - `Orders`: 15 hóa đơn.
  - `OrderDetails`: 18 dòng chi tiết.
- `ProductsController` cung cấp thêm `GET /api/products/with-category` để trả về sản phẩm kèm tên nhóm hàng.
- `Product.IsLowStock` cảnh báo tồn kho khi `StockQuantity <= 20`.

### 3. Phân hệ khách hàng
- API `GET`, `POST`, `PUT`, `DELETE` và `GET /api/customers/search` dùng EF Core.
- Tìm kiếm theo tên hoặc số điện thoại; kiểm tra trùng số điện thoại khi thêm/sửa.
- WinForms `FormCustomerManagement` gọi API và đồng bộ dữ liệu trực tiếp với SQL Server.
- `ProductsController` cung cấp CRUD, tìm kiếm và phân quyền theo vai trò.
- `OrdersController` tạo hóa đơn bằng ADO.NET transaction, đồng thời trừ tồn kho và ghi chi tiết đơn.

### 4. Ràng buộc dữ liệu
- `CategoryName`, `Barcode`, `PhoneNumber`, `Username` và `OrderCode` là duy nhất.
- `Products` có CHECK cho giá nhập, giá bán và tồn kho không âm.
- `OrderDetails.Quantity` phải lớn hơn 0.
- `Orders.CustomerId` tham chiếu `Customers`; `OrderDetails` tham chiếu `Orders` và `Products`.

---

## 🖥️ Buổi 4: Kiến trúc Single-Form Shell (`FormMainShell`) & Phân quyền RBAC

### 1. Kiến trúc Single-Form Shell
- **`FormMainShell`** tổ chức giao diện theo mô hình khung đơn (`1280 x 720`):
  - `panelSidebar` (Dock Left, Width `230`): Logo `GreenMart POS`, các nút điều hướng nghiệp vụ và nút `Đăng xuất` ở cuối (`panelUserFooter`).
  - `panelTopHeader` (Dock Top, Height `60`): Hiển thị tiêu đề màn hình đang mở (`lblTitle`) và thông tin nhân viên/vai trò (`lblUserInfo`).
  - `panelMainContent` (Dock Fill): Vùng nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`) thông qua hàm `OpenChildForm(...)` và làm nổi bật nút đang chọn (`HighlightActiveButton`).
- **`FormLogin`** sau khi đăng nhập thành công sẽ lưu `JwtToken`, `CurrentUsername`, `CurrentRole` vào `SessionManager` và mở `FormMainShell`.

### 2. Danh sách các Form con động
- `FormPOS.cs`: Màn hình Bán hàng Quầy POS (quét Barcode, giỏ hàng, tra cứu SĐT khách hàng, tính tiền thừa, thanh toán `F9`).
- `FormCategoryManagement.cs`: Quản lý Danh mục nhóm hàng (CRUD & Tìm kiếm).
- `FormProductManagement.cs`: Quản lý Sản phẩm & Kho hàng (tìm theo mã vạch/tên, lọc danh mục, CRUD).
- `FormCustomerManagement.cs`: Quản lý Khách hàng thân thiết & tích điểm.
- `FormOrderManagement.cs`: Quản lý Đơn hàng & xem chi tiết hóa đơn (dành cho `Admin` và `Cashier`).
- `FormQuickReport.cs`: Báo cáo Doanh thu nhanh theo ngày (Tổng số hóa đơn, Tổng doanh thu, Mặt hàng bán chạy nhất).
- `FormUserManagement.cs`: Quản trị Tài khoản & Phân quyền (tạo tài khoản, đặt lại mật khẩu, khóa/mở khóa).

### 3. Bảng phân quyền 3 vai trò (RBAC 2 lớp: Ẩn nút Sidebar + Kiểm tra cấp Action)

| Vai trò (`Role`) | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormOrderManagement`, `FormQuickReport`, `FormUserManagement` | Toàn quyền hệ thống |
| **Cashier** | `FormPOS` | `FormPOS`, `FormProductManagement`, `FormCustomerManagement`, `FormOrderManagement` | Quản lý danh mục, Báo cáo doanh thu, Quản lý tài khoản, Quyền xóa dữ liệu |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý khách hàng, Quản lý đơn hàng, Báo cáo doanh thu, Quản lý tài khoản |

### 4. API bổ sung cho Buổi 4 (`MiniSupermarket.API`)
- `GET /api/products/barcode/{barcode}`: Tra cứu nhanh sản phẩm theo mã vạch cho màn hình POS.
- `GET /api/orders/daily-report?date=yyyy-MM-dd`: Thống kê nhanh số hóa đơn, doanh thu và mặt hàng bán chạy theo ngày (chỉ `Admin`).
- `UsersController` (`/api/users`, chỉ `Admin`): Lấy danh sách tài khoản, tạo tài khoản mới, đặt lại mật khẩu và khóa/mở khóa tài khoản.

---

## ⚡ Buổi 5: ADO.NET Nâng cao, Stored Procedure & Giao dịch POS Checkout (`SqlTransaction`)

- **Tiết 1 (`Lab05_Tiet1_AdoNet`):** Thực hành `SqlConnection`, `SqlCommand`, `SqlParameter`, `ExecuteScalar()`, `ExecuteNonQuery()` và `ExecuteReader()` trên CSDL `KhangAnGreenMartDb`.
- **Tiết 2 (`AdoProductController` - `/api/ado-products`):**
  - `GET /api/ado-products/barcode/{barcode}`: Tra cứu mã vạch siêu tốc bằng `SqlDataReader` (Connected Mode).
  - `GET /api/ado-products/disconnected-cache`: Nạp dữ liệu đệm bằng `SqlDataAdapter.Fill()` + `DataTable` (Disconnected Mode).
  - `GET /api/ado-products/filter-stock` & `GET /api/ado-products/count-by-category`: Lọc tồn kho thấp và thống kê theo danh mục.
- **Tiết 3 (`ReportsController` - `/api/reports` & Stored Procedures):**
  - Script `MiniSupermarket.AP/Database/Buoi5_Tiet3_StoredProcedures.sql` tạo `sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange` và `sp_GetTop5SellingProducts`.
  - Thực thi bằng `CommandType.StoredProcedure` + `SqlDataReader` qua `GET /api/reports/revenue-by-cashier`, `revenue-by-date-range` và `top5-products`.
- **Tiết 4 (`Lab05_Tiet1_AdoNet/Exercises/Bai4_Transaction_Rollback.cs`):** Mô phỏng kiểm chứng cơ chế `BeginTransaction()`, `Commit()` và `Rollback()` khi phát sinh lỗi tồn kho.
- **Tiết 5 (`CheckoutController` - `/api/checkout`):**
  - `POST /api/checkout`: Thanh toán POS đa bảng (`Orders` → `OrderDetails` → trừ tồn kho `Products` → cộng điểm `Customers`) bọc kín trong `SqlTransaction` chuẩn ACID, tự động `Rollback()` khi mua vượt tồn kho.
  - `DELETE /api/checkout/cancel/{orderId}`: Hủy hóa đơn, hoàn trả tồn kho và khấu trừ điểm thưởng an toàn trong `SqlTransaction`.

---

👨‍💻 5. Tác giả
Họ tên sinh viên: [Lương Phúc Khang An]
Mã sinh viên: [2124110257]
Lớp học phần: [CCQ2411G]