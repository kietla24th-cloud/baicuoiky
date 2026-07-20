using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;

namespace StudySpace.Controllers
{
    public class AnnouncementsController : Controller
    {
        private readonly AppDbContext _db;

        public AnnouncementsController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var list = _db.Announcements
                .OrderByDescending(a => a.IsPinned)
                .ThenByDescending(a => a.PublishedAt)
                .ToList();
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var item = _db.Announcements.FirstOrDefault(a => a.Id == id);
            if (item == null) return NotFound();

            ViewBag.Others = _db.Announcements
                .Where(a => a.Id != id)
                .OrderByDescending(a => a.PublishedAt)
                .Take(3)
                .ToList();

            return View(item);
        }
    }
}
