using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models.ViewModels;

namespace StudySpace.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            ViewBag.FeaturedRooms = _db.Rooms
                .Where(r => r.Status == Models.RoomStatus.Active)
                .OrderByDescending(r => r.RatingAvg)
                .Take(3)
                .ToList();

            ViewBag.PinnedAnnouncements = _db.Announcements
                .OrderByDescending(a => a.IsPinned)
                .ThenByDescending(a => a.PublishedAt)
                .Take(3)
                .ToList();

            ViewBag.TotalRooms = _db.Rooms.Count(r => r.Status == Models.RoomStatus.Active);
            ViewBag.TotalBookingsToday = _db.Bookings.Count(b => b.Date == DateOnly.FromDateTime(DateTime.Now));

            return View();
        }

        public IActionResult Error() => View();
    }
}
