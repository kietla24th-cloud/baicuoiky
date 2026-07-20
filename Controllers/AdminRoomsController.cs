using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;

namespace StudySpace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminRoomsController : Controller
    {
        private readonly AppDbContext _db;

        public AdminRoomsController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Rooms.OrderBy(r => r.Building).ThenBy(r => r.Code).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string code, string name, string building, int floor, int capacity,
            string description, string imagesRaw, string amenitiesRaw, string openTime, string closeTime)
        {
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vui lòng nhập đủ mã phòng và tên phòng.";
                return RedirectToAction("Index");
            }

            var room = new Room
            {
                Code = code.Trim(),
                Name = name.Trim(),
                Building = building?.Trim() ?? "",
                Floor = floor,
                Capacity = capacity,
                Description = description ?? "",
                Images = SplitLines(imagesRaw),
                Amenities = SplitLines(amenitiesRaw),
                Status = RoomStatus.Active,
                OpenTime = TimeSpan.TryParse(openTime, out var ot) ? ot : new TimeSpan(7, 0, 0),
                CloseTime = TimeSpan.TryParse(closeTime, out var ct) ? ct : new TimeSpan(21, 0, 0)
            };
            _db.Rooms.Add(room);
            _db.SaveChanges();

            TempData["Success"] = "Đã thêm phòng mới.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string code, string name, string building, int floor, int capacity,
            string description, string imagesRaw, string amenitiesRaw, string openTime, string closeTime, RoomStatus status)
        {
            var room = _db.Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null) return NotFound();

            room.Code = code.Trim();
            room.Name = name.Trim();
            room.Building = building?.Trim() ?? "";
            room.Floor = floor;
            room.Capacity = capacity;
            room.Description = description ?? "";
            room.Images = SplitLines(imagesRaw);
            room.Amenities = SplitLines(amenitiesRaw);
            room.Status = status;
            room.OpenTime = TimeSpan.TryParse(openTime, out var ot) ? ot : room.OpenTime;
            room.CloseTime = TimeSpan.TryParse(closeTime, out var ct) ? ct : room.CloseTime;

            _db.SaveChanges();
            TempData["Success"] = "Đã cập nhật thông tin phòng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var room = _db.Rooms.FirstOrDefault(r => r.Id == id);
            if (room != null)
            {
                bool hasBookings = _db.Bookings.Any(b => b.RoomId == id);
                if (hasBookings)
                {
                    room.Status = RoomStatus.Disabled;
                    TempData["Success"] = "Phòng đã có lịch sử đặt nên chỉ được vô hiệu hóa, không thể xóa hẳn.";
                }
                else
                {
                    _db.Rooms.Remove(room);
                    TempData["Success"] = "Đã xóa phòng.";
                }
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        private static List<string> SplitLines(string raw) =>
            (raw ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}
