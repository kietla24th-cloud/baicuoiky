using Microsoft.AspNetCore.Mvc;
using StudySpace.Data;

namespace StudySpace.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly AppDbContext _db;

        public EquipmentController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var equipments = _db.Equipments.OrderBy(e => e.Category).ThenBy(e => e.Name).ToList();
            return View(equipments);
        }
    }
}
