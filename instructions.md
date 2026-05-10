markdown# PROJECT OVERVIEW
- **Goal**: Chuyển đổi từ website static có sẵn sang hệ thống Web Application quy mô lớn.
- **Tech Stack**: Backend .NET Core 8/9, Frontend Angular (v17+), Database SQL Server/PostgreSQL.
- **Architecture**: 
  - Backend: Clean Architecture (Domain, Application, Infrastructure, WebAPI).
  - Frontend: Angular Modular Design với Smart/Dumb components.

# ARCHITECTURE DETAILS
## 1. Backend (.NET Core - Clean Architecture)
Chia project thành 4 layers:
- **Domain**: Entities (Product, Order), Value Objects, Interfaces.
- **Application**: DTOs, Mapping (AutoMapper), CQRS (MediatR), Interfaces cho Services.
- **Infrastructure**: Implementation của Data Access (EF Core), Repository Pattern, Unit of Work.
- **API**: Controllers, Middleware, Dependency Injection.

## 2. Frontend (Angular)
- Cấu trúc: `src/app/features`, `src/app/core`, `src/app/shared`.
- State Management: Sử dụng Service-based state hoặc NgRx (nếu cần quản lý giỏ hàng phức tạp).
- UI: Dựa trên file HTML/CSS static đã cung cấp để tạo Component.

# FEATURE REQUIREMENTS: PRODUCT & PURCHASE
## Feature 1: Product Display (Hiển thị sản phẩm)
- **Backend**: 
    - Tạo API `GET /api/products` để lấy danh sách sản phẩm từ Database.
    - Setup EF Core Migration để tạo bảng Products (Id, Name, Price, ImageUrl, Description).
- **Frontend**:
    - Tạo `ProductService` để gọi API.
    - Component `ProductListComponent`: Hiển thị grid các sản phẩm (tái sử dụng CSS từ bản static).

## Feature 2: Shopping & Checkout (Mua hàng)
- **Backend**:
    - Tạo API `POST /api/orders` nhận thông tin giỏ hàng và lưu vào bảng Orders/OrderItems.
    - Xử lý logic tính tổng tiền phía Server.
- **Frontend**:
    - `CartService`: Lưu trữ danh sách sản phẩm tạm thời (Local Storage).
    - Tính năng: Khi nhấn "Mua ngay" trên UI static cũ, sẽ trigger hàm `addToCart()` trong Angular.
    - Tạo một trang Checkout đơn giản để bấm "Xác nhận đơn hàng".

# INSTRUCTIONS FOR CURSOR
1. Đọc file `index.html` hiện có để hiểu layout.
2. Khởi tạo cấu trúc thư mục Backend theo Clean Architecture trước.
3. Tạo các Class thực thể (Entities) cho Product và Order.
4. Viết API Controller và tích hợp Swagger.
5. Sau đó, khởi tạo dự án Angular và tạo các Components dựa trên HTML cũ nhưng được bóc tách thành các file `.ts`, `.html`, `.scss`.
6. Đảm bảo code tuân thủ SOLID và có xử lý lỗi (Global Error Handling).