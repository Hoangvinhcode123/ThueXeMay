using Thuexemay.Data;
using Thuexemay.Models;
using Thuexemay.Services;

namespace Thuexemay
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            // Seed Danh Muc Xe
            if (!context.DanhMucXes.Any())
            {
                var danhMucs = new List<DanhMucXe>
                {
                    new DanhMucXe { TenDanhMuc = "Xe số", Icon = "fa-motorcycle", MoTa = "Xe số phổ thông, tiết kiệm nhiên liệu", IsActive = true },
                    new DanhMucXe { TenDanhMuc = "Xe tay ga", Icon = "fa-scooter", MoTa = "Xe tay ga hiện đại, tiện lợi", IsActive = true },
                    new DanhMucXe { TenDanhMuc = "Xe phân khối lớn", Icon = "fa-biking", MoTa = "Xe PKL mạnh mẽ, phong cách", IsActive = true },
                    new DanhMucXe { TenDanhMuc = "Xe điện", Icon = "fa-bolt", MoTa = "Xe điện thân thiện môi trường", IsActive = true }
                };
                context.DanhMucXes.AddRange(danhMucs);
                context.SaveChanges();
            }

            // Seed Users với BCrypt hash
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User
                    {
                        Ten = "Admin",
                        Email = "admin@thuexemay.com",
                        MatKhauHash = AuthService.HashPassword("Admin@123"),
                        SDT = "0909123456",
                        Role = "Admin",
                        IsActive = true,
                        NgayTao = DateTime.UtcNow
                    },
                    new User
                    {
                        Ten = "Nguyễn Văn A",
                        Email = "user1@example.com",
                        MatKhauHash = AuthService.HashPassword("User@123"),
                        SDT = "0909876543",
                        Role = "User",
                        IsActive = true,
                        NgayTao = DateTime.UtcNow
                    },
                    new User
                    {
                        Ten = "Trần Thị B",
                        Email = "user2@example.com",
                        MatKhauHash = AuthService.HashPassword("User@123"),
                        SDT = "0909567890",
                        Role = "User",
                        IsActive = true,
                        NgayTao = DateTime.UtcNow
                    }
                };
                context.Users.AddRange(users);
                context.SaveChanges();
            }

            // Seed Xe May
            var xeMaysToSeed = new List<XeMay>
            {
                new XeMay { TenXe = "Honda Wave Alpha", GiaTheoNgay = 80000, GiaTheoGio = 15000, HinhAnh = "/img/6-1.jpg", MoTa = "Xe số bền bỉ, tiết kiệm xăng, phù hợp đi phố", BienSo = "59A1-12345", NamSanXuat = 2022, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe số")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Honda Vision", GiaTheoNgay = 120000, GiaTheoGio = 20000, HinhAnh = "/img/6-2.jpg", MoTa = "Xe tay ga phổ thông, thiết kế trẻ trung", BienSo = "59A1-23456", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Yamaha NVX", GiaTheoNgay = 150000, GiaTheoGio = 25000, HinhAnh = "/img/6-3.jpg", MoTa = "Xe tay ga thể thao, động cơ mạnh mẽ", BienSo = "59A1-34567", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Honda Air Blade", GiaTheoNgay = 140000, GiaTheoGio = 25000, HinhAnh = "/img/6-4.jpg", MoTa = "Xe tay ga cao cấp, cốp rộng rãi", BienSo = "59A1-45678", NamSanXuat = 2022, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Honda SH 150i", GiaTheoNgay = 250000, GiaTheoGio = 40000, HinhAnh = "/img/6-5.jpg", MoTa = "Xe tay ga hạng sang, đẳng cấp doanh nhân", BienSo = "59A1-56789", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Yamaha Exciter 155", GiaTheoNgay = 180000, GiaTheoGio = 30000, HinhAnh = "/img/6-6.jpg", MoTa = "Xe côn tay thể thao, phong cách trẻ", BienSo = "59A1-67890", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe số")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Yamaha Sirius", GiaTheoNgay = 70000, GiaTheoGio = 12000, HinhAnh = "/img/6-7.jpg", MoTa = "Xe số phổ thông, giá rẻ, bền bỉ", BienSo = "59A1-78901", NamSanXuat = 2021, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe số")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Honda Winner X", GiaTheoNgay = 200000, GiaTheoGio = 35000, HinhAnh = "/img/6-8.jpg", MoTa = "Xe côn tay thể thao, động cơ 150cc mạnh mẽ", BienSo = "59A1-89012", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe phân khối lớn")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Piaggio Vespa Sprint", GiaTheoNgay = 180000, GiaTheoGio = 30000, HinhAnh = "/img/6-9.jpg", MoTa = "Xe tay ga phong cách Ý, thời trang sang trọng", BienSo = "59A1-90123", NamSanXuat = 2022, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Kawasaki Z300", GiaTheoNgay = 350000, GiaTheoGio = 60000, HinhAnh = "/img/6-10.jpg", MoTa = "Xe phân khối lớn 300cc, phong cách naked bike", BienSo = "59A1-01234", NamSanXuat = 2022, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe phân khối lớn")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Honda Vision", GiaTheoNgay = 120000, GiaTheoGio = 20000, HinhAnh = "/img/6-2.jpg", MoTa = "Honda Vision (Chiếc số 2) - Luôn sẵn sàng phục vụ", BienSo = "59A1-88888", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow },
                new XeMay { TenXe = "Honda Vision", GiaTheoNgay = 120000, GiaTheoGio = 20000, HinhAnh = "/img/6-2.jpg", MoTa = "Honda Vision (Chiếc số 3) - Luôn sẵn sàng phục vụ", BienSo = "59A1-99999", NamSanXuat = 2023, TrangThai = TrangThaiXe.SanSang, DanhMucXeId = context.DanhMucXes.FirstOrDefault(d => d.TenDanhMuc == "Xe tay ga")?.Id, NgayTao = DateTime.UtcNow }
            };

            foreach (var xe in xeMaysToSeed)
            {
                if (!context.XeMays.Any(x => x.BienSo == xe.BienSo))
                {
                    context.XeMays.Add(xe);
                }
            }
            context.SaveChanges();
        }
    }
}
