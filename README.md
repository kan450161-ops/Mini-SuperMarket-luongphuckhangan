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








👨‍💻 5. Tác giả
Họ tên sinh viên: [Lương Phúc Khang An]
Mã sinh viên: [2124110257]
Lớp học phần: [CCQ2411G]