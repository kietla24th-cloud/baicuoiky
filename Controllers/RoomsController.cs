using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;
using StudySpace.Models.ViewModels;
using StudySpace.Services;

namespace StudySpace.Controllers
{
    public class RoomsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly BookingAvailabilityService _availability;

        public RoomsController(AppDbContext db, BookingAvailabilityService availability)
        {
            _db = db;
            _availability = availability;
        }

        public IActionResult Index(string? building, int? minCapacity, string? amenity)
        {
            var query = _db.Rooms.Where(r => r.Status != RoomStatus.Disabled).AsQueryable();

            if (!string.IsNullOrWhiteSpace(building))
                query = query.Where(r => r.Building == building);

            if (minCapacity.HasValue)
                query = query.Where(r => r.Capacity >= minCapacity.Value);

            var rooms = query.OrderBy(r => r.Building).ThenBy(r => r.Code).ToList();

            if (!string.IsNullOrWhiteSpace(amenity))
                rooms = rooms.Where(r => r.Amenities.Any(a => a.Contains(amenity, StringComparison.OrdinalIgnoreCase))).ToList();

            ViewBag.Buildings = _db.Rooms.Select(r => r.Building).Distinct().OrderBy(b => b).ToList();
            ViewBag.SelectedBuilding = building;
            ViewBag.SelectedCapacity = minCapacity;
            ViewBag.SelectedAmenity = amenity;

            return View(rooms);
        }

        public IActionResult Details(int id, DateOnly? date)
        {
            var room = _db.Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null) return NotFound();

            var chosenDate = date ?? DateOnly.FromDateTime(DateTime.Now);

            var vm = new RoomAvailabilityViewModel
            {
                Room = room,
                Date = chosenDate,
                Slots = _availability.BuildDaySlots(room, chosenDate),
                RecentReviews = _db.Reviews
                    .Where(r => r.RoomId == id)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            foreach (var r in vm.RecentReviews)
                r.AppUser = _db.Users.FirstOrDefault(u => u.Id == r.AppUserId);

            return View(vm);
        }
    }
}
