using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;

namespace StudySpace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            ViewBag.TotalRooms = _db.Rooms.Count();
            ViewBag.TotalUsers = _db.Users.Count(u => u.Role == UserRole.Student);
            ViewBag.PendingBookings = _db.Bookings.Count(b => b.Status == BookingStatus.Pending);
            ViewBag.TodayBookings = _db.Bookings.Count(b => b.Date == today);

            ViewBag.RecentBookings = _db.Bookings
                .OrderByDescending(b => b.CreatedAt)
                .Take(8)
                .ToList();

            foreach (var b in (List<Booking>)ViewBag.RecentBookings)
            {
                b.Room = _db.Rooms.First(r => r.Id == b.RoomId);
                b.AppUser = _db.Users.First(u => u.Id == b.AppUserId);
            }

            // Top phòng được đặt nhiều nhất - thống kê đặc thù cho hệ thống đặt lịch
            ViewBag.TopRooms = _db.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Rejected)
                .GroupBy(b => b.RoomId)
                .Select(g => new { RoomId = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToList()
                .Select(g => new { Room = _db.Rooms.First(r => r.Id == g.RoomId), g.Count })
                .ToList();

            return View();
        }
    }
}
