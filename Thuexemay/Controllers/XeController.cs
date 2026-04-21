using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Thuexemay.Data;
using Thuexemay.Models;
using Thuexemay.Models.ViewModels;
using Thuexemay.Services;
using Thuexemay.DesignPatterns;

namespace Thuexemay.Controllers
{
    public class XeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IXeService _xeService;
        private readonly IDonDatXeService _donDatXeService;

        public XeController(AppDbContext context, IXeService xeService, IDonDatXeService donDatXeService)
        {
            _context = context;
            _xeService = xeService;
            _donDatXeService = donDatXeService;
        }

        // ==================== PUBLIC VIEWS ====================

        // Trang chủ - hiển thị xe với filter
        [AllowAnonymous]
        public async Task<IActionResult> TrangChu(string? search, int? danhMucId, decimal? giaTu, decimal? giaDen, int page = 1)
        {
            var pageSize = 12;

            var xeList = await _xeService.GetAllAsync(search, danhMucId, giaTu, giaDen);
            var danhMucs = await _context.DanhMucXes.Where(d => d.IsActive).ToListAsync();

            var totalCount = xeList.Count;
            var pagedXe = xeList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var viewModel = new TrangChuViewModel
            {
                DanhSachXe = pagedXe,
                DanhMucXes = danhMucs,
                SearchTerm = search,
                DanhMucId = danhMucId,
                GiaTu = giaTu,
                GiaDen = giaDen,
                TotalCount = totalCount,
                CurrentPage = page,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        // Danh sách xe đơn giản
        [AllowAnonymous]
        public async Task<IActionResult> DanhSach()
        {
            var xeMays = await _xeService.GetAllAsync();
            return View(xeMays);
        }

        // Bảng giá
        [AllowAnonymous]
        public async Task<IActionResult> BangGia()
        {
            var xeMays = await _xeService.GetAllAsync();
            return View(xeMays);
        }

        // Chi tiết xe
        [AllowAnonymous]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var xe = await _xeService.GetByIdAsync(id);
            if (xe == null) return NotFound();
            return View(xe);
        }

        // Form đặt xe
        [AllowAnonymous]
        public async Task<IActionResult> DatXe(int id)
        {
            var xe = await _xeService.GetByIdAsync(id);
            if (xe == null) return NotFound();

            var viewModel = new DatXeViewModel
            {
                XeMayId = xe.Id,
                TenXe = xe.TenXe,
                GiaTheoNgay = xe.GiaTheoNgay,
                HinhAnh = xe.HinhAnh,
                NgayThue = DateOnly.FromDateTime(DateTime.Today),
                NgayTra = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
            };

            ViewBag.Xe = xe;
            return View(viewModel);
        }

        // Xử lý đặt xe
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatXe(DatXeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Xe = await _xeService.GetByIdAsync(model.XeMayId);
                return View(model);
            }

            // Validate ngày
            if (model.NgayTra < model.NgayThue)
            {
                ModelState.AddModelError("", "Ngày trả phải sau hoặc bằng ngày thuê");
                ViewBag.Xe = await _xeService.GetByIdAsync(model.XeMayId);
                return View(model);
            }

            // Kiểm tra xe có sẵn
            var isAvailable = await _xeService.IsAvailableAsync(model.XeMayId, model.NgayThue, model.NgayTra);
            
            if (!isAvailable)
            {
                // Nếu xe khách chọn đã bận, hãy tìm một chiếc xe KHÁC cùng loại (cùng tên xe hoặc cùng danh mục)
                var currentXe = await _xeService.GetByIdAsync(model.XeMayId);
                if (currentXe != null)
                {
                    // Tìm các xe cùng tên (model) mà đang rảnh trong lịch đó
                    var allXeMays = await _context.XeMays
                        .Where(x => x.TenXe == currentXe.TenXe && x.Id != currentXe.Id)
                        .ToListAsync();

                    foreach (var altXe in allXeMays)
                    {
                        if (await _xeService.IsAvailableAsync(altXe.Id, model.NgayThue, model.NgayTra))
                        {
                            model.XeMayId = altXe.Id; // Đã tìm thấy xe thay thế!
                            isAvailable = true;
                            break;
                        }
                    }
                }
            }

            if (!isAvailable)
            {
                ModelState.AddModelError("", "Rất tiếc, tất cả xe loại này đã được đặt trong khoảng thời gian bạn chọn. Vui lòng chọn loại xe khác.");
                ViewBag.Xe = await _xeService.GetByIdAsync(model.XeMayId);
                return View(model);
            }

            // Lấy user ID nếu đã đăng nhập và tồn tại trong DB
            int? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var idStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(idStr, out int id))
                {
                    // Kiểm tra thực tế trong DB
                    if (await _context.Users.AnyAsync(u => u.Id == id))
                    {
                        userId = id;
                    }
                }
            }

            var donDatXe = new DonDatXe
            {
                XeMayId = model.XeMayId,
                UserId = userId,
                TenKhach = model.TenKhach,
                SDT = model.SDT,
                Email = model.Email,
                NgayThue = model.NgayThue,
                NgayTra = model.NgayTra,
                DiaChiNhan = model.DiaChiNhan,
                DiaChiTra = model.DiaChiTra,
                TrangThai = TrangThaiDon.ChoDuyet,
                GhiChu = model.GhiChu,
                NgayDat = DateTime.UtcNow
            };

            try
            {
                // Gọi service lưu đơn và tạo thanh toán
                await _donDatXeService.CreateAsync(donDatXe, model.PhuongThucThanhToan);
                
                ViewBag.Result = "Success";
                ViewBag.OrderId = donDatXe.Id;
                ViewBag.TotalAmount = donDatXe.TongTien; // Pass total amount for QR code
                ViewBag.PaymentMethod = model.PhuongThucThanhToan;
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // ==================== ADMIN VIEWS ====================

        // Admin Dashboard
        [Authorize(Roles = "Admin")]
        // Tra cứu đơn bằng SDT
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> TraCuuDon(string? sdt)
        {
            if (string.IsNullOrEmpty(sdt))
            {
                return View(new TraCuuDonViewModel());
            }

            var cleanQuery = sdt.Trim();
            var donList = await _donDatXeService.GetBySearchAsync(cleanQuery);
            var viewModel = new TraCuuDonViewModel
            {
                SDT = sdt,
                DanhSachDon = donList
            };

            return View(viewModel);
        }
        // Thông tin cá nhân
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ThongTinCaNhan()
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Auth");

            var userId = int.Parse(userIdStr);
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null) return NotFound();

            return View(user);
        }
    }
}
