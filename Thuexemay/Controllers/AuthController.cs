using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Thuexemay.Data;
using Thuexemay.Models;
using Thuexemay.Services;

namespace Thuexemay.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("TrangChu", "Xe");
            }
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string Username, string Password, bool RememberMe = false)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }

            // Tìm user theo email và xác thực với BCrypt
            var user = _context.Users.FirstOrDefault(u => u.Email == Username);

            if (user != null && AuthService.VerifyPassword(Password, user.MatKhauHash))
            {
                if (!user.IsActive)
                {
                    ViewBag.Error = "Tài khoản đã bị khóa!";
                    return View();
                }

                // Tạo claims cho authentication
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Ten),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role ?? "User")
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Đăng nhập với cookie
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = RememberMe,
                        ExpiresUtc = RememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddHours(8)
                    });

                TempData["Success"] = "Đăng nhập thành công! Chào mừng " + user.Ten;

                // Chuyển hướng theo role
                if (user.Role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return RedirectToAction("TrangChu", "Xe");
                }
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        // GET: /Auth/Register
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User u, string ConfirmPassword)
        {
            if (u == null || string.IsNullOrEmpty(u.Email) || string.IsNullOrEmpty(u.MatKhauHash) || string.IsNullOrEmpty(u.Ten))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }

            // Kiểm tra confirm password
            if (u.MatKhauHash != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            // Kiểm tra độ dài mật khẩu
            if (u.MatKhauHash.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự!";
                return View();
            }

            // Kiểm tra email trùng
            if (_context.Users.Any(x => x.Email == u.Email))
            {
                ViewBag.Error = "Email đã tồn tại!";
                return View();
            }

            // Tạo user mới với password hash
            var newUser = new User
            {
                Ten = u.Ten,
                Email = u.Email,
                MatKhauHash = AuthService.HashPassword(u.MatKhauHash),
                SDT = u.SDT,
                Role = "User",
                IsActive = true,
                NgayTao = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // GET: /Auth/Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Đã đăng xuất thành công. Hẹn gặp lại bạn!";
            return RedirectToAction("Login");
        }

        // GET: /Auth/AccessDenied
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
