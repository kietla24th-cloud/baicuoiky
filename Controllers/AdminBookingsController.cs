using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;

namespace StudySpace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminBookingsController : Controller
    {
        private readonly AppDbContext _db;

        public AdminBookingsController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(BookingStatus? status)
        {
            var query = _db.Bookings.AsQueryable();
            if (status.HasValue) query = query.Where(b => b.Status == status.Value);

            var list = query.OrderByDescending(b => b.Date).ThenByDescending(b => b.StartTime).ToList();
            foreach (var b in list)
            {
                b.Room = _db.Rooms.First(r => r.Id == b.RoomId);
                b.AppUser = _db.Users.First(u => u.Id == b.AppUserId);
            }

            ViewBag.SelectedStatus = status;
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return NotFound();

            booking.Room = _db.Rooms.First(r => r.Id == booking.RoomId);
            booking.AppUser = _db.Users.First(u => u.Id == booking.AppUserId);
            booking.Equipments = _db.BookingEquipments.Where(be => be.BookingId == id).ToList();
            foreach (var be in booking.Equipments)
                be.Equipment = _db.Equipments.First(e => e.Id == be.EquipmentId);

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            UpdateStatus(id, BookingStatus.Approved);
            TempData["Success"] = "Đã duyệt lượt đặt phòng.";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id, string reason)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking != null)
            {
                booking.Status = BookingStatus.Rejected;
                booking.AdminNote = reason ?? "";
                _db.SaveChanges();
            }
            TempData["Success"] = "Đã từ chối lượt đặt phòng.";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckIn(int id)
        {
            UpdateStatus(id, BookingStatus.CheckedIn);
            TempData["Success"] = "Đã check-in cho sinh viên.";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Complete(int id)
        {
            UpdateStatus(id, BookingStatus.Completed);
            TempData["Success"] = "Đã đánh dấu lượt đặt hoàn thành.";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkNoShow(int id)
        {
            UpdateStatus(id, BookingStatus.NoShow);
            TempData["Success"] = "Đã đánh dấu vắng mặt, phòng được mở lại cho lượt đặt khác.";
            return RedirectToAction("Details", new { id });
        }

        private void UpdateStatus(int id, BookingStatus status)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking != null)
            {
                booking.Status = status;
                _db.SaveChanges();
            }
        }
    }
}
