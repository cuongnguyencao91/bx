# PROJECT OVERVIEW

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
- State Management: Service-based state hoặc NgRx (giỏ hàng dùng `CartService` + localStorage).
- UI: Dựa trên `index.html` static để tạo Component.

# FEATURE REQUIREMENTS: PRODUCT & PURCHASE

## Feature 1: Product Display

- **Backend**: API `GET /api/products`, EF Core bảng Products (Id, Name, Price, ImageUrl, Description).
- **Frontend**: `ProductService`, `ProductListComponent` (grid, CSS từ bản static).

## Feature 2: Shopping & Checkout

- **Backend**: API `POST /api/orders`, bảng Orders/OrderItems, tổng tiền tính server.
- **Frontend**: `CartService` (localStorage), nút "Mua ngay" gọi `addToCart()`, trang Checkout với "Xác nhận đơn hàng".

# HƯỚNG DẪN CHẠY

- Backend: mở `backend/BlueTech.sln`, chạy project `BlueTech.Api` (HTTP `http://localhost:5185`).
- Frontend: `cd frontend` → `npm start` (proxy `/api` → backend).
- Migration EF: khi đã cài SDK, có thể thay `EnsureCreated` bằng `dotnet ef migrations add InitialCreate -p src/BlueTech.Infrastructure -s src/BlueTech.Api` rồi `dotnet ef database update`.
