using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Thuexemay.Models;
using Thuexemay.Data;
using Thuexemay.Services;
using Microsoft.EntityFrameworkCore;

namespace Thuexemay.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /User
        public async Task<IActionResult> Index()
        {
            var listUser = await _context.Users
                .OrderByDescending(u => u.NgayTao)
                .ToListAsync();
            return View(listUser);
        }

        // GET: /User/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User u, string password)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra email trùng
                if (_context.Users.Any(x => x.Email == u.Email))
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại!");
                    return View(u);
                }

                // Hash mật khẩu
                u.MatKhauHash = AuthService.HashPassword(password ?? "User@123");
                u.Role = string.IsNullOrEmpty(u.Role) ? "User" : u.Role;
                u.NgayTao = DateTime.UtcNow;

                _context.Users.Add(u);
                _context.SaveChanges();
                TempData["Success"] = "Thêm người dùng thành công!";
                return RedirectToAction("Index");
            }

            return View(u);
        }

        // GET: /User/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: /User/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User u, string? newPassword)
        {
            if (id != u.Id) return BadRequest();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            // Kiểm tra email trùng (loại trừ user hiện tại)
            if (_context.Users.Any(x => x.Email == u.Email && x.Id != id))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại!");
                return View(u);
            }

            // Cập nhật thông tin
            user.Ten = u.Ten;
            user.Email = u.Email;
            user.SDT = u.SDT;
            user.Role = u.Role;
            user.IsActive = u.IsActive;
            user.NgayCapNhat = DateTime.UtcNow;

            // Cập nhật mật khẩu nếu có
            if (!string.IsNullOrEmpty(newPassword))
            {
                user.MatKhauHash = AuthService.HashPassword(newPassword);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật người dùng thành công!";
            return RedirectToAction("Index");
        }

        // POST: /User/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                // Không cho xóa chính mình
                var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (user.Id == currentUserId)
                {
                    TempData["Error"] = "Không thể xóa tài khoản đang đăng nhập!";
                    return RedirectToAction("Index");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa người dùng thành công!";
            }
            return RedirectToAction("Index");
        }
    }
}
