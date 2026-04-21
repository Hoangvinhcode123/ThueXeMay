# Cấu trúc Project ThueXeMay - Redesigned

```
Thuexemay/
│
├── Controllers/
│   ├── AuthController.cs         # Đăng nhập/đăng ký với Cookie Auth
│   ├── XeController.cs           # Trang chủ, danh sách xe, đặt xe
│   ├── AdminController.cs        # Dashboard, quản lý đơn (mới)
│   ├── DonDatXeController.cs     # Quản lý đơn đặt xe
│   └── UserController.cs         # Quản lý người dùng
│
├── Models/
│   ├── Enums.cs                  # TrangThaiXe, TrangThaiDon, PhuongThucTT
│   ├── User.cs                   # Người dùng (với BCrypt hash)
│   ├── XeMay.cs                  # Xe máy (tách riêng)
│   ├── DonDatXe.cs               # Đơn đặt xe (với FK đầy đủ)
│   ├── DanhMucXe.cs              # Danh mục xe
│   ├── ThanhToan.cs              # Thanh toán
│   └── ViewModels/
│       ├── DatXeViewModel.cs     # Form đặt xe
│       ├── TraCuuDonViewModel.cs # Tra cứu đơn
│       └── TrangChuViewModel.cs  # Trang chủ với filter
│
├── Services/
│   ├── AuthService.cs            # BCrypt password hashing
│   ├── IXeService.cs             # Interface xe
│   ├── XeService.cs              # Implementation xe
│   ├── IDonDatXeService.cs       # Interface đơn đặt
│   └── DonDatXeService.cs        # Implementation đơn đặt
│
├── Data/
│   └── AppDbContext.cs           # EF Core DbContext với Fluent API
│
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml        # Layout chính (Tailwind)
│   │   ├── _AdminLayout.cshtml   # Layout admin
│   │   └── _ValidationScriptsPartial.cshtml
│   │
│   ├── Auth/
│   │   ├── Login.cshtml          # Đăng nhập (Tailwind - đẹp)
│   │   ├── Register.cshtml       # Đăng ký
│   │   └── AccessDenied.cshtml   # Không có quyền
│   │
│   ├── Xe/
│   │   ├── TrangChu.cshtml       # Trang chủ (hero + filter + grid)
│   │   ├── DanhSach.cshtml       # Danh sách xe
│   │   ├── DatXe.cshtml          # Form đặt xe (có date picker)
│   │   ├── ChiTiet.cshtml        # Chi tiết xe
│   │   ├── TraCuuDon.cshtml      # Tra cứu đơn bằng SDT
│   │   └── QuanLyXe.cshtml       # Admin quản lý xe
│   │
│   ├── Admin/
│   │   ├── Dashboard.cshtml      # Thống kê tổng quan
│   │   ├── DonDatXe.cshtml       # Quản lý đơn
│   │   └── ThongKe.cshtml        # Báo cáo doanh thu
│   │
│   ├── DonDatXe/
│   │   ├── Index.cshtml          # Danh sách đơn
│   │   ├── Edit.cshtml           # Sửa đơn
│   │   └── Details.cshtml        # Chi tiết đơn
│   │
│   └── User/
│       ├── Index.cshtml          # Danh sách user
│       ├── Create.cshtml         # Thêm user
│       └── Edit.cshtml           # Sửa user
│
├── wwwroot/
│   ├── css/
│   │   └── site.css              # Design system (CSS variables)
│   ├── js/
│   │   ├── site.js               # Common utilities
│   │   └── datXe.js              # Date picker + tính tiền
│   └── img/
│       ├── xe/                   # Ảnh xe
│       └── uploads/              # Upload ảnh
│
├── DesignPatterns/
│   └── AllPatterns.cs            # Factory, Singleton, v.v.
│
├── Migrations/                   # EF Core Migrations
│
├── SeedData.cs                   # Dữ liệu mẫu với BCrypt
├── Program.cs                    # DI Container + Auth setup
├── appsettings.json              # Config
│
├── Dockerfile                    # Multi-stage build
├── docker-compose.yml            # Production stack
├── docker-compose.dev.yml      # Development stack
├── nginx/
│   └── nginx.conf                # Reverse proxy config
│
└── .env.example                  # Environment variables template
```

## Chức năng theo Area

### Public (Không cần đăng nhập)
- `Xe/TrangChu` - Trang chủ + tìm kiếm/filter
- `Xe/DanhSach` - Danh sách xe
- `Xe/BangGia` - Bảng giá
- `Xe/DatXe` - Form đặt xe
- `Xe/TraCuuDon` - Tra cứu đơn bằng SDT
- `Auth/Login` - Đăng nhập
- `Auth/Register` - Đăng ký

### Admin (Cần role Admin)
- `Admin/Dashboard` - Thống kê tổng quan
- `Admin/DonDatXe` - Quản lý đơn đặt
- `Xe/QuanLyXe` - CRUD xe
- `User/*` - Quản lý người dùng

### User đã đăng nhập
- `DonDatXe/LichSu` - Xem lịch sử đơn của mình
- `Auth/Logout` - Đăng xuất

## Database Schema

```
Users (Id, Ten, Email, MatKhauHash, SDT, Avatar, Role, IsActive, NgayTao)
DanhMucXes (Id, TenDanhMuc, Icon, MoTa, IsActive)
XeMays (Id, TenXe, GiaTheoNgay, GiaTheoGio, HinhAnh, MoTa, BienSo, NamSanXuat, TrangThai, DanhMucXeId)
DonDatXes (Id, XeMayId, UserId, TenKhach, SDT, Email, NgayThue, NgayTra, DiaChiNhan, DiaChiTra, TongTien, TrangThai, GhiChu, NgayDat)
ThanhToans (Id, DonDatXeId, SoTien, PhuongThuc, TrangThai, MaGiaoDich, NgayThanhToan)
```

## Key Improvements

1. **Security**: BCrypt password hashing, Cookie Auth, [Authorize] attributes
2. **Database**: FK relationships, proper constraints, enum as string
3. **UX**: TailwindCSS, search/filter, pagination, date picker
4. **Architecture**: Service layer, dependency injection
5. **DevOps**: Docker, docker-compose, nginx
