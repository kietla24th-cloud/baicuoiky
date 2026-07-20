namespace StudySpace.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public Room? Room { get; set; }
        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }

        public int Rating { get; set; } // 1-5
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
