using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Thuexemay.Data;
using Thuexemay.Models;
using Thuexemay.Services;

namespace Thuexemay.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IXeService _xeService;
        private readonly IDonDatXeService _donDatXeService;

        public AdminController(AppDbContext context, IXeService xeService, IDonDatXeService donDatXeService)
        {
            _context = context;
            _xeService = xeService;
            _donDatXeService = donDatXeService;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var thongKe = await _donDatXeService.GetThongKeAsync();

            var viewModel = new AdminViewModel
            {
                DonDatXes = await _context.DonDatXes
                    .Include(d => d.XeMay)
                    .OrderByDescending(d => d.NgayDat)
                    .Take(10)
                    .ToListAsync(),
                XeMays = await _context.XeMays
                    .Include(x => x.DanhMucXe)
                    .OrderByDescending(x => x.NgayTao)
                    .Take(10)
                    .ToListAsync(),
                Users = await _context.Users
                    .OrderByDescending(u => u.NgayTao)
                    .Take(10)
                    .ToListAsync(),
                ThongKe = thongKe
            };

            // Set thêm ViewBag cho các stat cards (nếu Dashboard.cshtml dùng ViewBag)
            ViewBag.CountUsers = viewModel.Users.Count; // Hoặc dùng thongKe.TongUsers
            ViewBag.CountXeMays = await _context.XeMays.CountAsync();
            ViewBag.CountDon = await _context.DonDatXes.CountAsync();
            ViewBag.CountThongKe = thongKe.TongDoanhThu;

            return View(viewModel);
        }

        // GET: /Admin/DonDatXe
        public async Task<IActionResult> DonDatXe()
        {
            var donList = await _donDatXeService.GetAllAsync();
            return View(donList);
        }

        // POST: Cập nhật trạng thái đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, TrangThaiDon trangThai)
        {
            try
            {
                await _donDatXeService.CapNhatTrangThaiAsync(id, trangThai);
                TempData["Success"] = $"Đã cập nhật trạng thái đơn thành '{trangThai}'!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("DonDatXe");
        }

        // POST: Hủy đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDon(int id)
        {
            try
            {
                await _donDatXeService.HuyDonAsync(id);
                TempData["Success"] = "Đã hủy đơn thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("DonDatXe");
        }

        // POST: Xóa đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaDon(int id)
        {
            try
            {
                await _donDatXeService.XoaAsync(id);
                TempData["Success"] = "Đã xóa đơn hàng vĩnh viễn!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("DonDatXe");
        }

        // POST: Xác nhận thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanThanhToan(int id)
        {
            try
            {
                await _donDatXeService.XacNhanThanhToanAsync(id);
                TempData["Success"] = "Đã xác nhận thanh toán thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("DonDatXe");
        }

        // GET: Chi tiết đơn
        public async Task<IActionResult> ChiTietDon(int id)
        {
            var don = await _donDatXeService.GetByIdAsync(id);
            if (don == null) return NotFound();

            return View(don);
        }

        // GET: /Admin/ThongKe
        public async Task<IActionResult> ThongKe()
        {
            var thongKe = await _donDatXeService.GetThongKeAsync();
            return View(thongKe);
        }

        // GET: /Admin/QuanLyXe
        public async Task<IActionResult> QuanLyXe()
        {
            var xeMays = await _xeService.GetAllAsync();
            var danhMucs = await _context.DanhMucXes.Where(d => d.IsActive).ToListAsync();

            ViewBag.DanhMucs = danhMucs;
            return View(xeMays);
        }

        // POST: Thêm xe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemXe(XeMay xe)
        {
            if (ModelState.IsValid)
            {
                xe.NgayTao = DateTime.UtcNow;
                xe.TrangThai = TrangThaiXe.SanSang;
                // Nếu không có ảnh, dùng ảnh mặc định
                if (string.IsNullOrEmpty(xe.HinhAnh)) xe.HinhAnh = "/img/default-xe.jpg";
                
                await _xeService.CreateAsync(xe);
                TempData["Success"] = "Thêm xe thành công!";
            }
            else
            {
                TempData["Error"] = "Vui lòng kiểm tra lại thông tin xe.";
            }

            return RedirectToAction("QuanLyXe");
        }

        // POST: Cập nhật xe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatXe(int id, string tenXe, decimal giaTheoNgay, string bienSo, int danhMucXeId, TrangThaiXe trangThai, string hinhAnh)
        {
            var xe = await _xeService.GetByIdAsync(id);
            if (xe == null) return NotFound();

            xe.TenXe = tenXe;
            xe.GiaTheoNgay = giaTheoNgay;
            xe.BienSo = bienSo;
            xe.DanhMucXeId = danhMucXeId;
            xe.TrangThai = trangThai;
            xe.HinhAnh = hinhAnh;

            await _xeService.UpdateAsync(xe);
            TempData["Success"] = "Cập nhật xe thành công!";
            return RedirectToAction("QuanLyXe");
        }

        // POST: Xóa xe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaXe(int id)
        {
            try
            {
                await _xeService.DeleteAsync(id);
                TempData["Success"] = "Đã xóa xe thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("QuanLyXe");
        }

        // POST: Thêm xe nhanh bằng Factory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemNhanhFactory(string loai)
        {
            var xeMoi = Thuexemay.DesignPatterns.XeFactory.Create(loai);
            if (xeMoi != null)
            {
                await _xeService.CreateAsync(xeMoi);
                TempData["Success"] = $"Đã thêm {xeMoi.TenXe} thành công!";
            }
            else
            {
                TempData["Error"] = "Loại xe không hợp lệ!";
            }
            return RedirectToAction("QuanLyXe");
        }

        // API: Lấy dữ liệu doanh thu theo tháng cho chart
        [HttpGet]
        public async Task<IActionResult> GetDoanhThuChartData()
        {
            var currentYear = DateTime.UtcNow.Year;
            var doanhThu = await _context.DonDatXes
                .Where(d => d.TrangThai == TrangThaiDon.DaTra && d.NgayDat.Year == currentYear)
                .GroupBy(d => d.NgayDat.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    DoanhThu = g.Sum(d => d.TongTien)
                })
                .OrderBy(x => x.Thang)
                .ToListAsync();

            return Json(doanhThu);
        }
    }
}
