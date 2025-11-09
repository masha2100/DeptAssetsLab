using DeptAssets.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeptAssets.Web.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly AppDbContext _db;
        public EquipmentController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Equipment
                .Include(e => e.Category)
                .Include(e => e.Location)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.Equipment
                .Include(e => e.Category)
                .Include(e => e.Location)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }
    }
}
