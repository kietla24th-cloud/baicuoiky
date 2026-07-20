namespace StudySpace.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty; // Mã đặt phòng, ví dụ BK-20260718-001

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public DateOnly Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public string Purpose { get; set; } = string.Empty;      // Mục đích: học nhóm, thuyết trình...
        public int ParticipantsCount { get; set; } = 1;

        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public string AdminNote { get; set; } = string.Empty;    // Lý do từ chối / ghi chú của admin

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<BookingEquipment> Equipments { get; set; } = new();
        public Review? Review { get; set; }

        public int DurationMinutes => (int)(EndTime - StartTime).TotalMinutes;
    }
}
