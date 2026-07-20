namespace StudySpace.Models
{
    public enum UserRole
    {
        Student,
        Staff,
        Admin
    }

    // Vòng đời của một lượt đặt phòng - đây là điểm khác biệt cốt lõi
    // so với luồng "giỏ hàng -> thanh toán" của website bán hàng.
    public enum BookingStatus
    {
        Pending,     // Chờ duyệt
        Approved,    // Đã duyệt, chờ tới giờ
        Rejected,    // Bị từ chối
        CheckedIn,   // Sinh viên đã check-in, đang sử dụng phòng
        Completed,   // Đã hoàn thành
        Cancelled,   // Người đặt tự huỷ
        NoShow       // Không tới nhận phòng đúng giờ
    }

    public enum RoomStatus
    {
        Active,
        Maintenance,
        Disabled
    }
}
