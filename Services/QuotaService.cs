using StudySpace.Data;
using StudySpace.Models;

namespace StudySpace.Services
{
    // Thay thế cho "điểm tích lũy / giỏ hàng": mỗi sinh viên có một hạn mức
    // số phút được đặt phòng trong tuần hiện tại (từ Thứ 2 đến Chủ nhật),
    // nhằm đảm bảo công bằng tài nguyên giữa các sinh viên.
    public class QuotaService
    {
        private static readonly BookingStatus[] CountedStatuses =
        {
            BookingStatus.Pending, BookingStatus.Approved, BookingStatus.CheckedIn, BookingStatus.Completed
        };

        private readonly AppDbContext _db;

        public QuotaService(AppDbContext db)
        {
            _db = db;
        }

        public (DateOnly weekStart, DateOnly weekEnd) GetCurrentWeekRange()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            int diff = ((int)today.DayOfWeek + 6) % 7; // Thứ 2 = 0
            var weekStart = today.AddDays(-diff);
            var weekEnd = weekStart.AddDays(6);
            return (weekStart, weekEnd);
        }

        public int GetUsedMinutesThisWeek(int appUserId)
        {
            var (weekStart, weekEnd) = GetCurrentWeekRange();
            return _db.Bookings
                .Where(b => b.AppUserId == appUserId &&
                            b.Date >= weekStart && b.Date <= weekEnd &&
                            CountedStatuses.Contains(b.Status))
                .ToList()
                .Sum(b => b.DurationMinutes);
        }

        public int GetRemainingMinutes(AppUser user)
        {
            var used = GetUsedMinutesThisWeek(user.Id);
            return Math.Max(0, user.WeeklyQuotaMinutes - used);
        }
    }
}
