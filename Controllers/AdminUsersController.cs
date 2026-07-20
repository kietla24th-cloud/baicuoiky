using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Services;

namespace StudySpace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        private readonly AppDbContext _db;
        private readonly QuotaService _quota;

        public AdminUsersController(AppDbContext db, QuotaService quota)
        {
            _db = db;
            _quota = quota;
        }

        public IActionResult Index()
        {
            var users = _db.Users.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToList();
            ViewBag.UsedMinutes = users.ToDictionary(u => u.Id, u => _quota.GetUsedMinutesThisWeek(u.Id));
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleLock(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.IsLocked = !user.IsLocked;
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuota(int id, int weeklyQuotaMinutes)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.WeeklyQuotaMinutes = Math.Max(0, weeklyQuotaMinutes);
                _db.SaveChanges();
                TempData["Success"] = "Đã cập nhật hạn mức giờ đặt phòng.";
            }
            return RedirectToAction("Index");
        }
    }
}
