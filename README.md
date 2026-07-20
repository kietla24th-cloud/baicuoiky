# StudySpace — Hệ thống đặt phòng học nhóm & mượn thiết bị

Dự án ASP.NET Core MVC + Entity Framework Core được thiết kế **hoàn toàn mới**, không dựa trên
mã nguồn của ScholarlyShop/ConTrungKyThu (2 project đó thực chất là cùng một source code, chỉ
khác seed data sản phẩm).

## Vì sao khác biệt thật sự?

| | ScholarlyShop / ConTrungKyThu | StudySpace |
|---|---|---|
| Miền nghiệp vụ | Thương mại điện tử (bán sản phẩm) | Đặt lịch tài nguyên dùng chung (phòng học) |
| Thực thể trung tâm | Product, Cart, Order, Coupon | Room, Booking, TimeSlot, Quota |
| Logic cốt lõi | Giỏ hàng → Thanh toán → Đơn hàng | Kiểm tra trùng lịch theo khung giờ + hạn mức giờ/tuần |
| Luồng trạng thái | Pending → Paid → Shipped | Pending → Approved → CheckedIn → Completed / Rejected / NoShow / Cancelled |
| Ràng buộc đặc thù | Số lượng tồn kho | Không chồng lấn thời gian (time-overlap check) |
| Vai trò | Khách mua hàng / Admin bán hàng | Sinh viên đặt phòng / Admin duyệt lịch |

## Cấu trúc

```
StudySpace/
├── Controllers/        Home, Account, Rooms, Booking, Equipment, Announcements,
│                        Admin*, AdminRooms, AdminEquipment, AdminBookings, AdminUsers, AdminAnnouncements
├── Models/              AppUser, Room, Equipment, Booking, BookingEquipment, Review, Announcement, Enums
├── Models/ViewModels/   AuthViewModels, BookingViewModels
├── Services/            BookingAvailabilityService (chống trùng lịch), QuotaService (hạn mức giờ/tuần)
├── Data/                AppDbContext, SeedData, PasswordHelper
├── Views/               Tương ứng từng Controller, layout riêng cho khu vực Admin
└── wwwroot/css/site.css Bảng màu navy-teal, không dùng theme mặc định của Bootstrap
```

## Nghiệp vụ chính

1. Sinh viên xem danh sách phòng, lọc theo tòa nhà / sức chứa / tiện ích.
2. Vào trang chi tiết phòng, chọn ngày → hệ thống hiển thị lưới khung giờ 60 phút, khung nào đã
   có người đặt sẽ bị khoá (không dùng khái niệm "tồn kho" như shop).
3. Chọn khung giờ trống → điền mục đích sử dụng, số người, chọn thiết bị mượn kèm (tuỳ chọn).
4. Hệ thống kiểm tra: (a) trùng lịch, (b) đủ hạn mức giờ còn lại trong tuần, (c) không vượt sức
   chứa phòng — trước khi tạo lượt đặt ở trạng thái **Chờ duyệt**.
5. Admin duyệt/từ chối, check-in khi sinh viên tới nhận phòng, đánh dấu hoàn thành hoặc vắng mặt.
6. Sau khi hoàn thành, sinh viên có thể đánh giá phòng (rating + nhận xét).

## Chạy dự án

1. Cài .NET 8 SDK và SQL Server (hoặc LocalDB đi kèm Visual Studio).
2. Mở thư mục `StudySpace` bằng Visual Studio 2022 hoặc chạy:
   ```bash
   cd StudySpace
   dotnet restore
   dotnet run
   ```
3. Ứng dụng tự động tạo database (`EnsureCreated`) và seed dữ liệu mẫu khi khởi động lần đầu —
   không cần chạy migration thủ công.
4. Tài khoản demo:
   - Sinh viên: `sv001@studyspace.edu.vn` / `123456`
   - Quản trị viên: `admin@studyspace.edu.vn` / `admin123`

## Có thể mở rộng thêm (gợi ý cho báo cáo đồ án)

- Gửi email/SMS nhắc lịch trước giờ đặt.
- Cho phép sinh viên đặt phòng định kỳ (lặp lại hàng tuần).
- Thống kê tỉ lệ sử dụng phòng theo khung giờ để tối ưu bố trí phòng học.
