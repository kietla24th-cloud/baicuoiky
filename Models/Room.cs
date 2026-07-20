namespace StudySpace.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;   // Ví dụ: A2.03
        public string Name { get; set; } = string.Empty;   // Ví dụ: Phòng thảo luận nhóm 3
        public string Building { get; set; } = string.Empty;
        public int Floor { get; set; }
        public int Capacity { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new();
        public List<string> Amenities { get; set; } = new(); // Máy chiếu, bảng trắng, Wifi...
        public RoomStatus Status { get; set; } = RoomStatus.Active;

        // Khung giờ mở cửa trong ngày, dùng để sinh lưới slot khả dụng
        public TimeSpan OpenTime { get; set; } = new TimeSpan(7, 0, 0);
        public TimeSpan CloseTime { get; set; } = new TimeSpan(21, 0, 0);

        public double RatingAvg { get; set; } = 0;
        public int RatingCount { get; set; } = 0;

        public List<Booking> Bookings { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}
