# 🏍️ GoMoTo - Hệ Thống Quản Lý Thuê Xe Máy Toàn Diện

GoMoTo là một nền tảng web hiện đại được xây dựng trên nền tảng **ASP.NET Core 10**, cho phép người dùng đặt thuê xe máy trực tuyến một cách dễ dàng và Admin quản lý toàn bộ vận hành từ kho xe, đơn hàng đến doanh thu.

## ✨ Tính năng nổi bật

### 🌟 Đối với Khách hàng
- **Quy trình đặt xe đa bước (Multi-step Booking)**: Giao diện mượt mà, trực quan giúp khách hàng dễ dàng chọn xe, ngày thuê và phương thức thanh toán.
- **Thanh toán QR Code thông minh**: Tự động tạo mã QR Momo và Ngân hàng (VietQR) kèm nội dung chuyển khoản và số tiền chính xác.
- **Hệ thống điều phối xe thông minh**: Tự động tìm kiếm xe còn trống cùng model khi khách hàng yêu cầu, đảm bảo tối ưu hóa kho xe.
- **Tra cứu đơn hàng**: Khách hàng có thể tra cứu nhanh trạng thái đơn hàng qua Số điện thoại hoặc Mã đơn.

### 🛡️ Đối với Quản trị viên (Admin Panel)
- **Dashboard Thống kê**: Biểu đồ doanh thu và các chỉ số vận hành (tổng đơn, doanh thu tháng, số xe sẵn sàng).
- **Quản lý Đội xe (Inventory)**: Thêm/Sửa/Xóa xe trực tiếp từ giao diện, cập nhật giá và hình ảnh qua URL mà không cần can thiệp vào code.
- **Duyệt đơn & Thanh toán**: Hệ thống quản lý trạng thái đơn hàng chuyên nghiệp (Chờ duyệt -> Đang thuê -> Đã trả). Admin có thể xác nhận nhận tiền chỉ với một nút bấm.
- **Quản lý Người dùng**: Kiểm soát toàn bộ tài khoản nhân viên và khách hàng trên hệ thống.

## 🛠️ Công nghệ sử dụng
- **Backend**: .NET 10 (ASP.NET Core MVC), Entity Framework Core.
- **Frontend**: Razor Pages, Vanilla CSS (Premium Design), FontAwesome 6 (Free).
- **Database**: Microsoft SQL Server 2022.
- **Infrastructure**: Docker, Docker Compose, Nginx (Reverse Proxy).
- **Design Patterns**: Factory Pattern (Khởi tạo xe), Service Layer Pattern.

## 🚀 Hướng dẫn chạy dự án

Dự án đã được đóng gói hoàn toàn trong Docker, bạn chỉ cần một câu lệnh duy nhất để khởi chạy toàn bộ hệ thống (App + Database + Nginx).

### 1. Yêu cầu
- Đã cài đặt [Docker Desktop](https://www.docker.com/products/docker-desktop/).

### 2. Khởi chạy
Mở Terminal tại thư mục gốc của dự án và chạy:
```bash
docker compose up -d --build
```

### 3. Truy cập
- **Website**: [http://localhost:8080](http://localhost:8080)
- **Quản trị viên**: Đăng nhập bằng tài khoản Admin bên dưới.

## 👤 Tài khoản Demo

| Vai trò | Email | Mật khẩu |
| :--- | :--- | :--- |
| **Quản trị viên** | `admin@thuexemay.com` | `Admin@123` |
| **Khách hàng** | `user1@example.com` | `User@123` |

## 📁 Cấu trúc Thư mục Chính
- `Thuexemay/Controllers`: Xử lý điều hướng và logic điều khiển.
- `Thuexemay/Services`: Tầng xử lý nghiệp vụ (Business Logic).
- `Thuexemay/Models`: Định nghĩa các thực thể dữ liệu và ViewModels.
- `Thuexemay/DesignPatterns`: Triển khai các mẫu thiết kế (Factory).
- `Thuexemay/Views`: Giao diện người dùng (Razor Views).

---
*Dự án được thực hiện với mục tiêu tối ưu hóa trải nghiệm người dùng và khả năng mở rộng của hệ thống.*
