namespace StudySpace.Models.ViewModels
{
    // Một ô giờ trên lưới lịch phòng: rảnh hay đã có người đặt
    public class TimeSlotView
    {
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public bool IsAvailable { get; set; }
        public string Label => $"{Start:hh\\:mm} - {End:hh\\:mm}";
    }

    public class RoomAvailabilityViewModel
    {
        public Room Room { get; set; } = new();
        public DateOnly Date { get; set; }
        public List<TimeSlotView> Slots { get; set; } = new();
        public List<Review> RecentReviews { get; set; } = new();
    }

    public class CreateBookingViewModel
    {
        public int RoomId { get; set; }
        public Room? Room { get; set; }
        public DateOnly Date { get; set; }
        public string StartTime { get; set; } = string.Empty; // "HH:mm" từ form
        public string EndTime { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public int ParticipantsCount { get; set; } = 1;
        public List<int> SelectedEquipmentIds { get; set; } = new();
        public List<Equipment> AvailableEquipments { get; set; } = new();
        public int RemainingQuotaMinutes { get; set; }
    }

    public class MyBookingsViewModel
    {
        public List<Booking> Upcoming { get; set; } = new();
        public List<Booking> History { get; set; } = new();
        public int RemainingQuotaMinutes { get; set; }
        public int WeeklyQuotaMinutes { get; set; }
    }
}
