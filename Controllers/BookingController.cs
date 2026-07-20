using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;
using StudySpace.Models.ViewModels;
using StudySpace.Services;

namespace StudySpace.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly AppDbContext _db;
        private readonly BookingAvailabilityService _availability;
        private readonly QuotaService _quota;

        public BookingController(AppDbContext db, BookingAvailabilityService availability, QuotaService quota)
        {
            _db = db;
            _availability = availability;
            _quota = quota;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Create(int roomId, DateOnly date, string start, string end)
        {
            var room = _db.Rooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null) return NotFound();

            var user = _db.Users.First(u => u.Id == CurrentUserId);

            var vm = new CreateBookingViewModel
            {
                RoomId = roomId,
                Room = room,
                Date = date,
                StartTime = start,
                EndTime = end,
                ParticipantsCount = 1,
                AvailableEquipments = _db.Equipments.OrderBy(e => e.Category).ToList(),
                RemainingQuotaMinutes = _quota.GetRemainingMinutes(user)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateBookingViewModel model)
        {
            var room = _db.Rooms.FirstOrDefault(r => r.Id == model.RoomId);
            var user = _db.Users.First(u => u.Id == CurrentUserId);

            if (room == null || room.Status != RoomStatus.Active)
            {
                TempData["Error"] = "Phòng không khả dụng để đặt.";
                return RedirectToAction("Index", "Rooms");
            }

            if (!TimeSpan.TryParse(model.StartTime, out var start) || !TimeSpan.TryParse(model.EndTime, out var end) || end <= start)
            {
                TempData["Error"] = "Khung giờ không hợp lệ.";
                return RedirectToAction("Details", "Rooms", new { id = model.RoomId, date = model.Date });
            }

            if (model.Date < DateOnly.FromDateTime(DateTime.Now))
            {
                TempData["Error"] = "Không thể đặt phòng cho ngày trong quá khứ.";
                return RedirectToAction("Details", "Rooms", new { id = model.RoomId, date = model.Date });
            }

            // Kiểm tra trùng lịch - đây là ràng buộc nghiệp vụ cốt lõi của hệ thống đặt phòng
            if (_availability.HasConflict(model.RoomId, model.Date, start, end))
            {
                TempData["Error"] = "Khung giờ này vừa có người khác đặt trước. Vui lòng chọn khung giờ khác.";
                return RedirectToAction("Details", "Rooms", new { id = model.RoomId, date = model.Date });
            }

            // Kiểm tra hạn mức giờ còn lại trong tuần
            var durationMinutes = (int)(end - start).TotalMinutes;
            var remaining = _quota.GetRemainingMinutes(user);
            if (durationMinutes > remaining)
            {
                TempData["Error"] = $"Bạn chỉ còn {remaining} phút hạn mức trong tuần này, không đủ cho lượt đặt {durationMinutes} phút.";
                return RedirectToAction("Details", "Rooms", new { id = model.RoomId, date = model.Date });
            }

            if (model.ParticipantsCount > room.Capacity)
            {
                TempData["Error"] = $"Phòng chỉ chứa tối đa {room.Capacity} người.";
                return RedirectToAction("Details", "Rooms", new { id = model.RoomId, date = model.Date });
            }

            var booking = new Booking
            {
                Code = $"BK-{DateTime.Now:yyyyMMddHHmmss}",
                RoomId = model.RoomId,
                AppUserId = CurrentUserId,
                Date = model.Date,
                StartTime = start,
                EndTime = end,
                Purpose = model.Purpose ?? string.Empty,
                ParticipantsCount = model.ParticipantsCount,
                Status = BookingStatus.Pending
            };

            foreach (var eqId in model.SelectedEquipmentIds ?? new List<int>())
            {
                booking.Equipments.Add(new BookingEquipment { EquipmentId = eqId, Quantity = 1 });
            }

            _db.Bookings.Add(booking);
            _db.SaveChanges();

            return RedirectToAction("Success", new { id = booking.Id });
        }

        public IActionResult Success(int id)
        {
            var booking = _db.Bookings
                .Where(b => b.Id == id)
                .Select(b => b)
                .FirstOrDefault();
            if (booking == null) return NotFound();
            booking.Room = _db.Rooms.First(r => r.Id == booking.RoomId);
            return View(booking);
        }

        public IActionResult MyBookings()
        {
            var user = _db.Users.First(u => u.Id == CurrentUserId);
            var all = _db.Bookings
                .Where(b => b.AppUserId == CurrentUserId)
                .OrderByDescending(b => b.Date).ThenByDescending(b => b.StartTime)
                .ToList();

            foreach (var b in all) b.Room = _db.Rooms.First(r => r.Id == b.RoomId);

            var today = DateOnly.FromDateTime(DateTime.Now);
            var vm = new MyBookingsViewModel
            {
                Upcoming = all.Where(b => b.Date >= today &&
                    (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Approved || b.Status == BookingStatus.CheckedIn))
                    .OrderBy(b => b.Date).ThenBy(b => b.StartTime).ToList(),
                History = all.Where(b => b.Date < today ||
                    b.Status == BookingStatus.Completed || b.Status == BookingStatus.Cancelled || b.Status == BookingStatus.Rejected || b.Status == BookingStatus.NoShow)
                    .ToList(),
                RemainingQuotaMinutes = _quota.GetRemainingMinutes(user),
                WeeklyQuotaMinutes = user.WeeklyQuotaMinutes
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id && b.AppUserId == CurrentUserId);
            if (booking != null && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Approved))
            {
                booking.Status = BookingStatus.Cancelled;
                _db.SaveChanges();
                TempData["Success"] = "Đã huỷ lượt đặt phòng.";
            }
            return RedirectToAction("MyBookings");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitReview(int bookingId, int rating, string comment)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == bookingId && b.AppUserId == CurrentUserId);
            if (booking == null || booking.Status != BookingStatus.Completed)
            {
                TempData["Error"] = "Chỉ có thể đánh giá sau khi lượt đặt đã hoàn thành.";
                return RedirectToAction("MyBookings");
            }

            if (_db.Reviews.Any(r => r.BookingId == bookingId))
            {
                TempData["Error"] = "Bạn đã đánh giá lượt đặt này rồi.";
                return RedirectToAction("MyBookings");
            }

            rating = Math.Clamp(rating, 1, 5);
            var review = new Review
            {
                RoomId = booking.RoomId,
                AppUserId = CurrentUserId,
                BookingId = bookingId,
                Rating = rating,
                Comment = comment ?? string.Empty
            };
            _db.Reviews.Add(review);

            var room = _db.Rooms.First(r => r.Id == booking.RoomId);
            var allRatings = _db.Reviews.Where(r => r.RoomId == room.Id).Select(r => r.Rating).ToList();
            allRatings.Add(rating);
            room.RatingCount = allRatings.Count;
            room.RatingAvg = Math.Round(allRatings.Average(), 1);

            _db.SaveChanges();
            TempData["Success"] = "Cảm ơn bạn đã đánh giá!";
            return RedirectToAction("MyBookings");
        }
    }
}
