using Warehouse.Models;
using Microsoft.AspNetCore.Mvc;

namespace Warehouse.Controllers
{
    public class WarehouseController : Controller
    {
        private readonly WarehouseContext _context = new WarehouseContext();
        public IActionResult Index()
        {
            TempData["FirstName"] = "First Name";

            List<Entrepot> entrepot = _context.Warehouses.OrderBy(e => e.Id).ToList();
            return View(entrepot);
        }

        public IActionResult Edit(string id)
        {
            Entrepot entrepot = _context.Warehouses.FirstOrDefault(e => e.Id.Equals(id));
            if (entrepot == null)
                return NotFound();
            return View(entrepot);
        }
        
        [HttpPost]
        public IActionResult Edit(Entrepot entrepot)
        {
            return RedirectToAction("Index");
        }

        public IActionResult Details(string id)
        {
            Entrepot entrepot = _context.Warehouses.FirstOrDefault(e => e.Id.Equals(id));
            if (entrepot == null)
                return NotFound();
            return View(entrepot);
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
