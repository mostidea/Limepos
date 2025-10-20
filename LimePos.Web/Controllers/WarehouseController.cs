using LimePos.Domain.Entities;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LimePos.Web.Controllers
{
    public class WarehouseController : Controller
    {
        private readonly AppDbContext _context;

        public WarehouseController(AppDbContext context)
        {
            _context = context;
        }

        // 🧱 Listeleme
        public IActionResult Index()
        {
            var list = _context.Warehouses.ToList();
            return View(list);
        }

        // ➕ Yeni Depo Ekle
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Warehouse model)
        {
            // Model doğrulaması olmadan direkt ekleme
            _context.Warehouses.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // ✏️ Düzenle
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var warehouse = _context.Warehouses.Find(id);
            if (warehouse == null)
                return RedirectToAction("Index"); // bulunamazsa listeye dön
            return View(warehouse);
        }

        [HttpPost]
        public IActionResult Edit(Warehouse model)
        {
            var existing = _context.Warehouses.Find(model.Id);
            if (existing != null)
            {
                existing.Name = model.Name;
                existing.Location = model.Location;
                existing.Description = model.Description;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // 👁️ Detay
        public IActionResult Detail(int id)
        {
            var warehouse = _context.Warehouses.Find(id);
            if (warehouse == null)
                return RedirectToAction("Index");
            return View(warehouse);
        }

        // 🗑️ Silme
        public IActionResult Delete(int id)
        {
            var warehouse = _context.Warehouses.Find(id);
            if (warehouse != null)
            {
                _context.Warehouses.Remove(warehouse);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
