using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;

namespace StudySpace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminAnnouncementsController : Controller
    {
        private readonly AppDbContext _db;

        public AdminAnnouncementsController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Announcements.OrderByDescending(a => a.PublishedAt).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string title, string summary, string content, string image, bool isPinned)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "Vui lòng nhập tiêu đề thông báo.";
                return RedirectToAction("Index");
            }

            _db.Announcements.Add(new Announcement
            {
                Title = title,
                Summary = summary ?? "",
                Content = content ?? "",
                Image = image ?? "",
                IsPinned = isPinned,
                PublishedAt = DateTime.Now
            });
            _db.SaveChanges();
            TempData["Success"] = "Đã đăng thông báo mới.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string title, string summary, string content, string image, bool isPinned)
        {
            var item = _db.Announcements.FirstOrDefault(a => a.Id == id);
            if (item == null) return NotFound();

            item.Title = title;
            item.Summary = summary ?? "";
            item.Content = content ?? "";
            item.Image = image ?? "";
            item.IsPinned = isPinned;
            _db.SaveChanges();

            TempData["Success"] = "Đã cập nhật thông báo.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var item = _db.Announcements.FirstOrDefault(a => a.Id == id);
            if (item != null)
            {
                _db.Announcements.Remove(item);
                _db.SaveChanges();
                TempData["Success"] = "Đã xóa thông báo.";
            }
            return RedirectToAction("Index");
        }
    }
}
