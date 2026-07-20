using StudySpace.Data;
using StudySpace.Models;
using StudySpace.Models.ViewModels;

namespace StudySpace.Services
{
    // Toàn bộ logic "tài nguyên dùng chung theo khung giờ" nằm ở đây.
    // Đây là phần thay thế hoàn toàn cho khái niệm "tồn kho sản phẩm"
    // của website thương mại điện tử: thay vì trừ số lượng hàng trong kho,
    // hệ thống phải kiểm tra chồng lấn thời gian giữa các lượt đặt.
    public class BookingAvailabilityService
    {
        private static readonly BookingStatus[] ActiveStatuses =
        {
            BookingStatus.Pending, BookingStatus.Approved, BookingStatus.CheckedIn
        };

        private readonly AppDbContext _db;

        public BookingAvailabilityService(AppDbContext db)
        {
            _db = db;
        }

        // Sinh lưới các khung giờ 60 phút trong ngày và đánh dấu khung nào còn trống
        public List<TimeSlotView> BuildDaySlots(Room room, DateOnly date, int slotMinutes = 60)
        {
            var slots = new List<TimeSlotView>();
            var bookedRanges = _db.Bookings
                .Where(b => b.RoomId == room.Id && b.Date == date && ActiveStatuses.Contains(b.Status))
                .Select(b => new { b.StartTime, b.EndTime })
                .ToList();

            var cursor = room.OpenTime;
            while (cursor.Add(TimeSpan.FromMinutes(slotMinutes)) <= room.CloseTime)
            {
                var slotStart = cursor;
                var slotEnd = cursor.Add(TimeSpan.FromMinutes(slotMinutes));

                bool overlaps = bookedRanges.Any(r => slotStart < r.EndTime && slotEnd > r.StartTime);

                // Nếu ngày là hôm nay thì các khung giờ đã qua cũng coi là không khả dụng
                bool isPast = date == DateOnly.FromDateTime(DateTime.Now) &&
                               slotStart < DateTime.Now.TimeOfDay;

                slots.Add(new TimeSlotView
                {
                    Start = slotStart,
                    End = slotEnd,
                    IsAvailable = !overlaps && !isPast
                });

                cursor = slotEnd;
            }

            return slots;
        }

        // Kiểm tra một khoảng [start, end) có bị trùng với lượt đặt nào khác của cùng phòng không
        public bool HasConflict(int roomId, DateOnly date, TimeSpan start, TimeSpan end, int? excludeBookingId = null)
        {
            return _db.Bookings.Any(b =>
                b.RoomId == roomId &&
                b.Date == date &&
                ActiveStatuses.Contains(b.Status) &&
                (excludeBookingId == null || b.Id != excludeBookingId) &&
                start < b.EndTime && end > b.StartTime);
        }
    }
}
