using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;
using StudySpace.Models;

namespace StudySpace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminEquipmentController : Controller
    {
        private readonly AppDbContext _db;

        public AdminEquipmentController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Equipments.OrderBy(e => e.Category).ThenBy(e => e.Name).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Equipment model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                TempData["Error"] = "Vui lòng nhập tên thiết bị.";
                return RedirectToAction("Index");
            }
            _db.Equipments.Add(model);
            _db.SaveChanges();
            TempData["Success"] = "Đã thêm thiết bị mới.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string name, string category, string description, string image, int totalQuantity)
        {
            var eq = _db.Equipments.FirstOrDefault(e => e.Id == id);
            if (eq == null) return NotFound();

            eq.Name = name;
            eq.Category = category;
            eq.Description = description ?? "";
            eq.Image = image ?? "";
            eq.TotalQuantity = totalQuantity;
            _db.SaveChanges();

            TempData["Success"] = "Đã cập nhật thiết bị.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var eq = _db.Equipments.FirstOrDefault(e => e.Id == id);
            if (eq != null)
            {
                _db.Equipments.Remove(eq);
                _db.SaveChanges();
                TempData["Success"] = "Đã xóa thiết bị.";
            }
            return RedirectToAction("Index");
        }
    }
}
