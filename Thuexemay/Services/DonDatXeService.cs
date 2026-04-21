using Microsoft.EntityFrameworkCore;
using Thuexemay.Data;
using Thuexemay.Models;

namespace Thuexemay.Services
{
    /// <summary>
    /// Service quản lý đơn đặt xe
    /// </summary>
    public class DonDatXeService : IDonDatXeService
    {
        private readonly AppDbContext _context;
        private readonly IXeService _xeService;

        public DonDatXeService(AppDbContext context, IXeService xeService)
        {
            _context = context;
            _xeService = xeService;
        }

        public async Task<List<DonDatXe>> GetAllAsync()
        {
            return await _context.DonDatXes
                .Include(d => d.XeMay)
                .Include(d => d.User)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }

        public async Task<List<DonDatXe>> GetByTrangThaiAsync(TrangThaiDon trangThai)
        {
            return await _context.DonDatXes
                .Where(d => d.TrangThai == trangThai)
                .Include(d => d.XeMay)
                .Include(d => d.User)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }

        public async Task<List<DonDatXe>> GetByUserIdAsync(int userId)
        {
            return await _context.DonDatXes
                .Where(d => d.UserId == userId)
                .Include(d => d.XeMay)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }

        public async Task<List<DonDatXe>> GetBySDTAsync(string sdt)
        {
            var normalizedSDT = sdt.Trim();
            return await _context.DonDatXes
                .Where(d => d.SDT == normalizedSDT)
                .Include(d => d.XeMay)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }

        public async Task<List<DonDatXe>> GetBySearchAsync(string query)
        {
            var results = new List<DonDatXe>();
            if (string.IsNullOrEmpty(query)) return results;

            var cleanQuery = query.Trim();

            // 1. Tìm theo ID nếu là số
            if (int.TryParse(cleanQuery.Replace("#", ""), out int id))
            {
                var order = await GetByIdAsync(id);
                if (order != null) results.Add(order);
            }

            // 2. Tìm theo SDT (clean query)
            var sdtMatches = await _context.DonDatXes
                .Where(d => d.SDT.Contains(cleanQuery) || cleanQuery.Contains(d.SDT))
                .Include(d => d.XeMay)
                .ToListAsync();
            
            foreach (var match in sdtMatches)
            {
                if (!results.Any(r => r.Id == match.Id))
                    results.Add(match);
            }

            return results.OrderByDescending(d => d.NgayDat).ToList();
        }

        public async Task<DonDatXe?> GetByIdAsync(int id)
        {
            return await _context.DonDatXes
                .Include(d => d.XeMay)
                .Include(d => d.User)
                .Include(d => d.ThanhToan)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<DonDatXe> CreateAsync(DonDatXe don, PhuongThucTT phuongThuc)
        {
            // Validate dates
            if (don.NgayTra < don.NgayThue)
                throw new InvalidOperationException("Ngày trả phải sau hoặc bằng ngày thuê");

            // Kiểm tra xe có sẵn
            var isAvailable = await _xeService.IsAvailableAsync(don.XeMayId, don.NgayThue, don.NgayTra);
            if (!isAvailable)
                throw new InvalidOperationException("Xe không khả dụng trong khoảng thời gian này");

            // Tính tổng tiền
            don.TongTien = await TinhTongTienAsync(don.XeMayId, don.NgayThue, don.NgayTra);

            _context.DonDatXes.Add(don);
            await _context.SaveChangesAsync();

            // Tạo bản ghi thanh toán
            var thanhToan = new ThanhToan
            {
                DonDatXeId = don.Id,
                SoTien = don.TongTien,
                PhuongThuc = phuongThuc.ToString(),
                TrangThai = "ChuaThanhToan",
                NgayTao = DateTime.UtcNow
            };
            _context.ThanhToans.Add(thanhToan);
            await _context.SaveChangesAsync();

            // Cập nhật trạng thái xe
            var xe = await _xeService.GetByIdAsync(don.XeMayId);
            if (xe != null)
            {
                xe.TrangThai = TrangThaiXe.DangChoThue;
                await _xeService.UpdateAsync(xe);
            }

            return don;
        }

        public async Task CapNhatTrangThaiAsync(int id, TrangThaiDon trangThai)
        {
            var don = await _context.DonDatXes.FindAsync(id);
            if (don == null)
                throw new InvalidOperationException("Không tìm thấy đơn đặt xe");

            don.TrangThai = trangThai;
            don.NgayCapNhat = DateTime.UtcNow;

            // Cập nhật trạng thái xe tương ứng
            var xe = await _xeService.GetByIdAsync(don.XeMayId);
            if (xe != null)
            {
                xe.TrangThai = trangThai switch
                {
                    TrangThaiDon.DangThue => TrangThaiXe.DangChoThue,
                    TrangThaiDon.DaTra or TrangThaiDon.DaHuy => TrangThaiXe.SanSang,
                    _ => xe.TrangThai
                };
                await _xeService.UpdateAsync(xe);
            }

            await _context.SaveChangesAsync();
        }

        public async Task HuyDonAsync(int id)
        {
            await CapNhatTrangThaiAsync(id, TrangThaiDon.DaHuy);
        }

        public async Task<decimal> TinhTongTienAsync(int xeId, DateOnly ngayThue, DateOnly ngayTra)
        {
            var xe = await _xeService.GetByIdAsync(xeId);
            if (xe == null)
                throw new InvalidOperationException("Không tìm thấy xe");

            int soNgay = ngayTra.DayNumber - ngayThue.DayNumber;
            if (soNgay <= 0) soNgay = 1; // Tối thiểu 1 ngày

            return xe.GiaTheoNgay * soNgay;
        }

        public async Task<ThongKeViewModel> GetThongKeAsync()
        {
            var today = DateTime.UtcNow;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

            return new ThongKeViewModel
            {
                TongDon = await _context.DonDatXes.CountAsync(),
                DonChoDuyet = await _context.DonDatXes.CountAsync(d => d.TrangThai == TrangThaiDon.ChoDuyet),
                DonDangThue = await _context.DonDatXes.CountAsync(d => d.TrangThai == TrangThaiDon.DangThue),
                DonDaTra = await _context.DonDatXes.CountAsync(d => d.TrangThai == TrangThaiDon.DaTra),
                TongDoanhThu = await _context.DonDatXes
                    .Where(d => d.TrangThai == TrangThaiDon.DaTra)
                    .SumAsync(d => (decimal?)d.TongTien) ?? 0,
                DoanhThuThangNay = await _context.DonDatXes
                    .Where(d => d.TrangThai == TrangThaiDon.DaTra && d.NgayDat >= firstDayOfMonth)
                    .SumAsync(d => (decimal?)d.TongTien) ?? 0,
                SoXeSanSang = await _context.XeMays.CountAsync(x => x.TrangThai == TrangThaiXe.SanSang),
                SoXeDangThue = await _context.XeMays.CountAsync(x => x.TrangThai == TrangThaiXe.DangChoThue),
                TongUsers = await _context.Users.CountAsync()
            };
        }

        public async Task XacNhanThanhToanAsync(int id)
        {
            var don = await _context.DonDatXes.Include(d => d.ThanhToan).FirstOrDefaultAsync(d => d.Id == id);
            if (don == null) throw new InvalidOperationException("Không tìm thấy đơn hàng");

            if (don.ThanhToan != null)
            {
                don.ThanhToan.TrangThai = "DaThanhToan";
                don.ThanhToan.NgayThanhToan = DateTime.UtcNow;
            }
            else
            {
                // Nếu chưa có bản ghi thanh toán, tạo mới
                don.ThanhToan = new ThanhToan
                {
                    DonDatXeId = don.Id,
                    SoTien = don.TongTien,
                    PhuongThuc = "TienMat",
                    TrangThai = "DaThanhToan",
                    NgayThanhToan = DateTime.UtcNow,
                    NgayTao = DateTime.UtcNow
                };
            }

            await _context.SaveChangesAsync();
        }

        public async Task XoaAsync(int id)
        {
            var don = await _context.DonDatXes.FindAsync(id);
            if (don != null)
            {
                // Cập nhật lại trạng thái xe nếu đơn bị xóa (về Sẵn sàng)
                var xe = await _context.XeMays.FindAsync(don.XeMayId);
                if (xe != null && don.TrangThai != TrangThaiDon.DaTra)
                {
                    xe.TrangThai = TrangThaiXe.SanSang;
                }

                _context.DonDatXes.Remove(don);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(DonDatXe don)
        {
            _context.Entry(don).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
