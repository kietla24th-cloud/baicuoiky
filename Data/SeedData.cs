using StudySpace.Models;

namespace StudySpace.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            db.Database.EnsureCreated();

            if (!db.Rooms.Any())
            {
                var rooms = new List<Room>
                {
                    new Room {
                        Code = "A2.03", Name = "Phòng thảo luận nhóm A2.03", Building = "Tòa A2", Floor = 2,
                        Capacity = 6,
                        Description = "Phòng nhỏ ấm cúng dành cho nhóm 4-6 người, phù hợp thảo luận bài tập hoặc học nhóm chuyên đề.",
                        Images = new() {
                            "https://images.unsplash.com/photo-1497366216548-37526070297c?w=700&auto=format&fit=crop",
                            "https://images.unsplash.com/photo-1568992687947-868a62a9f521?w=700&auto=format&fit=crop"
                        },
                        Amenities = new() { "Bảng trắng", "Wifi tốc độ cao", "Ổ cắm điện đủ chỗ" },
                        Status = RoomStatus.Active,
                        OpenTime = new TimeSpan(7,0,0), CloseTime = new TimeSpan(21,0,0),
                        RatingAvg = 4.6, RatingCount = 12
                    },
                    new Room {
                        Code = "A2.05", Name = "Phòng thảo luận nhóm A2.05", Building = "Tòa A2", Floor = 2,
                        Capacity = 8,
                        Description = "Không gian rộng rãi hơn, có màn hình trình chiếu, thích hợp cho nhóm chuẩn bị thuyết trình.",
                        Images = new() {
                            "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=700&auto=format&fit=crop",
                            "https://images.unsplash.com/photo-1517502884422-41eaead166d4?w=700&auto=format&fit=crop"
                        },
                        Amenities = new() { "Màn hình trình chiếu", "Bảng trắng", "Wifi tốc độ cao" },
                        Status = RoomStatus.Active,
                        OpenTime = new TimeSpan(7,0,0), CloseTime = new TimeSpan(21,0,0),
                        RatingAvg = 4.8, RatingCount = 20
                    },
                    new Room {
                        Code = "B1.10", Name = "Phòng seminar B1.10", Building = "Tòa B1", Floor = 1,
                        Capacity = 15,
                        Description = "Phòng lớn dùng cho seminar, bảo vệ đồ án nhóm hoặc buổi sinh hoạt câu lạc bộ học thuật.",
                        Images = new() {
                            "https://images.unsplash.com/photo-1560439514-4e9645039924?w=700&auto=format&fit=crop",
                            "https://images.unsplash.com/photo-1497366811353-6870744d04b2?w=700&auto=format&fit=crop"
                        },
                        Amenities = new() { "Máy chiếu", "Âm thanh", "Điều hòa" },
                        Status = RoomStatus.Active,
                        OpenTime = new TimeSpan(8,0,0), CloseTime = new TimeSpan(20,0,0),
                        RatingAvg = 4.5, RatingCount = 9
                    },
                    new Room {
                        Code = "C3.01", Name = "Phòng yên tĩnh C3.01", Building = "Tòa C3", Floor = 3,
                        Capacity = 4,
                        Description = "Phòng cách âm nhỏ, phù hợp luyện phỏng vấn, ghi âm thuyết trình hoặc học một mình cần tập trung cao.",
                        Images = new() {
                            "https://images.unsplash.com/photo-1521737711867-e3b97375f902?w=700&auto=format&fit=crop"
                        },
                        Amenities = new() { "Cách âm", "Đèn bàn", "Wifi tốc độ cao" },
                        Status = RoomStatus.Maintenance,
                        OpenTime = new TimeSpan(7,0,0), CloseTime = new TimeSpan(21,0,0),
                        RatingAvg = 4.3, RatingCount = 5
                    }
                };
                db.Rooms.AddRange(rooms);
                db.SaveChanges();
            }

            if (!db.Equipments.Any())
            {
                db.Equipments.AddRange(new List<Equipment>
                {
                    new Equipment { Name = "Máy chiếu di động", Category = "Trình chiếu", TotalQuantity = 5,
                        Description = "Máy chiếu mini kết nối HDMI/không dây, phù hợp phòng nhỏ.",
                        Image = "https://images.unsplash.com/photo-1517430816045-df4b7de11d1d?w=500&auto=format&fit=crop" },
                    new Equipment { Name = "Loa trợ giảng", Category = "Âm thanh", TotalQuantity = 8,
                        Description = "Loa mini kèm micro không dây, dùng cho thuyết trình nhóm.",
                        Image = "https://images.unsplash.com/photo-1558537348-c0f8e733989d?w=500&auto=format&fit=crop" },
                    new Equipment { Name = "Bảng flipchart di động", Category = "Văn phòng", TotalQuantity = 6,
                        Description = "Bảng giấy lật kèm bút dạ, tiện di chuyển giữa các phòng.",
                        Image = "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=500&auto=format&fit=crop" },
                    new Equipment { Name = "Bộ cáp kết nối HDMI/VGA", Category = "Trình chiếu", TotalQuantity = 10,
                        Description = "Bộ chuyển đổi cáp dùng cho laptop kết nối màn hình phòng.",
                        Image = "https://images.unsplash.com/photo-1585298723682-7115561c51b7?w=500&auto=format&fit=crop" }
                });
                db.SaveChanges();
            }

            if (!db.Announcements.Any())
            {
                db.Announcements.AddRange(new List<Announcement>
                {
                    new Announcement {
                        Title = "Mở đăng ký đặt phòng học nhóm học kỳ mới",
                        Summary = "Hệ thống StudySpace chính thức mở đặt phòng cho học kỳ mới, mỗi sinh viên có hạn mức 4 giờ/tuần.",
                        Content = "Từ tuần này, sinh viên có thể đặt phòng học nhóm trực tuyến qua hệ thống StudySpace. Mỗi tài khoản được cấp hạn mức 4 giờ mỗi tuần, tính theo khung Thứ 2 đến Chủ nhật. Vui lòng check-in đúng giờ để tránh bị huỷ lượt đặt.",
                        Image = "https://images.unsplash.com/photo-1523240795612-9a054b0db644?w=800&auto=format&fit=crop",
                        IsPinned = true, PublishedAt = DateTime.Now.AddDays(-2)
                    },
                    new Announcement {
                        Title = "Bảo trì phòng C3.01",
                        Summary = "Phòng yên tĩnh C3.01 tạm ngừng nhận đặt do bảo trì hệ thống cách âm.",
                        Content = "Phòng C3.01 sẽ tạm ngừng phục vụ từ nay đến khi có thông báo mới để khắc phục sự cố cách âm. Các lượt đặt đã xác nhận trước đó sẽ được bộ phận quản lý liên hệ sắp xếp lại phòng thay thế.",
                        Image = "https://images.unsplash.com/photo-1503387762-592deb58ef4e?w=800&auto=format&fit=crop",
                        IsPinned = false, PublishedAt = DateTime.Now.AddDays(-5)
                    },
                    new Announcement {
                        Title = "Quy định check-in và huỷ lượt đặt",
                        Summary = "Sinh viên cần check-in trong vòng 15 phút đầu giờ, nếu không lượt đặt sẽ tự động chuyển trạng thái vắng mặt.",
                        Content = "Để đảm bảo công bằng tài nguyên phòng học cho tất cả sinh viên, kể từ học kỳ này, mọi lượt đặt phòng cần được check-in tại quầy lễ tân hoặc qua hệ thống trong vòng 15 phút kể từ giờ bắt đầu. Quá thời hạn trên, lượt đặt sẽ được đánh dấu vắng mặt và phòng được mở lại cho người khác.",
                        Image = "https://images.unsplash.com/photo-1519389950473-47ba0277781c?w=800&auto=format&fit=crop",
                        IsPinned = false, PublishedAt = DateTime.Now.AddDays(-10)
                    }
                });
                db.SaveChanges();
            }

            if (!db.Users.Any())
            {
                db.Users.AddRange(new List<AppUser>
                {
                    new AppUser {
                        Email = "admin@studyspace.edu.vn", PasswordHash = PasswordHelper.Hash("admin123"),
                        FullName = "Quản trị viên", StudentCode = "ADMIN001", Phone = "0900000000",
                        Faculty = "Phòng Quản trị Cơ sở vật chất", Role = UserRole.Admin,
                        WeeklyQuotaMinutes = 0
                    },
                    new AppUser {
                        Email = "sv001@studyspace.edu.vn", PasswordHash = PasswordHelper.Hash("123456"),
                        FullName = "Nguyễn Văn An", StudentCode = "SV2023001", Phone = "0912345678",
                        Faculty = "Công nghệ thông tin", Role = UserRole.Student,
                        WeeklyQuotaMinutes = 240
                    },
                    new AppUser {
                        Email = "sv002@studyspace.edu.vn", PasswordHash = PasswordHelper.Hash("123456"),
                        FullName = "Trần Thị Bình", StudentCode = "SV2023002", Phone = "0987654321",
                        Faculty = "Kinh tế", Role = UserRole.Student,
                        WeeklyQuotaMinutes = 240
                    }
                });
                db.SaveChanges();
            }
        }
    }
}
