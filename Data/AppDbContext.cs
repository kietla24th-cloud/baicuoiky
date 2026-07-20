using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using StudySpace.Models;

namespace StudySpace.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // So sánh nội dung List<string> thay vì so sánh tham chiếu, để EF Core
        // phát hiện đúng thay đổi khi cập nhật Images/Amenities của phòng.
        private static readonly ValueComparer<List<string>> StringListComparer = new(
            (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
            v => v.Aggregate(0, (hash, s) => HashCode.Combine(hash, s.GetHashCode())),
            v => v.ToList());

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingEquipment> BookingEquipments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Announcement> Announcements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Room.Images / Amenities lưu dạng chuỗi phân tách bởi "|" trong CSDL
            modelBuilder.Entity<Room>()
                .Property(r => r.Images)
                .HasConversion(
                    v => string.Join("|", v),
                    v => v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList())
                .Metadata.SetValueComparer(StringListComparer);

            modelBuilder.Entity<Room>()
                .Property(r => r.Amenities)
                .HasConversion(
                    v => string.Join("|", v),
                    v => v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList())
                .Metadata.SetValueComparer(StringListComparer);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.AppUser)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Review)
                .WithOne(r => r.Booking)
                .HasForeignKey<Review>(r => r.BookingId);

            modelBuilder.Entity<BookingEquipment>()
                .HasOne(be => be.Booking)
                .WithMany(b => b.Equipments)
                .HasForeignKey(be => be.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingEquipment>()
                .HasOne(be => be.Equipment)
                .WithMany(e => e.BookingEquipments)
                .HasForeignKey(be => be.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
