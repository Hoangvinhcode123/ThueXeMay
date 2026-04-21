# 📋 CLAUDE.MD — PHÂN TÍCH & NÂNG CẤP TOÀN DIỆN DỰ ÁN THUÊ XE MÁY

> **Dự án:** ThuexeMay — MotoRent  
> **Stack:** ASP.NET Core MVC (.NET 10) + EF Core 10 + SQL Server  
> **Phân tích & thiết kế bởi:** Claude Sonnet 4.6 | 21/04/2026

---

## MỤC LỤC

1. [Tổng quan dự án](#1-tổng-quan)
2. [Phân tích vấn đề](#2-phân-tích-vấn-đề)
3. [Nâng cấp Database](#3-nâng-cấp-database)
4. [Docker & Deploy](#4-docker--deploy)
5. [Security](#5-security)
6. [Tái cấu trúc Code](#6-tái-cấu-trúc-code)
7. [Roadmap](#7-roadmap)
8. [UI/UX — Design System](#8-uiux--design-system)
9. [Source Code — Views](#9-source-code--views)

---
## 1. TỔNG QUAN

### 1.1 Kiến trúc hiện tại

```
Thuexemay/
├── Controllers/
│   ├── AuthController.cs         # Đăng nhập / Đăng ký / Đăng xuất
│   ├── XeController.cs           # CRUD xe + Dashboard Admin
│   ├── DonDatXeController.cs     # Quản lý đơn đặt xe
│   ├── UserController.cs         # Quản lý người dùng
│   └── HomeController.cs
├── Models/
│   ├── User.cs
│   ├── DonDatXe.cs + XeMay.cs   # ⚠️ 2 class cùng 1 file
│   ├── DanhMucXe.cs
│   ├── ThanhToan.cs
│   └── AdminViewModel.cs
├── Data/AppDbContext.cs
├── Views/                        # 30+ Razor views
├── DesignPatterns/AllPatterns.cs # 10 design patterns demo
├── SQL/                          # SQL Server DB Project
├── Migrations/                   # 6 EF Core migrations
├── SeedData.cs
└── Program.cs
```

### 1.2 Stack công nghệ

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| .NET | 10.0 | Mới nhất |
| ASP.NET Core MVC | 10.0 | Pattern MVC chuẩn |
| Entity Framework Core | 10.0.5 | Code-first + Migrations |
| SQL Server | localhost:1433 | Chưa container hóa |
| Bootstrap | 5.3.0 | CDN (sẽ thay bằng CSS thuần) |
| TailwindCSS | CDN | Chỉ dùng ở Login |
| Session | Cookie-based | Chưa có JWT/Identity |

### 1.3 Chức năng hiện có

**Khách hàng:** Trang chủ xe · Danh sách · Bảng giá · Đặt xe · Đăng nhập/Đăng ký  
**Admin:** Dashboard · Quản lý Users/Xe/Đơn · Factory Pattern thêm xe nhanh

---
## 2. PHÂN TÍCH VẤN ĐỀ

### 2.1 Database — Critical

| Mã | Vấn đề | Chi tiết |
|---|---|---|
| DB-01 | **Mật khẩu plaintext** | `MatKhau = "123456"` — không hash, data breach = lộ hết |
| DB-02 | **Thiếu Foreign Key** | `DonDatXe` lưu `TenXe` dạng string thay vì FK đến `XeMay` |
| DB-03 | **DonDatXe thiếu fields** | Không có `NgayThue`, `NgayTra`, `UserId`, `TongTien` |
| DB-04 | **XeMay thiếu fields** | Không có `MoTa`, `BienSo`, `TrangThai`, `DanhMucXeId` FK |
| DB-05 | **ThanhToan không liên kết** | `DonDatXeId` không có `[ForeignKey]`, không có navigation property |
| DB-06 | **Giá dùng INT** | Mất phần thập phân — nên dùng `decimal` |

### 2.2 Security — Critical

| Mã | Vấn đề |
|---|---|
| SEC-01 | Session auth thủ công — không nhất quán CSRF protection |
| SEC-02 | Check quyền bằng `if (role == "Admin")` lặp 15+ lần thay vì `[Authorize]` |
| SEC-03 | SDT không validate format/độ dài — thiếu `[Phone]`, `[MaxLength]` |

### 2.3 UX/UI — Medium/High

| Mã | Vấn đề |
|---|---|
| UI-01 | **3 design system khác nhau** trong cùng project (Bootstrap / Tailwind / CSS thuần) |
| UI-02 | Form đặt xe **không có NgayThue/NgayTra** — không biết thuê từ ngày nào |
| UI-03 | Admin dashboard nghèo nàn — chỉ là table đơn giản |
| UI-04 | Không có search/filter danh sách xe |

### 2.4 Code Quality — Medium

| Mã | Vấn đề |
|---|---|
| CODE-01 | `XeMay` và `DonDatXe` cùng 1 file |
| CODE-02 | Không có Service Layer — business logic trong Controller |
| CODE-03 | `ThanhToan` class trùng tên giữa `Models/` và `DesignPatterns/` |
| CODE-04 | Magic strings khắp nơi — nên dùng enum/constants |

---
## 3. NÂNG CẤP DATABASE

### 3.1 Schema SQL mới

```sql
-- USERS: Thêm BCrypt hash + timestamps
CREATE TABLE [dbo].[Users] (
    [Id]            INT             IDENTITY(1,1) NOT NULL,
    [Ten]           NVARCHAR(100)   NOT NULL,
    [Email]         NVARCHAR(256)   NOT NULL,
    [MatKhauHash]   NVARCHAR(MAX)   NOT NULL,
    [SDT]           NVARCHAR(15)    NULL,
    [Role]          NVARCHAR(20)    NOT NULL DEFAULT 'User',
    [IsActive]      BIT             NOT NULL DEFAULT 1,
    [NgayTao]       DATETIME2       NOT NULL DEFAULT GETDATE(),
    [NgayCapNhat]   DATETIME2       NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Users_Email] UNIQUE ([Email])
);

-- XE_MAY: Thêm đầy đủ fields + FK danh mục
CREATE TABLE [dbo].[XeMays] (
    [Id]            INT             IDENTITY(1,1) NOT NULL,
    [TenXe]         NVARCHAR(100)   NOT NULL,
    [GiaTheoNgay]   DECIMAL(18,0)   NOT NULL,
    [GiaTheoGio]    DECIMAL(18,0)   NULL,
    [HinhAnh]       NVARCHAR(500)   NOT NULL DEFAULT '/img/default-xe.jpg',
    [MoTa]          NVARCHAR(MAX)   NULL,
    [BienSo]        NVARCHAR(20)    NULL,
    [NamSanXuat]    INT             NULL,
    [TrangThai]     NVARCHAR(30)    NOT NULL DEFAULT 'SanSang',
    [DanhMucXeId]   INT             NULL,
    [NgayTao]       DATETIME2       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_XeMays] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_XeMays_DanhMucXes] FOREIGN KEY ([DanhMucXeId])
        REFERENCES [DanhMucXes]([Id]) ON DELETE SET NULL
);

-- DON_DAT_XE: FK đúng + NgayThue/NgayTra
CREATE TABLE [dbo].[DonDatXes] (
    [Id]            INT             IDENTITY(1,1) NOT NULL,
    [XeMayId]       INT             NOT NULL,
    [UserId]        INT             NULL,
    [TenKhach]      NVARCHAR(100)   NOT NULL,
    [SDT]           NVARCHAR(15)    NOT NULL,
    [NgayThue]      DATE            NOT NULL,
    [NgayTra]       DATE            NOT NULL,
    [DiaChiNhan]    NVARCHAR(500)   NOT NULL,
    [DiaChiTra]     NVARCHAR(500)   NOT NULL,
    [TongTien]      DECIMAL(18,0)   NOT NULL,
    [TrangThai]     NVARCHAR(30)    NOT NULL DEFAULT 'ChoDuyet',
    [GhiChu]        NVARCHAR(MAX)   NULL,
    [NgayDat]       DATETIME2       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_DonDatXes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DonDatXes_XeMays] FOREIGN KEY ([XeMayId])
        REFERENCES [XeMays]([Id]) ON DELETE RESTRICT,
    CONSTRAINT [FK_DonDatXes_Users] FOREIGN KEY ([UserId])
        REFERENCES [Users]([Id]) ON DELETE SET NULL,
    CONSTRAINT [CHK_NgayTra] CHECK ([NgayTra] >= [NgayThue])
);

-- THANH_TOAN: Liên kết đúng
CREATE TABLE [dbo].[ThanhToans] (
    [Id]            INT             IDENTITY(1,1) NOT NULL,
    [DonDatXeId]    INT             NOT NULL,
    [SoTien]        DECIMAL(18,0)   NOT NULL,
    [PhuongThuc]    NVARCHAR(30)    NOT NULL,
    [TrangThai]     NVARCHAR(20)    NOT NULL DEFAULT 'ChuaThanhToan',
    [MaGiaoDich]    NVARCHAR(100)   NULL,
    [NgayThanhToan] DATETIME2       NULL,
    [NgayTao]       DATETIME2       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_ThanhToans] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThanhToans_DonDatXes] FOREIGN KEY ([DonDatXeId])
        REFERENCES [DonDatXes]([Id]) ON DELETE CASCADE
);

-- INDEX performance
CREATE INDEX [IX_DonDatXes_XeMayId]   ON [DonDatXes]([XeMayId]);
CREATE INDEX [IX_DonDatXes_UserId]    ON [DonDatXes]([UserId]);
CREATE INDEX [IX_DonDatXes_TrangThai] ON [DonDatXes]([TrangThai]);
CREATE INDEX [IX_XeMays_TrangThai]    ON [XeMays]([TrangThai]);
CREATE INDEX [IX_Users_Email]         ON [Users]([Email]);
```

### 3.2 Models C# mới

```csharp
// Models/Enums.cs
public enum TrangThaiXe  { SanSang, DangChoThue, BaoDuong, Khoa }
public enum TrangThaiDon { ChoDuyet, DaDuyet, DangThue, DaTra, DaHuy }
public enum PhuongThucTT { TienMat, Momo, NganHang, VNPay }

// Models/User.cs — UPDATED
public class User {
    public int Id { get; set; }
    [Required][MaxLength(100)] public string Ten { get; set; } = "";
    [Required][EmailAddress][MaxLength(256)] public string Email { get; set; } = "";
    [Required] public string MatKhauHash { get; set; } = "";
    [Phone][MaxLength(15)] public string? SDT { get; set; }
    [MaxLength(20)] public string Role { get; set; } = "User";
    public bool IsActive { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    public virtual ICollection<DonDatXe> DonDatXes { get; set; } = new();
}

// Models/XeMay.cs — UPDATED (tách file riêng)
public class XeMay {
    public int Id { get; set; }
    [Required][MaxLength(100)] public string TenXe { get; set; } = "";
    [Required] public decimal GiaTheoNgay { get; set; }
    public string HinhAnh { get; set; } = "/img/default-xe.jpg";
    public string? MoTa { get; set; }
    [MaxLength(20)] public string? BienSo { get; set; }
    public TrangThaiXe TrangThai { get; set; } = TrangThaiXe.SanSang;
    public int? DanhMucXeId { get; set; }
    public virtual DanhMucXe? DanhMucXe { get; set; }
    public virtual ICollection<DonDatXe> DonDatXes { get; set; } = new();
}

// Models/DonDatXe.cs — UPDATED
public class DonDatXe {
    public int Id { get; set; }
    [Required] public int XeMayId { get; set; }
    public int? UserId { get; set; }
    [Required][MaxLength(100)] public string TenKhach { get; set; } = "";
    [Required][Phone][MaxLength(15)] public string SDT { get; set; } = "";
    [Required] public DateOnly NgayThue { get; set; }
    [Required] public DateOnly NgayTra { get; set; }
    [Required][MaxLength(500)] public string DiaChiNhan { get; set; } = "";
    public string DiaChiTra { get; set; } = "";
    public decimal TongTien { get; set; }
    public TrangThaiDon TrangThai { get; set; } = TrangThaiDon.ChoDuyet;
    public DateTime NgayDat { get; set; } = DateTime.UtcNow;
    public virtual XeMay XeMay { get; set; } = null!;
    public virtual User? User { get; set; }
    public virtual ThanhToan? ThanhToan { get; set; }
}
```

### 3.3 AppDbContext với Fluent API

```csharp
protected override void OnModelCreating(ModelBuilder mb) {
    mb.Entity<User>().HasIndex(u => u.Email).IsUnique();
    mb.Entity<XeMay>()
        .HasOne(x => x.DanhMucXe).WithMany(d => d.XeMays)
        .HasForeignKey(x => x.DanhMucXeId).OnDelete(DeleteBehavior.SetNull);
    mb.Entity<DonDatXe>()
        .HasOne(d => d.XeMay).WithMany(x => x.DonDatXes)
        .HasForeignKey(d => d.XeMayId).OnDelete(DeleteBehavior.Restrict);
    mb.Entity<DonDatXe>()
        .HasOne(d => d.User).WithMany(u => u.DonDatXes)
        .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.SetNull);
    mb.Entity<ThanhToan>()
        .HasOne(t => t.DonDatXe).WithOne(d => d.ThanhToan)
        .HasForeignKey<ThanhToan>(t => t.DonDatXeId).OnDelete(DeleteBehavior.Cascade);
    mb.Entity<XeMay>().Property(x => x.TrangThai).HasConversion<string>();
    mb.Entity<DonDatXe>().Property(d => d.TrangThai).HasConversion<string>();
}
```

---
## 4. DOCKER & DEPLOY

### 4.1 Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Thuexemay/Thuexemay.csproj", "Thuexemay/"]
RUN dotnet restore "Thuexemay/Thuexemay.csproj"
COPY . .
WORKDIR "/src/Thuexemay"
RUN dotnet build "Thuexemay.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Thuexemay.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
RUN mkdir -p /app/wwwroot/img/uploads
ENTRYPOINT ["dotnet", "Thuexemay.dll"]
```

### 4.2 docker-compose.yml

```yaml
version: '3.9'
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: thuexemay_sqlserver
    restart: unless-stopped
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "ThuXeMay@2026#"
      MSSQL_PID: "Developer"
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql
    networks:
      - thuexemay_net
    healthcheck:
      test: /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "ThuXeMay@2026#" -C -Q "SELECT 1" || exit 1
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 30s

  webapp:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: thuexemay_app
    restart: unless-stopped
    depends_on:
      sqlserver:
        condition: service_healthy
    environment:
      ASPNETCORE_ENVIRONMENT: "Production"
      ASPNETCORE_URLS: "http://+:8080"
      ConnectionStrings__DefaultConnection: >
        Server=sqlserver,1433;Database=ThueXeMayDB;
        User Id=sa;Password=ThuXeMay@2026#;TrustServerCertificate=True;
    ports:
      - "8080:8080"
    volumes:
      - ./wwwroot/img/uploads:/app/wwwroot/img/uploads
    networks:
      - thuexemay_net

  nginx:
    image: nginx:alpine
    container_name: thuexemay_nginx
    restart: unless-stopped
    depends_on:
      - webapp
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./nginx/ssl:/etc/nginx/ssl:ro
    networks:
      - thuexemay_net

volumes:
  sqlserver_data:
    driver: local
networks:
  thuexemay_net:
    driver: bridge
```

### 4.3 docker-compose.dev.yml

```yaml
version: '3.9'
# Dùng: docker compose -f docker-compose.yml -f docker-compose.dev.yml up
services:
  webapp:
    environment:
      ASPNETCORE_ENVIRONMENT: "Development"
    volumes:
      - ./Thuexemay:/src/Thuexemay
    command: dotnet watch run --project /src/Thuexemay/Thuexemay.csproj
  adminer:
    image: adminer:latest
    ports:
      - "8081:8080"
    environment:
      ADMINER_DEFAULT_SERVER: sqlserver
    networks:
      - thuexemay_net
```

### 4.4 Nginx config

```nginx
events { worker_connections 1024; }
http {
    upstream webapp { server webapp:8080; }
    server {
        listen 80;
        server_name yourdomain.com;
        return 301 https://$host$request_uri;
    }
    server {
        listen 443 ssl http2;
        server_name yourdomain.com;
        ssl_certificate     /etc/nginx/ssl/cert.pem;
        ssl_certificate_key /etc/nginx/ssl/key.pem;
        ssl_protocols       TLSv1.2 TLSv1.3;
        add_header X-Frame-Options DENY;
        add_header X-Content-Type-Options nosniff;
        add_header Strict-Transport-Security "max-age=31536000; includeSubDomains";
        location / {
            proxy_pass http://webapp;
            proxy_http_version 1.1;
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-Proto $scheme;
        }
    }
}
```

### 4.5 Lệnh Docker nhanh

```bash
# Development
docker compose -f docker-compose.yml -f docker-compose.dev.yml up --build

# Production
docker compose up --build -d

# Logs
docker compose logs -f webapp

# Vào SQL Server
docker exec -it thuexemay_sqlserver \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "ThuXeMay@2026#" -C

# Apply migrations
docker exec -it thuexemay_app dotnet ef database update

# Dừng + xóa data
docker compose down -v
```

---
## 5. SECURITY

### 5.1 BCrypt password hashing

```bash
dotnet add package BCrypt.Net-Next
```

```csharp
// Services/AuthService.cs
public class AuthService {
    public static string HashPassword(string p) => BCrypt.Net.BCrypt.HashPassword(p, 12);
    public static bool Verify(string p, string h) => BCrypt.Net.BCrypt.Verify(p, h);
}

// AuthController — Register:
u.MatKhauHash = AuthService.HashPassword(plainPassword);

// AuthController — Login:
var user = _context.Users.FirstOrDefault(u => u.Email == email);
if (user != null && AuthService.Verify(password, user.MatKhauHash)) { /* OK */ }
```

### 5.2 Cookie Authentication chính thức

```csharp
// Program.cs
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

// Controllers — thay thế manual session check
[Authorize(Roles = "Admin")]
public class UserController : Controller { ... }

[Authorize(Roles = "Admin")]
public class DonDatXeController : Controller { ... }
```

---
## 6. TÁI CẤU TRÚC CODE

### 6.1 Service Layer

```csharp
// Services/IXeService.cs
public interface IXeService {
    Task<List<XeMay>> GetAllAsync(string? search = null, int? danhMucId = null);
    Task<XeMay?> GetByIdAsync(int id);
    Task<bool> IsAvailableAsync(int xeId, DateOnly ngayThue, DateOnly ngayTra);
}

// Services/IDonDatXeService.cs
public interface IDonDatXeService {
    Task<DonDatXe> CreateDonAsync(DonDatXe don);
    Task<decimal> TinhTongTienAsync(int xeId, DateOnly ngayThue, DateOnly ngayTra);
    Task CapNhatTrangThaiAsync(int id, TrangThaiDon trangThai);
    Task<List<DonDatXe>> GetBySDTAsync(string sdt);
}
```

### 6.2 Cấu trúc thư mục mới

```
Thuexemay/
├── Controllers/
│   ├── AuthController.cs         ✅ Giữ, thêm BCrypt
│   ├── XeController.cs           🔄 Tách Admin actions
│   ├── DonDatXeController.cs     🔄 Dọn duplicate
│   ├── UserController.cs         ✅ Thêm [Authorize]
│   └── HomeController.cs         ✅ Giữ
├── Models/
│   ├── User.cs                   🔄 Thêm MatKhauHash
│   ├── XeMay.cs                  🔄 Tách file riêng
│   ├── DonDatXe.cs               🔄 Thêm NgayThue/Tra, XeMayId
│   ├── DanhMucXe.cs              ✅ Ổn
│   ├── ThanhToan.cs              🔄 Thêm navigation property
│   ├── Enums.cs                  🆕 TrangThaiXe, TrangThaiDon...
│   └── ViewModels/
│       ├── AdminViewModel.cs     🔄 Cập nhật
│       └── DatXeViewModel.cs     🆕
├── Services/
│   ├── IXeService.cs + XeService.cs      🆕
│   ├── IDonDatXeService.cs + impl        🆕
│   └── AuthService.cs                    🆕 BCrypt
├── Data/AppDbContext.cs           🔄 Fluent API
├── DesignPatterns/AllPatterns.cs  🔄 Rename ThanhToan → PaymentContext
├── Dockerfile                    🆕
├── docker-compose.yml            🆕
├── docker-compose.dev.yml        🆕
└── nginx/nginx.conf              🆕
```

---
## 7. ROADMAP

### Phase 1 — Critical Fixes (1-2 ngày)
- [ ] BCrypt password hashing
- [ ] Tách `XeMay` ra file riêng, fix `ThanhToan` class trùng tên
- [ ] Thêm `NgayThue`, `NgayTra`, `XeMayId` FK vào `DonDatXe`
- [ ] Dockerfile + docker-compose cơ bản

### Phase 2 — UX Improvements (2-3 ngày)
- [ ] Áp dụng UI mới (xem Section 9)
- [ ] Form DatXe: date picker + tính tiền tự động
- [ ] Search + filter danh sách xe
- [ ] Admin Dashboard: stat cards + bảng đơn gần nhất

### Phase 3 — Feature Enhancement (3-5 ngày)
- [ ] Service Layer
- [ ] Cookie Authentication chính thức + `[Authorize]`
- [ ] Data Annotations validation đầy đủ
- [ ] Upload ảnh xe (Admin)
- [ ] Trang tra cứu đơn theo SDT

### Phase 4 — Production Ready (2-3 ngày)
- [ ] Nginx + SSL
- [ ] Serilog logging
- [ ] Custom 404/500 pages
- [ ] IMemoryCache cho danh sách xe
- [ ] GitHub Actions CI/CD

---
## 8. UI/UX — DESIGN SYSTEM

### 8.1 Triết lý thiết kế

Lấy cảm hứng từ style **editorial SaaS** (Visitors.now): nền trắng tinh tế, typography mạnh, layout cột rõ ràng — giống một product team nhiều người làm.

**Trước:** 3 hệ thống CSS khác nhau, dark theme không nhất quán  
**Sau:** 1 design system thống nhất — light & clean, professional

### 8.2 Design Tokens

```css
:root {
    --font-body:    'DM Sans', sans-serif;      /* Body — clean, modern */
    --font-display: 'DM Serif Display', serif;  /* Heading — có cá tính */
    --c-bg:         #FAFAF8;   /* Nền trang — warm white */
    --c-surface:    #FFFFFF;   /* Card, nav, sidebar */
    --c-border:     #E8E6E0;   /* Border nhẹ */
    --c-border-md:  #D4D0C8;   /* Border nhấn */
    --c-ink:        #18181B;   /* Text chính */
    --c-ink-2:      #52525B;   /* Text phụ */
    --c-ink-3:      #A1A1AA;   /* Placeholder */
    --c-accent:     #1A1A2E;   /* Navy đậm — CTA chính */
    --c-blue:       #2563EB;
    --c-blue-light: #EFF6FF;
    --c-green:      #16A34A;
    --c-green-light:#F0FDF4;
    --c-amber:      #D97706;
    --c-amber-light:#FFFBEB;
    --c-red:        #DC2626;
    --c-red-light:  #FEF2F2;
    --radius-md:    8px;
    --radius-lg:    12px;
    --radius-xl:    16px;
    --radius-pill:  999px;
}
```

### 8.3 Mapping file → View

| File (Section 9) | Đặt vào project |
|---|---|
| `_Layout` | `Views/Shared/_Layout.cshtml` |
| `_AdminLayout` | `Views/Shared/_AdminLayout.cshtml` |
| `TrangChu` | `Views/xe/TrangChu.cshtml` |
| `DatXe` | `Views/xe/DatXe.cshtml` |
| `Admin` | `Views/xe/Admin.cshtml` |
| `Login` | `Views/Auth/Login.cshtml` |
| `DonDatXeIndex` | `Views/DonDatXe/Index.cshtml` |
| `UserIndex` | `Views/User/Index.cshtml` |

---
## 9. SOURCE CODE — VIEWS

> Copy từng block vào đúng đường dẫn. Không cần sửa Controllers — dùng đúng `@model` và `asp-*` tag helpers như cũ.

### `Views/Shared/_Layout.cshtml`

```razor
@using Microsoft.AspNetCore.Http
@inject IHttpContextAccessor HttpContextAccessor
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers

@{
    var ctx = HttpContextAccessor.HttpContext;
    var user = ctx?.Session.GetString("user");
    var role = ctx?.Session.GetString("role");
    var path = ctx?.Request.Path.Value ?? "";
}

<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@(ViewData["Title"] ?? "MotoRent") — Thuê Xe Máy</title>

    <!-- Google Fonts: DM Sans (body) + DM Serif Display (hero) -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link href="https://fonts.googleapis.com/css2?family=DM+Sans:ital,opsz,wght@0,9..40,300;0,9..40,400;0,9..40,500;0,9..40,600;1,9..40,400&family=DM+Serif+Display:ital@0;1&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />

    <style>
        /* ============================================
           DESIGN TOKENS
        ============================================ */
        :root {
            --font-body:    'DM Sans', sans-serif;
            --font-display: 'DM Serif Display', serif;

            --c-bg:         #FAFAF8;
            --c-surface:    #FFFFFF;
            --c-border:     #E8E6E0;
            --c-border-md:  #D4D0C8;

            --c-ink:        #18181B;
            --c-ink-2:      #52525B;
            --c-ink-3:      #A1A1AA;
            --c-ink-inv:    #FFFFFF;

            --c-accent:     #1A1A2E;  /* deep navy — primary CTA */
            --c-accent-h:   #2D2D4E;
            --c-blue:       #2563EB;
            --c-blue-light: #EFF6FF;
            --c-blue-muted: #BFDBFE;
            --c-green:      #16A34A;
            --c-green-light:#F0FDF4;
            --c-amber:      #D97706;
            --c-amber-light:#FFFBEB;
            --c-red:        #DC2626;
            --c-red-light:  #FEF2F2;

            --radius-sm:    4px;
            --radius-md:    8px;
            --radius-lg:    12px;
            --radius-xl:    16px;
            --radius-pill:  999px;

            --shadow-sm:    0 1px 3px rgba(0,0,0,.06), 0 1px 2px rgba(0,0,0,.04);
            --shadow-md:    0 4px 16px rgba(0,0,0,.08);

            --nav-h:        60px;
            --sidebar-w:    240px;
        }

        /* ============================================
           RESET & BASE
        ============================================ */
        *, *::before, *::after { box-sizing: border-box; margin: 0; padding: 0; }
        html { font-size: 15px; scroll-behavior: smooth; }
        body {
            font-family: var(--font-body);
            background: var(--c-bg);
            color: var(--c-ink);
            line-height: 1.65;
            -webkit-font-smoothing: antialiased;
        }
        a { color: inherit; text-decoration: none; }
        img { display: block; max-width: 100%; }
        button, input, select, textarea { font-family: inherit; font-size: inherit; }

        /* ============================================
           TOP NAV
        ============================================ */
        .nav {
            position: sticky; top: 0; z-index: 100;
            background: var(--c-surface);
            border-bottom: 1px solid var(--c-border);
            height: var(--nav-h);
            display: flex; align-items: center;
        }
        .nav-inner {
            max-width: 1280px; margin: 0 auto; padding: 0 2rem;
            width: 100%; display: flex; align-items: center; gap: 2rem;
        }
        .nav-logo {
            display: flex; align-items: center; gap: 8px;
            font-size: 1rem; font-weight: 600; letter-spacing: -.01em;
            color: var(--c-ink);
        }
        .nav-logo-icon {
            width: 30px; height: 30px; border-radius: 7px;
            background: var(--c-accent); display: flex; align-items: center; justify-content: center;
            color: #fff; font-size: 13px;
        }
        .nav-links { display: flex; align-items: center; gap: .25rem; margin-left: .5rem; }
        .nav-link {
            padding: 5px 12px; border-radius: var(--radius-md);
            font-size: .875rem; font-weight: 400; color: var(--c-ink-2);
            transition: all .15s;
        }
        .nav-link:hover { background: var(--c-bg); color: var(--c-ink); }
        .nav-link.active { background: var(--c-bg); color: var(--c-ink); font-weight: 500; }
        .nav-right { margin-left: auto; display: flex; align-items: center; gap: .75rem; }
        .nav-user {
            display: flex; align-items: center; gap: 8px;
            font-size: .875rem; color: var(--c-ink-2);
        }
        .nav-avatar {
            width: 28px; height: 28px; border-radius: 50%;
            background: var(--c-accent); color: #fff;
            font-size: 11px; font-weight: 600;
            display: flex; align-items: center; justify-content: center;
        }

        /* ============================================
           BUTTONS
        ============================================ */
        .btn {
            display: inline-flex; align-items: center; gap: 6px;
            padding: 7px 16px; border-radius: var(--radius-md);
            font-size: .875rem; font-weight: 500; cursor: pointer;
            border: 1px solid transparent; transition: all .15s;
            white-space: nowrap;
        }
        .btn-primary {
            background: var(--c-accent); color: #fff; border-color: var(--c-accent);
        }
        .btn-primary:hover { background: var(--c-accent-h); }
        .btn-outline {
            background: transparent; color: var(--c-ink);
            border-color: var(--c-border-md);
        }
        .btn-outline:hover { background: var(--c-bg); }
        .btn-ghost {
            background: transparent; color: var(--c-ink-2);
            border-color: transparent; padding-left: 8px; padding-right: 8px;
        }
        .btn-ghost:hover { background: var(--c-bg); color: var(--c-ink); }
        .btn-danger { background: var(--c-red); color: #fff; border-color: var(--c-red); }
        .btn-danger:hover { opacity: .9; }
        .btn-sm { padding: 5px 12px; font-size: .8125rem; }
        .btn-lg { padding: 10px 24px; font-size: 1rem; border-radius: var(--radius-lg); }

        /* ============================================
           FORMS
        ============================================ */
        .form-group { display: flex; flex-direction: column; gap: 5px; }
        .form-label { font-size: .8125rem; font-weight: 500; color: var(--c-ink-2); }
        .form-control, .form-select {
            width: 100%; padding: 8px 12px;
            border: 1px solid var(--c-border-md);
            border-radius: var(--radius-md);
            background: var(--c-surface); color: var(--c-ink);
            font-size: .9375rem; line-height: 1.4;
            transition: border-color .15s, box-shadow .15s;
            outline: none;
        }
        .form-control::placeholder { color: var(--c-ink-3); }
        .form-control:focus, .form-select:focus {
            border-color: var(--c-blue);
            box-shadow: 0 0 0 3px rgba(37,99,235,.1);
        }
        .form-hint { font-size: .75rem; color: var(--c-ink-3); }
        .form-error { font-size: .75rem; color: var(--c-red); }

        /* ============================================
           CARDS
        ============================================ */
        .card {
            background: var(--c-surface); border: 1px solid var(--c-border);
            border-radius: var(--radius-xl); padding: 1.5rem;
        }
        .card-sm { padding: 1rem 1.25rem; border-radius: var(--radius-lg); }

        /* ============================================
           BADGES
        ============================================ */
        .badge {
            display: inline-flex; align-items: center; gap: 4px;
            padding: 2px 8px; border-radius: var(--radius-pill);
            font-size: .75rem; font-weight: 500; line-height: 1.5;
        }
        .badge-blue   { background: var(--c-blue-light); color: #1D4ED8; }
        .badge-green  { background: var(--c-green-light); color: #15803D; }
        .badge-amber  { background: var(--c-amber-light); color: #B45309; }
        .badge-red    { background: var(--c-red-light); color: #B91C1C; }
        .badge-gray   { background: var(--c-bg); color: var(--c-ink-2); border: 1px solid var(--c-border); }

        /* ============================================
           TABLE
        ============================================ */
        .table-wrap { overflow-x: auto; border-radius: var(--radius-lg); border: 1px solid var(--c-border); }
        .table { width: 100%; border-collapse: collapse; font-size: .875rem; }
        .table thead th {
            background: var(--c-bg); padding: 10px 16px;
            text-align: left; font-weight: 500; font-size: .8125rem;
            color: var(--c-ink-2); border-bottom: 1px solid var(--c-border);
            white-space: nowrap;
        }
        .table tbody td {
            padding: 12px 16px; color: var(--c-ink);
            border-bottom: 1px solid var(--c-border);
        }
        .table tbody tr:last-child td { border-bottom: none; }
        .table tbody tr:hover { background: var(--c-bg); }

        /* ============================================
           ALERTS
        ============================================ */
        .alert {
            padding: 12px 16px; border-radius: var(--radius-md);
            font-size: .875rem; display: flex; align-items: flex-start; gap: 10px;
        }
        .alert-success { background: var(--c-green-light); color: #15803D; border: 1px solid #BBF7D0; }
        .alert-danger  { background: var(--c-red-light);   color: #B91C1C; border: 1px solid #FECACA; }
        .alert-info    { background: var(--c-blue-light);  color: #1D4ED8; border: 1px solid var(--c-blue-muted); }
        .alert-warn    { background: var(--c-amber-light); color: #B45309; border: 1px solid #FDE68A; }

        /* ============================================
           DIVIDER
        ============================================ */
        .divider { border: none; border-top: 1px solid var(--c-border); margin: 1.5rem 0; }

        /* ============================================
           SECTION HEADER
        ============================================ */
        .section-title {
            font-size: 1.0625rem; font-weight: 600; color: var(--c-ink);
            letter-spacing: -.01em; margin-bottom: .25rem;
        }
        .section-sub { font-size: .875rem; color: var(--c-ink-2); }

        /* ============================================
           PAGE WRAPPER
        ============================================ */
        .page-wrap { max-width: 1280px; margin: 0 auto; padding: 2.5rem 2rem; }
        .page-wrap-narrow { max-width: 720px; margin: 0 auto; padding: 2.5rem 2rem; }

        /* Stat cards */
        .stat-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 1rem; }
        .stat-card {
            background: var(--c-surface); border: 1px solid var(--c-border);
            border-radius: var(--radius-lg); padding: 1.25rem;
        }
        .stat-label { font-size: .75rem; font-weight: 500; color: var(--c-ink-3); text-transform: uppercase; letter-spacing: .06em; margin-bottom: .5rem; }
        .stat-value { font-size: 1.75rem; font-weight: 300; color: var(--c-ink); letter-spacing: -.03em; line-height: 1; }
        .stat-delta { font-size: .75rem; color: var(--c-green); margin-top: .375rem; }

        /* ============================================
           FOOTER
        ============================================ */
        .footer {
            border-top: 1px solid var(--c-border); margin-top: 5rem;
            padding: 2rem; text-align: center;
            font-size: .8125rem; color: var(--c-ink-3);
        }

        /* ============================================
           DROPDOWN
        ============================================ */
        .dropdown { position: relative; }
        .dropdown-menu {
            position: absolute; top: calc(100% + 4px); right: 0;
            min-width: 180px; background: var(--c-surface);
            border: 1px solid var(--c-border); border-radius: var(--radius-lg);
            box-shadow: var(--shadow-md); padding: .375rem;
            display: none; z-index: 200;
        }
        .dropdown:hover .dropdown-menu { display: block; }
        .dropdown-item {
            display: block; padding: 6px 12px; border-radius: var(--radius-md);
            font-size: .875rem; color: var(--c-ink-2); cursor: pointer;
        }
        .dropdown-item:hover { background: var(--c-bg); color: var(--c-ink); }
        .dropdown-sep { border: none; border-top: 1px solid var(--c-border); margin: .25rem 0; }
    </style>

    @await RenderSectionAsync("Styles", required: false)
</head>

<body>

<!-- ================================================
     NAV
================================================= -->
<nav class="nav">
    <div class="nav-inner">
        <a class="nav-logo" asp-controller="Xe" asp-action="TrangChu">
            <div class="nav-logo-icon"><i class="fa-solid fa-motorcycle"></i></div>
            MotoRent
        </a>

        <div class="nav-links">
            <a class="nav-link @(path.Contains("TrangChu") || path == "/" ? "active" : "")"
               asp-controller="Xe" asp-action="TrangChu">Trang chủ</a>
            <a class="nav-link @(path.Contains("DanhSach") ? "active" : "")"
               asp-controller="Xe" asp-action="DanhSach">Thuê xe</a>
            <a class="nav-link @(path.Contains("BangGia") ? "active" : "")"
               asp-controller="Xe" asp-action="BangGia">Bảng giá</a>
        </div>

        <div class="nav-right">
            @if (string.IsNullOrEmpty(user))
            {
                <a class="btn btn-ghost btn-sm" asp-controller="Auth" asp-action="Login">Đăng nhập</a>
                <a class="btn btn-primary btn-sm" asp-controller="Auth" asp-action="Register">Đăng ký</a>
            }
            else
            {
                @if (role == "Admin")
                {
                    <a class="btn btn-outline btn-sm" asp-controller="Xe" asp-action="Admin">
                        <i class="fa-regular fa-grid-2" style="font-size:12px"></i> Dashboard
                    </a>
                }
                <div class="dropdown">
                    <div class="nav-user" style="cursor:pointer">
                        <div class="nav-avatar">@(user?.Length > 0 ? user[0].ToString().ToUpper() : "U")</div>
                        <span style="font-size:.875rem; font-weight:500">@user</span>
                        <i class="fa-solid fa-chevron-down" style="font-size:10px; color:var(--c-ink-3)"></i>
                    </div>
                    <div class="dropdown-menu">
                        @if (role == "Admin")
                        {
                            <a class="dropdown-item" asp-controller="User" asp-action="Index">Quản lý người dùng</a>
                            <a class="dropdown-item" asp-controller="DonDatXe" asp-action="Index">Đơn thuê xe</a>
                            <hr class="dropdown-sep" />
                        }
                        <a class="dropdown-item" style="color:var(--c-red)" asp-controller="Auth" asp-action="Logout">Đăng xuất</a>
                    </div>
                </div>
            }
        </div>
    </div>
</nav>

<!-- ================================================
     BODY
================================================= -->
@RenderBody()

<!-- ================================================
     FOOTER
================================================= -->
<footer class="footer">
    <p>© 2026 MotoRent — Hệ thống thuê xe máy trực tuyến</p>
</footer>

<script src="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/js/all.min.js" defer></script>
@await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

---

### `Views/Shared/_AdminLayout.cshtml`

```razor
@using Microsoft.AspNetCore.Http
@inject IHttpContextAccessor HttpContextAccessor
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers

@{
    var ctx  = HttpContextAccessor.HttpContext;
    var user = ctx?.Session.GetString("user");
    var path = ctx?.Request.Path.Value ?? "";

    string IsActive(string segment) => path.Contains(segment) ? "active" : "";
}

<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@(ViewData["Title"] ?? "Admin") — MotoRent</title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link href="https://fonts.googleapis.com/css2?family=DM+Sans:opsz,wght@9..40,300;9..40,400;9..40,500;9..40,600&family=DM+Serif+Display:ital@0;1&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />

    <style>
        :root {
            --font-body:    'DM Sans', sans-serif;
            --font-display: 'DM Serif Display', serif;
            --c-bg:         #F4F3EF;
            --c-surface:    #FFFFFF;
            --c-border:     #E8E6E0;
            --c-border-md:  #D4D0C8;
            --c-ink:        #18181B;
            --c-ink-2:      #52525B;
            --c-ink-3:      #A1A1AA;
            --c-accent:     #1A1A2E;
            --c-blue:       #2563EB;
            --c-blue-light: #EFF6FF;
            --c-green:      #16A34A;
            --c-green-light:#F0FDF4;
            --c-amber:      #D97706;
            --c-amber-light:#FFFBEB;
            --c-red:        #DC2626;
            --c-red-light:  #FEF2F2;
            --radius-sm:4px; --radius-md:8px; --radius-lg:12px; --radius-xl:16px; --radius-pill:999px;
            --sidebar-w:220px;
            --topbar-h:52px;
        }
        *, *::before, *::after { box-sizing:border-box; margin:0; padding:0; }
        html { font-size:15px; }
        body { font-family:var(--font-body); background:var(--c-bg); color:var(--c-ink); -webkit-font-smoothing:antialiased; display:flex; min-height:100vh; }

        /* ---- SIDEBAR ---- */
        .sidebar {
            width: var(--sidebar-w); flex-shrink:0;
            background: var(--c-surface); border-right: 1px solid var(--c-border);
            display: flex; flex-direction: column;
            position: fixed; top:0; left:0; bottom:0;
            overflow-y: auto;
        }
        .sb-header {
            padding: 1.25rem 1rem 1rem;
            border-bottom: 1px solid var(--c-border);
        }
        .sb-logo {
            display: flex; align-items: center; gap: 8px;
            font-size: .9375rem; font-weight: 600; color: var(--c-ink);
            text-decoration: none;
        }
        .sb-logo-icon {
            width: 28px; height: 28px; border-radius: 6px;
            background: var(--c-accent); display: flex; align-items: center; justify-content: center;
            color: #fff; font-size: 12px; flex-shrink: 0;
        }
        .sb-label {
            padding: 1.25rem 1rem .375rem;
            font-size: .625rem; font-weight: 600; color: var(--c-ink-3);
            text-transform: uppercase; letter-spacing: .1em;
        }
        .sb-nav { padding: .375rem .625rem; flex: 1; }
        .sb-link {
            display: flex; align-items: center; gap: 9px;
            padding: 7px 10px; border-radius: var(--radius-md);
            font-size: .875rem; color: var(--c-ink-2);
            text-decoration: none; transition: all .15s;
            margin-bottom: 1px;
        }
        .sb-link i { font-size: 14px; width: 16px; text-align: center; flex-shrink:0; }
        .sb-link:hover { background: var(--c-bg); color: var(--c-ink); }
        .sb-link.active { background: var(--c-bg); color: var(--c-ink); font-weight: 500; }
        .sb-link.active i { color: var(--c-ink); }
        .sb-footer {
            padding: 1rem .625rem;
            border-top: 1px solid var(--c-border);
        }
        .sb-user {
            display: flex; align-items: center; gap: 8px;
            padding: 8px 10px; border-radius: var(--radius-md);
        }
        .sb-avatar {
            width: 28px; height: 28px; border-radius: 50%;
            background: var(--c-accent); color: #fff; font-size: 11px; font-weight: 600;
            display: flex; align-items: center; justify-content: center; flex-shrink:0;
        }
        .sb-user-name { font-size: .8125rem; font-weight: 500; }
        .sb-user-role { font-size: .6875rem; color: var(--c-ink-3); }

        /* ---- MAIN ---- */
        .main-wrap { margin-left: var(--sidebar-w); flex:1; min-width:0; }
        .topbar {
            height: var(--topbar-h); background: var(--c-surface);
            border-bottom: 1px solid var(--c-border);
            display: flex; align-items: center; padding: 0 1.5rem;
            gap: 1rem; position: sticky; top:0; z-index:50;
        }
        .topbar-breadcrumb {
            display: flex; align-items: center; gap: .5rem;
            font-size: .8125rem; color: var(--c-ink-3);
        }
        .topbar-breadcrumb span { color: var(--c-ink); font-weight: 500; }
        .topbar-right { margin-left: auto; display: flex; align-items: center; gap: .75rem; }
        .main-content { padding: 1.75rem; }

        /* ---- Shared utility ---- */
        a { color: inherit; text-decoration:none; }
        .btn {
            display:inline-flex; align-items:center; gap:6px;
            padding:7px 16px; border-radius:var(--radius-md);
            font-size:.875rem; font-weight:500; cursor:pointer;
            border:1px solid transparent; transition:all .15s; white-space:nowrap;
        }
        .btn-primary { background:var(--c-accent); color:#fff; border-color:var(--c-accent); }
        .btn-primary:hover { opacity:.9; }
        .btn-outline { background:transparent; color:var(--c-ink); border-color:var(--c-border-md); }
        .btn-outline:hover { background:var(--c-bg); }
        .btn-ghost { background:transparent; color:var(--c-ink-2); border-color:transparent; }
        .btn-ghost:hover { background:var(--c-bg); color:var(--c-ink); }
        .btn-danger { background:var(--c-red); color:#fff; }
        .btn-sm { padding:5px 11px; font-size:.8125rem; }
        .card { background:var(--c-surface); border:1px solid var(--c-border); border-radius:var(--radius-xl); padding:1.5rem; }
        .stat-grid { display:grid; grid-template-columns:repeat(auto-fit, minmax(160px, 1fr)); gap:1rem; }
        .stat-card { background:var(--c-surface); border:1px solid var(--c-border); border-radius:var(--radius-lg); padding:1.25rem; }
        .stat-label { font-size:.6875rem; font-weight:600; color:var(--c-ink-3); text-transform:uppercase; letter-spacing:.08em; margin-bottom:.625rem; }
        .stat-value { font-size:1.875rem; font-weight:300; letter-spacing:-.04em; line-height:1; }
        .stat-meta { font-size:.75rem; color:var(--c-ink-3); margin-top:.375rem; }
        .table-wrap { overflow-x:auto; border-radius:var(--radius-lg); border:1px solid var(--c-border); }
        .table { width:100%; border-collapse:collapse; font-size:.875rem; }
        .table thead th { background:var(--c-bg); padding:9px 14px; text-align:left; font-size:.75rem; font-weight:600; color:var(--c-ink-3); text-transform:uppercase; letter-spacing:.06em; border-bottom:1px solid var(--c-border); white-space:nowrap; }
        .table tbody td { padding:12px 14px; border-bottom:1px solid var(--c-border); }
        .table tbody tr:last-child td { border-bottom:none; }
        .table tbody tr:hover { background:var(--c-bg); }
        .badge { display:inline-flex; align-items:center; padding:2px 8px; border-radius:var(--radius-pill); font-size:.6875rem; font-weight:600; letter-spacing:.02em; }
        .badge-blue  { background:var(--c-blue-light); color:#1D4ED8; }
        .badge-green { background:var(--c-green-light); color:#15803D; }
        .badge-amber { background:var(--c-amber-light); color:#B45309; }
        .badge-red   { background:var(--c-red-light); color:#B91C1C; }
        .badge-gray  { background:var(--c-bg); color:var(--c-ink-2); border:1px solid var(--c-border); }
        .form-group { display:flex; flex-direction:column; gap:5px; }
        .form-label { font-size:.8125rem; font-weight:500; color:var(--c-ink-2); }
        .form-control, .form-select {
            width:100%; padding:8px 12px; border:1px solid var(--c-border-md);
            border-radius:var(--radius-md); background:var(--c-surface); color:var(--c-ink);
            font-size:.9375rem; font-family:inherit; outline:none; transition:.15s;
        }
        .form-control:focus, .form-select:focus { border-color:var(--c-blue); box-shadow:0 0 0 3px rgba(37,99,235,.1); }
        .divider { border:none; border-top:1px solid var(--c-border); margin:1.25rem 0; }
        .page-title { font-family:var(--font-display); font-size:1.5rem; letter-spacing:-.02em; color:var(--c-ink); }
        .page-sub { font-size:.875rem; color:var(--c-ink-2); margin-top:.25rem; }
    </style>

    @await RenderSectionAsync("Styles", required: false)
</head>
<body>

<!-- SIDEBAR -->
<aside class="sidebar">
    <div class="sb-header">
        <a class="sb-logo" href="/Xe/TrangChu">
            <div class="sb-logo-icon"><i class="fa-solid fa-motorcycle"></i></div>
            MotoRent
        </a>
    </div>

    <div class="sb-nav">
        <div class="sb-label">Tổng quan</div>
        <a class="sb-link @IsActive("Admin")" href="/Xe/Admin">
            <i class="fa-regular fa-grid-2"></i> Dashboard
        </a>

        <div class="sb-label" style="margin-top:.75rem;">Quản lý</div>
        <a class="sb-link @IsActive("DonDatXe")" href="/DonDatXe">
            <i class="fa-regular fa-file-lines"></i> Đơn thuê xe
        </a>
        <a class="sb-link @IsActive("DanhSach")" href="/Xe/DanhSach">
            <i class="fa-regular fa-motorcycle"></i> Kho xe
        </a>
        <a class="sb-link @IsActive("User")" href="/User">
            <i class="fa-regular fa-users"></i> Người dùng
        </a>

        <div class="sb-label" style="margin-top:.75rem;">Hệ thống</div>
        <a class="sb-link" href="/Xe/TrangChu" target="_blank">
            <i class="fa-regular fa-arrow-up-right-from-square"></i> Xem website
        </a>
    </div>

    <div class="sb-footer">
        <div class="sb-user">
            <div class="sb-avatar">@(user?.Length > 0 ? user[0].ToString().ToUpper() : "A")</div>
            <div>
                <div class="sb-user-name">@user</div>
                <div class="sb-user-role">Administrator</div>
            </div>
        </div>
        <a href="/Auth/Logout" class="btn btn-ghost btn-sm" style="width:100%; margin-top:.375rem; justify-content:center;">
            <i class="fa-regular fa-arrow-right-from-bracket" style="font-size:12px;"></i>
            Đăng xuất
        </a>
    </div>
</aside>

<!-- MAIN -->
<div class="main-wrap">
    <header class="topbar">
        <div class="topbar-breadcrumb">
            Admin /
            <span>@(ViewData["Title"] ?? "Dashboard")</span>
        </div>
        <div class="topbar-right">
            <a class="btn btn-outline btn-sm" href="/DonDatXe/Create">
                <i class="fa-regular fa-plus" style="font-size:11px;"></i>
                Thêm đơn
            </a>
        </div>
    </header>

    <main class="main-content">
        @RenderBody()
    </main>
</div>

@await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

---

### `Views/xe/TrangChu.cshtml`

```razor
@model List<Thuexemay.Models.XeMay>
@{
    ViewData["Title"] = "Trang chủ";
}

@section Styles {
<style>
    /* HERO */
    .hero {
        border-bottom: 1px solid var(--c-border);
        padding: 5rem 2rem 4rem;
        text-align: center;
        background: var(--c-surface);
    }
    .hero-eyebrow {
        display: inline-flex; align-items: center; gap: 6px;
        padding: 4px 12px; border-radius: var(--radius-pill);
        border: 1px solid var(--c-border-md);
        font-size: .75rem; font-weight: 500; color: var(--c-ink-2);
        margin-bottom: 1.5rem;
    }
    .hero-eyebrow span { width: 6px; height: 6px; border-radius: 50%; background: var(--c-green); display:block; }
    .hero-title {
        font-family: var(--font-display);
        font-size: clamp(2.5rem, 5vw, 4rem);
        line-height: 1.1; letter-spacing: -.02em;
        color: var(--c-ink); margin-bottom: 1.25rem;
        max-width: 700px; margin-left: auto; margin-right: auto;
    }
    .hero-title em { font-style: italic; color: var(--c-ink-2); }
    .hero-sub {
        font-size: 1.0625rem; color: var(--c-ink-2);
        max-width: 480px; margin: 0 auto 2.5rem;
        line-height: 1.7;
    }
    .hero-cta { display: flex; align-items: center; justify-content: center; gap: .75rem; flex-wrap: wrap; }

    /* TRUST BAR */
    .trust-bar {
        border-bottom: 1px solid var(--c-border);
        background: var(--c-bg);
        padding: 1rem 2rem;
        display: flex; align-items: center; justify-content: center;
        gap: 2.5rem; flex-wrap: wrap;
    }
    .trust-item {
        display: flex; align-items: center; gap: 8px;
        font-size: .8125rem; color: var(--c-ink-2);
    }
    .trust-item i { color: var(--c-ink-3); font-size: 14px; }

    /* SEARCH + FILTER */
    .filter-bar {
        background: var(--c-surface); border-bottom: 1px solid var(--c-border);
        padding: .875rem 2rem;
        display: flex; align-items: center; gap: .75rem; flex-wrap: wrap;
    }
    .filter-bar-inner { max-width: 1280px; margin: 0 auto; width: 100%; display: flex; align-items: center; gap: .75rem; flex-wrap: wrap; }
    .search-box {
        position: relative; flex: 1; min-width: 220px;
    }
    .search-box i { position: absolute; left: 12px; top: 50%; transform: translateY(-50%); color: var(--c-ink-3); font-size: 13px; }
    .search-box input { padding-left: 36px; }
    .filter-count { font-size: .8125rem; color: var(--c-ink-3); margin-left: auto; white-space: nowrap; }

    /* XE GRID */
    .xe-section { max-width: 1280px; margin: 0 auto; padding: 2.5rem 2rem; }
    .xe-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 1.25rem; }

    /* XE CARD */
    .xe-card {
        background: var(--c-surface); border: 1px solid var(--c-border);
        border-radius: var(--radius-xl); overflow: hidden;
        transition: border-color .2s, box-shadow .2s;
        display: flex; flex-direction: column;
    }
    .xe-card:hover { border-color: var(--c-border-md); box-shadow: var(--shadow-md); }
    .xe-card-img {
        aspect-ratio: 16/10; overflow: hidden;
        background: var(--c-bg);
    }
    .xe-card-img img { width: 100%; height: 100%; object-fit: cover; transition: transform .3s; }
    .xe-card:hover .xe-card-img img { transform: scale(1.04); }
    .xe-card-body { padding: 1rem 1.25rem 1.25rem; flex: 1; display: flex; flex-direction: column; }
    .xe-card-name { font-size: .9375rem; font-weight: 600; color: var(--c-ink); letter-spacing: -.01em; }
    .xe-card-category { font-size: .75rem; color: var(--c-ink-3); margin-top: 2px; }
    .xe-card-price { margin-top: auto; padding-top: 1rem; display: flex; align-items: flex-end; justify-content: space-between; }
    .xe-price-value { font-size: 1.125rem; font-weight: 600; color: var(--c-ink); letter-spacing: -.02em; }
    .xe-price-unit { font-size: .75rem; color: var(--c-ink-3); font-weight: 400; }

    /* HOW IT WORKS */
    .how-section {
        border-top: 1px solid var(--c-border);
        background: var(--c-surface);
        padding: 4rem 2rem;
    }
    .how-inner { max-width: 1000px; margin: 0 auto; }
    .how-header { text-align: center; margin-bottom: 3rem; }
    .how-header h2 {
        font-family: var(--font-display);
        font-size: 2rem; letter-spacing: -.02em;
        color: var(--c-ink); margin-bottom: .5rem;
    }
    .how-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 2rem; }
    .how-step { text-align: center; }
    .how-step-num {
        width: 40px; height: 40px; border-radius: 50%;
        border: 1px solid var(--c-border-md);
        display: flex; align-items: center; justify-content: center;
        margin: 0 auto 1rem;
        font-size: .75rem; font-weight: 600; color: var(--c-ink-2);
        font-variant-numeric: tabular-nums;
    }
    .how-step-title { font-size: .9375rem; font-weight: 600; margin-bottom: .375rem; }
    .how-step-desc { font-size: .8125rem; color: var(--c-ink-2); line-height: 1.6; }
</style>
}

<!-- HERO -->
<section class="hero">
    <div class="hero-eyebrow">
        <span></span>
        Đang hoạt động tại Hồ Chí Minh
    </div>
    <h1 class="hero-title">
        Thuê xe máy <em>nhanh chóng</em><br/>giá minh bạch
    </h1>
    <p class="hero-sub">
        Hơn 50 mẫu xe đa dạng từ xe số, xe ga đến phân khối lớn. Đặt online, nhận xe trong ngày.
    </p>
    <div class="hero-cta">
        <a class="btn btn-primary btn-lg" asp-controller="Xe" asp-action="DanhSach">
            Xem tất cả xe
        </a>
        <a class="btn btn-outline btn-lg" asp-controller="Xe" asp-action="BangGia">
            Xem bảng giá
        </a>
    </div>
</section>

<!-- TRUST BAR -->
<div class="trust-bar">
    <div class="trust-item"><i class="fa-regular fa-circle-check"></i> Bảo hiểm đầy đủ</div>
    <div class="trust-item"><i class="fa-regular fa-clock"></i> Giao xe trong 2 giờ</div>
    <div class="trust-item"><i class="fa-regular fa-star"></i> 4.9/5 từ 800+ đánh giá</div>
    <div class="trust-item"><i class="fa-regular fa-headset"></i> Hỗ trợ 24/7</div>
    <div class="trust-item"><i class="fa-regular fa-shield"></i> Không phí ẩn</div>
</div>

<!-- SEARCH + FILTER -->
<div class="filter-bar" style="position:sticky; top:60px; z-index:90;">
    <div class="filter-bar-inner">
        <div class="search-box">
            <i class="fa-regular fa-magnifying-glass"></i>
            <input type="search" id="searchInput" class="form-control" placeholder="Tìm xe theo tên..." />
        </div>
        <select id="filterSort" class="form-select" style="width:auto; min-width:160px;">
            <option value="">Sắp xếp mặc định</option>
            <option value="price-asc">Giá tăng dần</option>
            <option value="price-desc">Giá giảm dần</option>
            <option value="name">Theo tên A–Z</option>
        </select>
        <span class="filter-count" id="countLabel">@Model.Count xe</span>
    </div>
</div>

<!-- XE GRID -->
<section class="xe-section">
    <div class="xe-grid" id="xeGrid">
        @foreach (var xe in Model)
        {
            <div class="xe-card" data-name="@xe.TenXe.ToLower()" data-price="@xe.Gia">
                <div class="xe-card-img">
                    <img src="@Url.Content(xe.HinhAnh)" alt="@xe.TenXe"
                         onerror="this.src='/img/default-xe.jpg'" loading="lazy" />
                </div>
                <div class="xe-card-body">
                    <div class="xe-card-name">@xe.TenXe</div>
                    <div class="xe-card-category">Xe cho thuê · ID #@xe.Id</div>
                    <div class="xe-card-price">
                        <div>
                            <div class="xe-price-value">@String.Format("{0:N0}", xe.Gia)</div>
                            <div class="xe-price-unit">VNĐ / ngày</div>
                        </div>
                        <a class="btn btn-primary btn-sm"
                           asp-controller="Xe" asp-action="DatXe"
                           asp-route-ten="@xe.TenXe"
                           asp-route-gia="@xe.Gia"
                           asp-route-img="@xe.HinhAnh">
                            Thuê ngay
                        </a>
                    </div>
                </div>
            </div>
        }
    </div>

    @if (!Model.Any())
    {
        <div style="text-align:center; padding:4rem 0; color:var(--c-ink-3);">
            <i class="fa-regular fa-motorcycle" style="font-size:2.5rem; margin-bottom:1rem;"></i>
            <p style="font-size:1rem;">Chưa có xe nào trong danh sách.</p>
        </div>
    }
</section>

<!-- HOW IT WORKS -->
<section class="how-section">
    <div class="how-inner">
        <div class="how-header">
            <h2>Quy trình thuê xe</h2>
            <p style="color:var(--c-ink-2); font-size:.9375rem;">Đơn giản, nhanh chóng, minh bạch</p>
        </div>
        <div class="how-grid">
            <div class="how-step">
                <div class="how-step-num">01</div>
                <div class="how-step-title">Chọn xe</div>
                <div class="how-step-desc">Duyệt danh sách, xem hình ảnh và giá thuê theo ngày.</div>
            </div>
            <div class="how-step">
                <div class="how-step-num">02</div>
                <div class="how-step-title">Đặt online</div>
                <div class="how-step-desc">Điền thông tin, chọn ngày thuê / trả và phương thức thanh toán.</div>
            </div>
            <div class="how-step">
                <div class="how-step-num">03</div>
                <div class="how-step-title">Nhận xe</div>
                <div class="how-step-desc">Giao xe tận địa chỉ hoặc đến điểm nhận trong 2 giờ sau xác nhận.</div>
            </div>
            <div class="how-step">
                <div class="how-step-num">04</div>
                <div class="how-step-title">Trả xe</div>
                <div class="how-step-desc">Trả xe đúng hẹn tại địa điểm đã chọn. Không phí phát sinh ẩn.</div>
            </div>
        </div>
    </div>
</section>

@section Scripts {
<script>
const cards = Array.from(document.querySelectorAll('.xe-card'));
const grid  = document.getElementById('xeGrid');
const label = document.getElementById('countLabel');

function render() {
    const q    = document.getElementById('searchInput').value.toLowerCase().trim();
    const sort = document.getElementById('filterSort').value;

    let visible = cards.filter(c => !q || c.dataset.name.includes(q));

    if (sort === 'price-asc')  visible.sort((a,b) => +a.dataset.price - +b.dataset.price);
    if (sort === 'price-desc') visible.sort((a,b) => +b.dataset.price - +a.dataset.price);
    if (sort === 'name')       visible.sort((a,b) => a.dataset.name.localeCompare(b.dataset.name));

    cards.forEach(c => { c.style.display = 'none'; });
    visible.forEach(c => { c.style.display = 'flex'; grid.appendChild(c); });
    label.textContent = visible.length + ' xe';
}

document.getElementById('searchInput').addEventListener('input', render);
document.getElementById('filterSort').addEventListener('change', render);
</script>
}
```

---

### `Views/xe/DatXe.cshtml`

```razor
@using Thuexemay.Models
@{
    ViewData["Title"] = "Đặt xe";
    var ten = ViewBag.TenXe ?? "";
    var gia = (int)(ViewBag.Gia ?? 0);
    var img = ViewBag.HinhAnh ?? "/img/default-xe.jpg";
}

@section Styles {
<style>
    .booking-wrap {
        display: grid;
        grid-template-columns: 1fr 380px;
        gap: 2rem;
        max-width: 960px; margin: 2.5rem auto; padding: 0 2rem;
        align-items: start;
    }
    @@media (max-width: 720px) {
        .booking-wrap { grid-template-columns: 1fr; }
        .booking-summary { order: -1; }
    }

    /* Stepper */
    .stepper {
        display: flex; align-items: center; gap: 0;
        margin-bottom: 2rem; padding-bottom: 2rem;
        border-bottom: 1px solid var(--c-border);
    }
    .step-item { display: flex; align-items: center; gap: 8px; }
    .step-dot {
        width: 24px; height: 24px; border-radius: 50%;
        border: 2px solid var(--c-border-md);
        display: flex; align-items: center; justify-content: center;
        font-size: .6875rem; font-weight: 600; color: var(--c-ink-3);
        flex-shrink: 0; transition: all .2s;
    }
    .step-dot.done  { background: var(--c-ink); border-color: var(--c-ink); color: #fff; }
    .step-dot.active { border-color: var(--c-ink); color: var(--c-ink); }
    .step-label { font-size: .8125rem; color: var(--c-ink-2); }
    .step-label.active { font-weight: 500; color: var(--c-ink); }
    .step-line { flex: 1; height: 1px; background: var(--c-border); margin: 0 .75rem; min-width: 24px; }

    /* Form sections */
    .form-section { margin-bottom: 2rem; }
    .form-section-title {
        font-size: .75rem; font-weight: 600; color: var(--c-ink-3);
        text-transform: uppercase; letter-spacing: .08em;
        margin-bottom: 1rem; padding-bottom: .625rem;
        border-bottom: 1px solid var(--c-border);
    }
    .form-row { display: grid; grid-template-columns: 1fr 1fr; gap: .875rem; }

    /* Payment options */
    .payment-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: .625rem; }
    .payment-opt { position: relative; }
    .payment-opt input[type="radio"] { position: absolute; opacity: 0; width: 0; }
    .payment-opt label {
        display: flex; flex-direction: column; align-items: center;
        padding: .875rem .5rem; border: 1px solid var(--c-border-md);
        border-radius: var(--radius-lg); cursor: pointer;
        font-size: .8125rem; font-weight: 500; color: var(--c-ink-2);
        gap: 6px; transition: all .15s; text-align: center;
    }
    .payment-opt label i { font-size: 1.25rem; color: var(--c-ink-3); }
    .payment-opt input:checked + label {
        border-color: var(--c-ink); background: var(--c-bg);
        color: var(--c-ink);
    }
    .payment-opt input:checked + label i { color: var(--c-ink); }

    /* Summary card */
    .booking-summary .card { position: sticky; top: 80px; }
    .xe-thumb {
        aspect-ratio: 16/10; border-radius: var(--radius-md);
        overflow: hidden; background: var(--c-bg); margin-bottom: 1rem;
    }
    .xe-thumb img { width: 100%; height: 100%; object-fit: cover; }
    .sum-row { display: flex; justify-content: space-between; align-items: center; padding: 6px 0; font-size: .875rem; }
    .sum-row + .sum-row { border-top: 1px solid var(--c-border); }
    .sum-row.total { padding-top: 12px; font-weight: 600; font-size: 1rem; }

    /* Success */
    .success-box {
        text-align: center; padding: 3rem; background: var(--c-surface);
        border: 1px solid var(--c-border); border-radius: var(--radius-xl);
    }
    .success-icon {
        width: 56px; height: 56px; border-radius: 50%;
        background: var(--c-green-light); color: var(--c-green);
        display: flex; align-items: center; justify-content: center;
        font-size: 1.375rem; margin: 0 auto 1.25rem;
    }
</style>
}

@if (ViewBag.Result != null)
{
    <div class="page-wrap-narrow">
        <div class="success-box">
            <div class="success-icon"><i class="fa-solid fa-check"></i></div>
            <h2 style="font-family:var(--font-display); font-size:1.75rem; margin-bottom:.5rem;">Đặt xe thành công!</h2>
            <p style="color:var(--c-ink-2); margin-bottom:2rem;">Chúng tôi sẽ xác nhận đơn và liên hệ với bạn trong vòng 30 phút.</p>
            <a class="btn btn-primary" asp-controller="Xe" asp-action="TrangChu">Về trang chủ</a>
        </div>
    </div>
}
else
{
<div class="booking-wrap">
    <!-- LEFT: FORM -->
    <div>
        <!-- Stepper -->
        <div class="stepper">
            <div class="step-item">
                <div class="step-dot active">1</div>
                <div class="step-label active">Thông tin</div>
            </div>
            <div class="step-line"></div>
            <div class="step-item">
                <div class="step-dot">2</div>
                <div class="step-label">Lịch thuê</div>
            </div>
            <div class="step-line"></div>
            <div class="step-item">
                <div class="step-dot">3</div>
                <div class="step-label">Thanh toán</div>
            </div>
        </div>

        <form method="post" id="bookingForm">
            <input type="hidden" name="TenXe" value="@ten" />
            <input type="hidden" name="HinhAnh" value="@img" />
            <input type="hidden" name="Gia" id="hiddenGia" value="@gia" />

            <!-- Thông tin khách -->
            <div class="form-section">
                <div class="form-section-title">Thông tin khách hàng</div>
                <div style="display:grid; gap:.875rem;">
                    <div class="form-row">
                        <div class="form-group">
                            <label class="form-label">Họ và tên</label>
                            <input name="TenKhach" class="form-control" placeholder="Nguyễn Văn A" required />
                        </div>
                        <div class="form-group">
                            <label class="form-label">Số điện thoại</label>
                            <input name="SDT" class="form-control" placeholder="0912 345 678" required pattern="[0-9]{10}" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Lịch thuê -->
            <div class="form-section">
                <div class="form-section-title">Lịch thuê xe</div>
                <div class="form-row" style="margin-bottom:.875rem;">
                    <div class="form-group">
                        <label class="form-label">Ngày thuê</label>
                        <input type="date" name="NgayThue" id="ngayThue" class="form-control"
                               min="@DateTime.Today.ToString("yyyy-MM-dd")" required />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Ngày trả</label>
                        <input type="date" name="NgayTra" id="ngayTra" class="form-control"
                               min="@DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")" required />
                    </div>
                </div>
                <div id="duration-info" style="display:none; padding:10px 12px; background:var(--c-blue-light); border-radius:var(--radius-md); font-size:.875rem; color:#1D4ED8;">
                    <i class="fa-regular fa-calendar-check"></i>
                    <span id="duration-text"></span>
                </div>
            </div>

            <!-- Địa điểm -->
            <div class="form-section">
                <div class="form-section-title">Địa điểm nhận & trả</div>
                <div style="display:grid; gap:.875rem;">
                    <div class="form-group">
                        <label class="form-label">Địa chỉ nhận xe</label>
                        <input name="DiaChiNhan" class="form-control" placeholder="Số nhà, tên đường, phường, quận..." required />
                        <div class="form-hint">Chúng tôi giao xe miễn phí trong nội thành.</div>
                    </div>
                    <div class="form-group">
                        <label class="form-label">Địa chỉ trả xe</label>
                        <input name="DiaChiTra" class="form-control" placeholder="Để trống nếu giống địa chỉ nhận" />
                    </div>
                </div>
            </div>

            <!-- Thanh toán -->
            <div class="form-section">
                <div class="form-section-title">Phương thức thanh toán</div>
                <div class="payment-grid">
                    <div class="payment-opt">
                        <input type="radio" name="Payment" id="pay-momo" value="Momo" checked />
                        <label for="pay-momo">
                            <i class="fa-solid fa-mobile-screen"></i>
                            Momo
                        </label>
                    </div>
                    <div class="payment-opt">
                        <input type="radio" name="Payment" id="pay-cash" value="TienMat" />
                        <label for="pay-cash">
                            <i class="fa-regular fa-money-bill-1"></i>
                            Tiền mặt
                        </label>
                    </div>
                    <div class="payment-opt">
                        <input type="radio" name="Payment" id="pay-bank" value="NganHang" />
                        <label for="pay-bank">
                            <i class="fa-regular fa-building-columns"></i>
                            Ngân hàng
                        </label>
                    </div>
                </div>
            </div>

            <button type="submit" class="btn btn-primary btn-lg" style="width:100%;">
                Xác nhận đặt xe
                <i class="fa-regular fa-arrow-right"></i>
            </button>
        </form>
    </div>

    <!-- RIGHT: SUMMARY -->
    <div class="booking-summary">
        <div class="card">
            <div class="xe-thumb">
                <img src="@Url.Content(img)" alt="@ten" onerror="this.src='/img/default-xe.jpg'" />
            </div>
            <div style="font-size:.9375rem; font-weight:600; margin-bottom:.25rem;">@ten</div>
            <div style="font-size:.8125rem; color:var(--c-ink-3); margin-bottom:1.25rem;">Xe cho thuê</div>

            <div>
                <div class="sum-row">
                    <span style="color:var(--c-ink-2);">Giá thuê / ngày</span>
                    <span>@String.Format("{0:N0}", gia) VNĐ</span>
                </div>
                <div class="sum-row">
                    <span style="color:var(--c-ink-2);">Số ngày</span>
                    <span id="sum-days">—</span>
                </div>
                <div class="sum-row">
                    <span style="color:var(--c-ink-2);">Giao xe</span>
                    <span style="color:var(--c-green); font-weight:500;">Miễn phí</span>
                </div>
                <div class="sum-row total">
                    <span>Tổng cộng</span>
                    <span id="sum-total">—</span>
                </div>
            </div>

            <div class="divider"></div>
            <div style="font-size:.75rem; color:var(--c-ink-3); line-height:1.6;">
                <i class="fa-regular fa-circle-info" style="margin-right:4px;"></i>
                Giá đã bao gồm bảo hiểm xe và hỗ trợ kỹ thuật 24/7. Chưa bao gồm xăng.
            </div>
        </div>
    </div>
</div>
}

@section Scripts {
<script>
const giaTheoNgay = @gia;

function tinhTien() {
    const t1 = document.getElementById('ngayThue').value;
    const t2 = document.getElementById('ngayTra').value;
    if (!t1 || !t2) return;
    const d1 = new Date(t1), d2 = new Date(t2);
    const days = Math.round((d2 - d1) / 86400000);
    if (days <= 0) {
        document.getElementById('ngayTra').setCustomValidity('Ngày trả phải sau ngày thuê');
        return;
    }
    document.getElementById('ngayTra').setCustomValidity('');
    const total = days * giaTheoNgay;

    document.getElementById('sum-days').textContent = days + ' ngày';
    document.getElementById('sum-total').textContent = total.toLocaleString('vi-VN') + ' VNĐ';

    const info = document.getElementById('duration-info');
    info.style.display = 'block';
    document.getElementById('duration-text').textContent =
        ' Thuê ' + days + ' ngày — tổng ' + total.toLocaleString('vi-VN') + ' VNĐ';
}

document.getElementById('ngayThue').addEventListener('change', tinhTien);
document.getElementById('ngayTra').addEventListener('change', tinhTien);
</script>
}
```

---

### `Views/xe/Admin.cshtml`

```razor
@using Thuexemay.Models
@model Thuexemay.Models.AdminViewModel
@{
    ViewData["Title"] = "Dashboard";
    Layout = "~/Views/Shared/_AdminLayout.cshtml";
}

<div style="display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:1.75rem; gap:1rem; flex-wrap:wrap;">
    <div>
        <h1 class="page-title">Dashboard</h1>
        <p class="page-sub">Tổng quan hoạt động hệ thống — @DateTime.Now.ToString("dd/MM/yyyy")</p>
    </div>
    <a class="btn btn-primary" href="/Xe/DanhSach">
        <i class="fa-regular fa-plus" style="font-size:12px;"></i>
        Thêm xe mới
    </a>
</div>

<!-- STAT CARDS -->
<div class="stat-grid" style="margin-bottom:1.5rem;">
    <div class="stat-card">
        <div class="stat-label">Người dùng</div>
        <div class="stat-value">@ViewBag.CountUsers</div>
        <div class="stat-meta">Tài khoản đã đăng ký</div>
    </div>
    <div class="stat-card">
        <div class="stat-label">Xe máy</div>
        <div class="stat-value">@ViewBag.CountXeMays</div>
        <div class="stat-meta">Trong kho</div>
    </div>
    <div class="stat-card">
        <div class="stat-label">Đơn thuê</div>
        <div class="stat-value">@ViewBag.CountDon</div>
        <div class="stat-meta">Tổng cộng</div>
    </div>
    <div class="stat-card">
        <div class="stat-label">Doanh thu</div>
        <div class="stat-value" style="font-size:1.25rem;">
            @String.Format("{0:N0}", ViewBag.CountThongKe)
        </div>
        <div class="stat-meta">VNĐ (ước tính)</div>
    </div>
</div>

<!-- RECENT ORDERS -->
<div class="card" style="padding:0; overflow:hidden;">
    <div style="padding:1.25rem 1.5rem; border-bottom:1px solid var(--c-border); display:flex; align-items:center; justify-content:space-between;">
        <div>
            <div style="font-size:.9375rem; font-weight:600;">Đơn thuê gần nhất</div>
            <div style="font-size:.75rem; color:var(--c-ink-3); margin-top:2px;">10 đơn mới nhất</div>
        </div>
        <a class="btn btn-outline btn-sm" href="/DonDatXe">Xem tất cả</a>
    </div>

    <div class="table-wrap" style="border:none; border-radius:0;">
        <table class="table">
            <thead>
                <tr>
                    <th>#</th>
                    <th>Khách hàng</th>
                    <th>Xe</th>
                    <th>SĐT</th>
                    <th>Giá</th>
                    <th>Trạng thái</th>
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @if (Model.DonDatXes.Any())
                {
                    @foreach (var don in Model.DonDatXes.Take(10))
                    {
                        var badgeClass = don.TrangThai switch {
                            "Đã duyệt" => "badge-green",
                            "Đang thuê" => "badge-blue",
                            "Đã trả"   => "badge-gray",
                            "Đã hủy"   => "badge-red",
                            _           => "badge-amber"
                        };
                        <tr>
                            <td style="color:var(--c-ink-3); font-variant-numeric:tabular-nums;">#@don.Id</td>
                            <td style="font-weight:500;">@don.TenKhach</td>
                            <td style="color:var(--c-ink-2);">@don.TenXe</td>
                            <td style="color:var(--c-ink-2); font-variant-numeric:tabular-nums;">@don.SDT</td>
                            <td style="font-variant-numeric:tabular-nums; white-space:nowrap;">
                                @String.Format("{0:N0}", don.Gia) đ
                            </td>
                            <td><span class="badge @badgeClass">@don.TrangThai</span></td>
                            <td>
                                <a class="btn btn-ghost btn-sm" href="/DonDatXe/Edit/@don.Id">Sửa</a>
                            </td>
                        </tr>
                    }
                }
                else
                {
                    <tr>
                        <td colspan="7" style="text-align:center; padding:2rem; color:var(--c-ink-3);">
                            Chưa có đơn thuê nào.
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
</div>

<!-- BOTTOM GRID -->
<div style="display:grid; grid-template-columns:1fr 1fr; gap:1.25rem; margin-top:1.25rem;">
    <!-- Xe gần đây -->
    <div class="card" style="padding:0; overflow:hidden;">
        <div style="padding:1.25rem 1.5rem; border-bottom:1px solid var(--c-border); display:flex; align-items:center; justify-content:space-between;">
            <div style="font-size:.9375rem; font-weight:600;">Kho xe</div>
            <a class="btn btn-outline btn-sm" href="/Xe/DanhSach">Quản lý</a>
        </div>
        @foreach (var xe in Model.XeMays.Take(5))
        {
            <div style="display:flex; align-items:center; gap:12px; padding:10px 1.5rem; border-bottom:1px solid var(--c-border);">
                <div style="width:40px; height:40px; border-radius:8px; background:var(--c-bg); overflow:hidden; flex-shrink:0;">
                    <img src="@Url.Content(xe.HinhAnh)" alt="@xe.TenXe" onerror="this.src='/img/default-xe.jpg'"
                         style="width:100%; height:100%; object-fit:cover;" />
                </div>
                <div style="flex:1; min-width:0;">
                    <div style="font-size:.875rem; font-weight:500; white-space:nowrap; overflow:hidden; text-overflow:ellipsis;">@xe.TenXe</div>
                    <div style="font-size:.75rem; color:var(--c-ink-3);">ID #@xe.Id</div>
                </div>
                <div style="font-size:.8125rem; font-weight:500; color:var(--c-ink-2); white-space:nowrap;">
                    @String.Format("{0:N0}", xe.Gia)đ
                </div>
            </div>
        }
    </div>

    <!-- Người dùng -->
    <div class="card" style="padding:0; overflow:hidden;">
        <div style="padding:1.25rem 1.5rem; border-bottom:1px solid var(--c-border); display:flex; align-items:center; justify-content:space-between;">
            <div style="font-size:.9375rem; font-weight:600;">Người dùng</div>
            <a class="btn btn-outline btn-sm" href="/User">Quản lý</a>
        </div>
        @foreach (var u in Model.Users.Take(6))
        {
            <div style="display:flex; align-items:center; gap:12px; padding:10px 1.5rem; border-bottom:1px solid var(--c-border);">
                <div style="width:32px; height:32px; border-radius:50%; background:var(--c-accent); display:flex; align-items:center; justify-content:center; font-size:12px; font-weight:600; color:#fff; flex-shrink:0;">
                    @(u.Ten?.Length > 0 ? u.Ten[0].ToString().ToUpper() : "U")
                </div>
                <div style="flex:1;">
                    <div style="font-size:.875rem; font-weight:500;">@u.Ten</div>
                    <div style="font-size:.75rem; color:var(--c-ink-3);">@u.Email</div>
                </div>
                <span class="badge @(u.Role == "Admin" ? "badge-blue" : "badge-gray")">@u.Role</span>
            </div>
        }
    </div>
</div>
```

---

### `Views/Auth/Login.cshtml`

```razor
@{
    Layout = null;
}
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập — MotoRent</title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link href="https://fonts.googleapis.com/css2?family=DM+Sans:opsz,wght@9..40,300;9..40,400;9..40,500;9..40,600&family=DM+Serif+Display:ital@0;1&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <style>
        :root {
            --font-body:'DM Sans',sans-serif; --font-display:'DM Serif Display',serif;
            --c-bg:#FAFAF8; --c-surface:#FFFFFF; --c-border:#E8E6E0; --c-border-md:#D4D0C8;
            --c-ink:#18181B; --c-ink-2:#52525B; --c-ink-3:#A1A1AA;
            --c-accent:#1A1A2E; --c-blue:#2563EB; --c-blue-light:#EFF6FF;
            --c-red:#DC2626; --c-red-light:#FEF2F2;
            --radius-md:8px; --radius-lg:12px; --radius-xl:16px; --radius-pill:999px;
        }
        *, *::before, *::after { box-sizing:border-box; margin:0; padding:0; }
        html, body { height:100%; font-family:var(--font-body); -webkit-font-smoothing:antialiased; }
        body { display:grid; grid-template-columns:1fr 1fr; background:var(--c-bg); }
        a { color:inherit; text-decoration:none; }

        /* LEFT PANEL */
        .panel-left {
            background: var(--c-accent);
            padding: 3rem;
            display: flex; flex-direction: column;
            color: rgba(255,255,255,.9);
            min-height: 100vh;
        }
        .panel-logo { display:flex; align-items:center; gap:10px; margin-bottom:auto; }
        .panel-logo-icon {
            width:36px; height:36px; border-radius:8px;
            background:rgba(255,255,255,.12); display:flex; align-items:center; justify-content:center;
            color:#fff; font-size:14px;
        }
        .panel-logo-text { font-size:1.0625rem; font-weight:600; color:#fff; }
        .panel-body { flex:1; display:flex; flex-direction:column; justify-content:center; padding:2rem 0; }
        .panel-heading {
            font-family:var(--font-display);
            font-size:clamp(2rem, 3vw, 2.75rem);
            line-height:1.15; letter-spacing:-.02em;
            color:#fff; margin-bottom:1.5rem;
        }
        .panel-heading em { font-style:italic; color:rgba(255,255,255,.6); }
        .panel-features { display:flex; flex-direction:column; gap:.875rem; }
        .panel-feat { display:flex; align-items:flex-start; gap:12px; }
        .panel-feat-dot {
            width:8px; height:8px; border-radius:50%; background:rgba(255,255,255,.4);
            flex-shrink:0; margin-top:6px;
        }
        .panel-feat-text { font-size:.9375rem; color:rgba(255,255,255,.7); line-height:1.5; }
        .panel-footer { font-size:.75rem; color:rgba(255,255,255,.3); padding-top:2rem; border-top:1px solid rgba(255,255,255,.1); }

        /* RIGHT PANEL */
        .panel-right {
            background: var(--c-surface);
            display: flex; align-items: center; justify-content: center;
            padding: 3rem 2rem; min-height:100vh;
            border-left:1px solid var(--c-border);
        }
        .auth-box { width:100%; max-width:380px; }
        .auth-title { font-family:var(--font-display); font-size:1.75rem; letter-spacing:-.02em; color:var(--c-ink); margin-bottom:.375rem; }
        .auth-sub { font-size:.9375rem; color:var(--c-ink-2); margin-bottom:2rem; }

        .form-group { display:flex; flex-direction:column; gap:5px; margin-bottom:1rem; }
        .form-label { font-size:.8125rem; font-weight:500; color:var(--c-ink-2); }
        .input-wrap { position:relative; }
        .input-wrap i { position:absolute; left:12px; top:50%; transform:translateY(-50%); color:var(--c-ink-3); font-size:13px; pointer-events:none; }
        .form-control {
            width:100%; padding:10px 12px 10px 36px;
            border:1px solid var(--c-border-md); border-radius:var(--radius-lg);
            background:var(--c-bg); color:var(--c-ink); font-size:.9375rem;
            font-family:inherit; outline:none; transition:.15s;
        }
        .form-control::placeholder { color:var(--c-ink-3); }
        .form-control:focus { border-color:var(--c-blue); box-shadow:0 0 0 3px rgba(37,99,235,.1); background:var(--c-surface); }
        .form-control-plain { padding:10px 12px; }

        .alert-err {
            background:var(--c-red-light); color:#B91C1C; border:1px solid #FECACA;
            padding:10px 14px; border-radius:var(--radius-md);
            font-size:.875rem; margin-bottom:1.25rem;
            display:flex; align-items:center; gap:8px;
        }

        .btn-submit {
            width:100%; padding:11px; border-radius:var(--radius-lg);
            background:var(--c-accent); color:#fff; border:none;
            font-size:.9375rem; font-weight:500; cursor:pointer;
            font-family:inherit; transition:.15s;
            display:flex; align-items:center; justify-content:center; gap:8px;
        }
        .btn-submit:hover { opacity:.9; }

        .auth-footer { margin-top:1.75rem; padding-top:1.5rem; border-top:1px solid var(--c-border); text-align:center; font-size:.875rem; color:var(--c-ink-2); }
        .auth-footer a { color:var(--c-blue); font-weight:500; }
        .auth-footer a:hover { text-decoration:underline; }

        .divider-or { display:flex; align-items:center; gap:.75rem; margin:1.25rem 0; color:var(--c-ink-3); font-size:.8125rem; }
        .divider-or::before, .divider-or::after { content:''; flex:1; height:1px; background:var(--c-border); }

        @@media (max-width: 680px) {
            body { grid-template-columns:1fr; }
            .panel-left { display:none; }
        }
    </style>
</head>
<body>

<!-- LEFT -->
<div class="panel-left">
    <div class="panel-logo">
        <div class="panel-logo-icon"><i class="fa-solid fa-motorcycle"></i></div>
        <span class="panel-logo-text">MotoRent</span>
    </div>

    <div class="panel-body">
        <h1 class="panel-heading">
            Quản lý thuê xe<br/><em>đơn giản hơn</em><br/>bao giờ hết.
        </h1>
        <div class="panel-features">
            <div class="panel-feat">
                <div class="panel-feat-dot"></div>
                <div class="panel-feat-text">Theo dõi đơn thuê và trạng thái xe thời gian thực</div>
            </div>
            <div class="panel-feat">
                <div class="panel-feat-dot"></div>
                <div class="panel-feat-text">Quản lý khách hàng và lịch sử giao dịch đầy đủ</div>
            </div>
            <div class="panel-feat">
                <div class="panel-feat-dot"></div>
                <div class="panel-feat-text">Báo cáo doanh thu tự động, minh bạch</div>
            </div>
        </div>
    </div>

    <div class="panel-footer">© 2026 MotoRent — Hệ thống thuê xe máy</div>
</div>

<!-- RIGHT -->
<div class="panel-right">
    <div class="auth-box">
        <h2 class="auth-title">Đăng nhập</h2>
        <p class="auth-sub">Nhập thông tin tài khoản để tiếp tục</p>

        @if (ViewBag.Error != null)
        {
            <div class="alert-err">
                <i class="fa-solid fa-triangle-exclamation" style="font-size:13px;"></i>
                @ViewBag.Error
            </div>
        }

        <form asp-controller="Auth" asp-action="Login" method="post">
            @Html.AntiForgeryToken()

            <div class="form-group">
                <label class="form-label">Email đăng nhập</label>
                <div class="input-wrap">
                    <i class="fa-regular fa-envelope"></i>
                    <input type="email" name="Username" class="form-control" placeholder="ban@email.com" required autocomplete="email" />
                </div>
            </div>

            <div class="form-group">
                <label class="form-label">Mật khẩu</label>
                <div class="input-wrap">
                    <i class="fa-regular fa-lock"></i>
                    <input type="password" name="Password" id="pwdInput" class="form-control" placeholder="••••••••" required autocomplete="current-password" />
                    <button type="button" onclick="togglePwd()"
                        style="position:absolute; right:10px; top:50%; transform:translateY(-50%); background:none; border:none; color:var(--c-ink-3); cursor:pointer; padding:4px;">
                        <i class="fa-regular fa-eye" id="eyeIcon" style="font-size:13px;"></i>
                    </button>
                </div>
            </div>

            <div style="display:flex; align-items:center; justify-content:space-between; margin-bottom:1.5rem; font-size:.8125rem;">
                <label style="display:flex; align-items:center; gap:6px; color:var(--c-ink-2); cursor:pointer;">
                    <input type="checkbox" style="accent-color:var(--c-accent);" /> Ghi nhớ đăng nhập
                </label>
                <a href="#" style="color:var(--c-blue);">Quên mật khẩu?</a>
            </div>

            <button type="submit" class="btn-submit">
                Đăng nhập
                <i class="fa-regular fa-arrow-right" style="font-size:13px;"></i>
            </button>
        </form>

        <div class="auth-footer">
            Chưa có tài khoản?
            <a asp-controller="Auth" asp-action="Register">Đăng ký ngay</a>
        </div>
    </div>
</div>

<script>
function togglePwd() {
    const inp = document.getElementById('pwdInput');
    const ico = document.getElementById('eyeIcon');
    if (inp.type === 'password') {
        inp.type = 'text';
        ico.className = 'fa-regular fa-eye-slash';
    } else {
        inp.type = 'password';
        ico.className = 'fa-regular fa-eye';
    }
}
</script>
</body>
</html>
```

---

### `Views/DonDatXe/Index.cshtml`

```razor
@* ======================================================
   Views/DonDatXe/Index.cshtml — Quản lý đơn thuê xe
======================================================= *@
@model IEnumerable<Thuexemay.Models.DonDatXe>
@{
    ViewData["Title"] = "Đơn thuê xe";
    Layout = "~/Views/Shared/_AdminLayout.cshtml";
}

<div style="display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:1.5rem; gap:1rem; flex-wrap:wrap;">
    <div>
        <h1 class="page-title">Đơn thuê xe</h1>
        <p class="page-sub">@Model.Count() đơn tổng cộng</p>
    </div>
    <a class="btn btn-primary" asp-action="Create">
        <i class="fa-regular fa-plus" style="font-size:11px;"></i>
        Tạo đơn mới
    </a>
</div>

<!-- FILTER BAR -->
<div style="display:flex; align-items:center; gap:.625rem; margin-bottom:1rem; flex-wrap:wrap;">
    <input type="search" id="searchOrder" class="form-control" placeholder="Tìm theo tên khách, tên xe..."
           style="max-width:300px;" />
    <select id="filterStatus" class="form-select" style="width:auto; min-width:160px;">
        <option value="">Tất cả trạng thái</option>
        <option value="Chờ duyệt">Chờ duyệt</option>
        <option value="Đã duyệt">Đã duyệt</option>
        <option value="Đang thuê">Đang thuê</option>
        <option value="Đã trả">Đã trả</option>
        <option value="Đã hủy">Đã hủy</option>
    </select>
</div>

<div class="table-wrap">
    <table class="table" id="ordersTable">
        <thead>
            <tr>
                <th>Mã đơn</th>
                <th>Khách hàng</th>
                <th>Xe</th>
                <th>Địa chỉ nhận</th>
                <th>Thanh toán</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var don in Model)
            {
                var badge = don.TrangThai switch {
                    "Đã duyệt" => "badge-green",
                    "Đang thuê" => "badge-blue",
                    "Đã trả"   => "badge-gray",
                    "Đã hủy"   => "badge-red",
                    _           => "badge-amber"
                };
                <tr data-search="@don.TenKhach.ToLower() @don.TenXe.ToLower()"
                    data-status="@don.TrangThai">
                    <td style="color:var(--c-ink-3); font-variant-numeric:tabular-nums; font-size:.8125rem;">#@don.Id</td>
                    <td>
                        <div style="font-weight:500; font-size:.875rem;">@don.TenKhach</div>
                        <div style="font-size:.75rem; color:var(--c-ink-3);">@don.SDT</div>
                    </td>
                    <td style="font-size:.875rem; color:var(--c-ink-2);">@don.TenXe</td>
                    <td style="font-size:.8125rem; color:var(--c-ink-2); max-width:180px; overflow:hidden; text-overflow:ellipsis; white-space:nowrap;">@don.DiaChiNhan</td>
                    <td style="font-size:.8125rem; color:var(--c-ink-2);">@don.Payment</td>
                    <td>
                        <form asp-action="CapNhatTrangThai" method="post" style="display:flex; align-items:center; gap:6px;">
                            <input type="hidden" name="id" value="@don.Id" />
                            <select name="trangThai" class="form-select" style="font-size:.75rem; padding:4px 8px; height:auto; min-width:130px;">
                                <option value="Chờ duyệt"  @(don.TrangThai=="Chờ duyệt"  ? "selected":"")>Chờ duyệt</option>
                                <option value="Đã duyệt"   @(don.TrangThai=="Đã duyệt"   ? "selected":"")>Đã duyệt</option>
                                <option value="Đang thuê"  @(don.TrangThai=="Đang thuê"  ? "selected":"")>Đang thuê</option>
                                <option value="Đã trả"     @(don.TrangThai=="Đã trả"     ? "selected":"")>Đã trả</option>
                                <option value="Đã hủy"     @(don.TrangThai=="Đã hủy"     ? "selected":"")>Đã hủy</option>
                            </select>
                            <button type="submit" class="btn btn-ghost btn-sm">Lưu</button>
                        </form>
                    </td>
                    <td>
                        <div style="display:flex; align-items:center; gap:.25rem;">
                            <a class="btn btn-outline btn-sm" asp-action="Edit" asp-route-id="@don.Id">Sửa</a>
                            <a class="btn btn-ghost btn-sm" style="color:var(--c-red);"
                               asp-action="Delete" asp-route-id="@don.Id"
                               onclick="return confirm('Xóa đơn #@don.Id?')">Xóa</a>
                        </div>
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>

@if (!Model.Any())
{
    <div style="text-align:center; padding:3rem; color:var(--c-ink-3);">
        <i class="fa-regular fa-file-lines" style="font-size:2rem; margin-bottom:.75rem; display:block;"></i>
        Chưa có đơn thuê nào.
    </div>
}

@section Scripts {
<script>
function filterTable() {
    const q  = document.getElementById('searchOrder').value.toLowerCase();
    const st = document.getElementById('filterStatus').value;
    document.querySelectorAll('#ordersTable tbody tr').forEach(tr => {
        const matchQ  = !q  || tr.dataset.search.includes(q);
        const matchSt = !st || tr.dataset.status === st;
        tr.style.display = matchQ && matchSt ? '' : 'none';
    });
}
document.getElementById('searchOrder').addEventListener('input', filterTable);
document.getElementById('filterStatus').addEventListener('change', filterTable);
</script>
}
```

---

### `Views/User/Index.cshtml`

```razor
@* ======================================================
   Views/User/Index.cshtml — Quản lý người dùng
======================================================= *@
@model IEnumerable<Thuexemay.Models.User>
@{
    ViewData["Title"] = "Người dùng";
    Layout = "~/Views/Shared/_AdminLayout.cshtml";
}

<div style="display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:1.5rem; gap:1rem; flex-wrap:wrap;">
    <div>
        <h1 class="page-title">Người dùng</h1>
        <p class="page-sub">@Model.Count() tài khoản — @Model.Count(u => u.Role == "Admin") admin, @Model.Count(u => u.Role != "Admin") khách</p>
    </div>
    <a class="btn btn-primary" asp-action="Create">
        <i class="fa-regular fa-plus" style="font-size:11px;"></i>
        Thêm người dùng
    </a>
</div>

<div style="margin-bottom:1rem;">
    <input type="search" id="searchUser" class="form-control" placeholder="Tìm theo tên hoặc email..."
           style="max-width:320px;" />
</div>

<div class="table-wrap">
    <table class="table" id="userTable">
        <thead>
            <tr>
                <th>Người dùng</th>
                <th>Email</th>
                <th>Vai trò</th>
                <th>Thao tác</th>
            </tr>
        </thead>
        <tbody>
            @if (Model.Any())
            {
                @foreach (var u in Model)
                {
                    <tr data-search="@u.Ten.ToLower() @u.Email.ToLower()">
                        <td>
                            <div style="display:flex; align-items:center; gap:10px;">
                                <div style="width:32px; height:32px; border-radius:50%; background:var(--c-accent); color:#fff; font-size:12px; font-weight:600; display:flex; align-items:center; justify-content:center; flex-shrink:0;">
                                    @(u.Ten?.Length > 0 ? u.Ten[0].ToString().ToUpper() : "U")
                                </div>
                                <div style="font-size:.875rem; font-weight:500;">@u.Ten</div>
                            </div>
                        </td>
                        <td style="font-size:.875rem; color:var(--c-ink-2);">@u.Email</td>
                        <td>
                            <span class="badge @(u.Role == "Admin" ? "badge-blue" : "badge-gray")">
                                @u.Role
                            </span>
                        </td>
                        <td>
                            @if (u.Role != "Admin")
                            {
                                <a class="btn btn-ghost btn-sm" style="color:var(--c-red);"
                                   asp-action="Delete" asp-route-id="@u.Id"
                                   onclick="return confirm('Xóa tài khoản @u.Ten?')">
                                    Xóa
                                </a>
                            }
                            else
                            {
                                <span style="font-size:.75rem; color:var(--c-ink-3);">Hệ thống</span>
                            }
                        </td>
                    </tr>
                }
            }
            else
            {
                <tr>
                    <td colspan="4" style="text-align:center; padding:2.5rem; color:var(--c-ink-3);">
                        Chưa có người dùng nào.
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>

@section Scripts {
<script>
document.getElementById('searchUser').addEventListener('input', function() {
    const q = this.value.toLowerCase();
    document.querySelectorAll('#userTable tbody tr[data-search]').forEach(tr => {
        tr.style.display = !q || tr.dataset.search.includes(q) ? '' : 'none';
    });
});
</script>
}
```

---

*File này được tạo tự động bằng Claude — Cập nhật lần cuối: 21/04/2026*
