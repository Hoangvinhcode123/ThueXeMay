# Kết nối Database với Docker

## 1. Chạy với Docker (Khuyến nghị)

### Bước 1: Khởi động SQL Server và App

```bash
cd /Users/tranduonghoangvinh/Desktop/Thuexemay

# Chạy production mode
docker compose up --build -d

# Hoặc chạy development mode (hot reload)
docker compose -f docker-compose.yml -f docker-compose.dev.yml up --build -d
```

### Bước 2: Kiểm tra kết nối

```bash
# Xem logs SQL Server
docker compose logs -f sqlserver

# Xem logs App
docker compose logs -f webapp
```

### Bước 3: Truy cập

- **Web App**: http://localhost:8080
- **Adminer (DB Management)**: http://localhost:8081 (nếu dùng dev mode)

---

## 2. Chạy Local (không dùng Docker)

### Yêu cầu
- SQL Server 2019+ hoặc SQL Server Express
- .NET 10 SDK

### Cài đặt SQL Server Local

```bash
# Mac (dùng Docker)
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=ThuXeMay@2026#" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest

# Windows: Cài SQL Server Express
# Linux: xem hướng dẫn Microsoft
```

### Chạy App Local

```bash
cd Thuexemay
dotnet restore
dotnet ef database update   # Áp dụng migrations
dotnet run
```

---

## 3. Connection Strings

### Docker (Container to Container)
```
Server=sqlserver,1433;Database=ThueXeMayDB;User Id=sa;Password=ThuXeMay@2026#;TrustServerCertificate=True;
```

### Local (Host to Container)
```
Server=localhost,1433;Database=ThueXeMayDB;User Id=sa;Password=ThuXeMay@2026#;TrustServerCertificate=True;
```

---

## 4. Lệnh Docker hữu ích

```bash
# Khởi động lại app
docker compose restart webapp

# Rebuild app
docker compose up --build webapp -d

# Vào container SQL Server
docker exec -it thuexemay_sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P "ThuXeMay@2026#" -C

# Vào container App
docker exec -it thuexemay_app /bin/sh

# Xóa tất cả (kể cả data)
docker compose down -v

# Xem trạng thái
docker compose ps
```

---

## 5. Troubleshooting

### Lỗi "Cannot connect to SQL Server"

1. Đợi SQL Server khởi động (30-60s sau khi chạy container)
2. Kiểm tra logs: `docker compose logs sqlserver`
3. Đảm bảo port 1433 không bị chiếm: `lsof -i :1433`

### Lỗi "Login failed for user 'sa'"

1. Reset SQL Server container:
```bash
docker compose down -v
docker compose up -d sqlserver
```

2. Kiểm tra password trong appsettings.json và docker-compose.yml có khớp không

### Lỗi "A network-related error"

1. Đảm bảo `TrustServerCertificate=True` trong connection string
2. Kiểm tra tường lửa không block port 1433
3. Kiểm tra network Docker: `docker network ls`

---

## 6. Database Credentials

| Thông tin | Giá trị |
|-----------|---------|
| Server | localhost:1433 (hoặc sqlserver:1433 trong Docker) |
| Database | ThueXeMayDB |
| Username | sa |
| Password | ThuXeMay@2026# |
| Driver | SQL Server / mssql |
