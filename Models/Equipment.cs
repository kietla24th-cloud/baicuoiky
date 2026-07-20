namespace StudySpace.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;      // Ví dụ: Máy chiếu di động
        public string Category { get; set; } = string.Empty;  // Trình chiếu, Âm thanh, Văn phòng...
        public string Description { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }

        public List<BookingEquipment> BookingEquipments { get; set; } = new();
    }

    // Bảng trung gian: mỗi lượt đặt phòng có thể mượn kèm nhiều thiết bị với số lượng khác nhau
    public class BookingEquipment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        public int EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
