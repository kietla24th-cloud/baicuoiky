using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;
using StudySpace.Models.ViewModels;
using StudySpace.Services;

namespace StudySpace.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly QuotaService _quota;

        public AccountController(AppDbContext db, QuotaService quota)
        {
            _db = db;
            _quota = quota;
        }

        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _db.Users.FirstOrDefault(u => u.Email == model.Email);
            if (user == null || !PasswordHelper.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            if (user.IsLocked)
            {
                ModelState.AddModelError("", "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            if (user.Role == UserRole.Admin) return RedirectToAction("Index", "Admin");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_db.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email này đã được đăng ký.");
                return View(model);
            }

            if (_db.Users.Any(u => u.StudentCode == model.StudentCode))
            {
                ModelState.AddModelError("StudentCode", "Mã số sinh viên này đã tồn tại trong hệ thống.");
                return View(model);
            }

            var user = new AppUser
            {
                Email = model.Email,
                PasswordHash = PasswordHelper.Hash(model.Password),
                FullName = model.FullName,
                StudentCode = model.StudentCode,
                Phone = model.Phone,
                Faculty = model.Faculty,
                Role = UserRole.Student,
                WeeklyQuotaMinutes = 240
            };
            _db.Users.Add(user);
            _db.SaveChanges();

            TempData["Success"] = "Đăng ký thành công! Hãy đăng nhập để bắt đầu đặt phòng.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public IActionResult Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = _db.Users.First(u => u.Id == userId);
            ViewBag.RemainingQuota = _quota.GetRemainingMinutes(user);
            ViewBag.TotalBookings = _db.Bookings.Count(b => b.AppUserId == userId);
            return View(user);
        }
    }
}
