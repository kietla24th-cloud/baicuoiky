namespace StudySpace.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty; // Mã số sinh viên
        public string Phone { get; set; } = string.Empty;
        public string Faculty { get; set; } = string.Empty; // Khoa/Viện
        public UserRole Role { get; set; } = UserRole.Student;

        // Hạn mức giờ đặt phòng còn lại trong tuần hiện tại (phút).
        // Đây là cơ chế thay thế hoàn toàn cho "giỏ hàng / điểm tích lũy"
        // của mô hình thương mại điện tử - phản ánh đúng bản chất "tài nguyên
        // dùng chung có giới hạn" của phòng học.
        public int WeeklyQuotaMinutes { get; set; } = 240; // mặc định 4 giờ/tuần
        public bool IsLocked { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Booking> Bookings { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}
