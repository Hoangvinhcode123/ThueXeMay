using Microsoft.EntityFrameworkCore;
using Thuexemay.Data;
using Thuexemay.Models;

namespace Thuexemay.Services
{
    /// <summary>
    /// Service quản lý xe
    /// </summary>
    public class XeService : IXeService
    {
        private readonly AppDbContext _context;

        public XeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<XeMay>> GetAllAsync()
        {
            return await _context.XeMays
                .Include(x => x.DanhMucXe)
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();
        }

        public async Task<List<XeMay>> GetAllAsync(string? search, int? danhMucId, decimal? giaTu, decimal? giaDen)
        {
            var query = _context.XeMays
                .Include(x => x.DanhMucXe)
                .AsQueryable();

            // Filter by search term
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(x =>
                    x.TenXe.ToLower().Contains(searchLower) ||
                    (x.MoTa != null && x.MoTa.ToLower().Contains(searchLower)) ||
                    (x.BienSo != null && x.BienSo.ToLower().Contains(searchLower)));
            }

            // Filter by category
            if (danhMucId.HasValue)
            {
                query = query.Where(x => x.DanhMucXeId == danhMucId.Value);
            }

            // Filter by price range
            if (giaTu.HasValue)
            {
                query = query.Where(x => x.GiaTheoNgay >= giaTu.Value);
            }

            if (giaDen.HasValue)
            {
                query = query.Where(x => x.GiaTheoNgay <= giaDen.Value);
            }

            return await query
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();
        }

        public async Task<List<XeMay>> GetAvailableAsync()
        {
            return await _context.XeMays
                .Where(x => x.TrangThai == TrangThaiXe.SanSang)
                .Include(x => x.DanhMucXe)
                .OrderByDescending(x => x.NgayTao)
                .ToListAsync();
        }

        public async Task<XeMay?> GetByIdAsync(int id)
        {
            return await _context.XeMays
                .Include(x => x.DanhMucXe)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<XeMay> CreateAsync(XeMay xe)
        {
            _context.XeMays.Add(xe);
            await _context.SaveChangesAsync();
            return xe;
        }

        public async Task UpdateAsync(XeMay xe)
        {
            _context.Entry(xe).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var xe = await _context.XeMays.FindAsync(id);
            if (xe != null)
            {
                _context.XeMays.Remove(xe);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.XeMays.AnyAsync(e => e.Id == id);
        }

        public async Task<bool> IsAvailableAsync(int xeId, DateOnly ngayThue, DateOnly ngayTra, int? excludeDonId = null)
        {
            // Kiểm tra xe có tồn tại và đang sẵn sàng
            var xe = await _context.XeMays.FindAsync(xeId);
            if (xe == null || xe.TrangThai == TrangThaiXe.BaoDuong || xe.TrangThai == TrangThaiXe.Khoa)
                return false;

            // Kiểm tra có đơn nào trùng lịch không
            var activeStatuses = new[] { TrangThaiDon.ChoDuyet, TrangThaiDon.DaDuyet, TrangThaiDon.DangThue };
            var query = _context.DonDatXes
                .Where(d => d.XeMayId == xeId)
                .Where(d => activeStatuses.Contains(d.TrangThai))
                .Where(d =>
                    // Ngày thuê mới nằm trong khoảng của đơn cũ
                    (ngayThue >= d.NgayThue && ngayThue <= d.NgayTra) ||
                    // Ngày trả mới nằm trong khoảng của đơn cũ
                    (ngayTra >= d.NgayThue && ngayTra <= d.NgayTra) ||
                    // Khoảng thời gian mới bao trùm đơn cũ
                    (ngayThue <= d.NgayThue && ngayTra >= d.NgayTra));

            // Loại trừ đơn đang edit (nếu có)
            if (excludeDonId.HasValue)
            {
                query = query.Where(d => d.Id != excludeDonId.Value);
            }

            var conflictingOrders = await query.AnyAsync();
            return !conflictingOrders;
        }
    }
}
