using LimePos.Infrastructure;
using LimePos.Domain.Entities;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LimePos.Web.Controllers
{
    public class StockCountController : Controller
    {
        private readonly AppDbContext _context;

        public StockCountController(AppDbContext context)
        {
            _context = context;
        }

        // Liste
        public IActionResult Index()
        {
            var stockCounts = _context.StockCounts.ToList();
            return View(stockCounts);
        }

        // Detay
        public IActionResult Detail(int id)
        {
            var stock = _context.StockCounts.Find(id);
            if (stock == null) return NotFound();
            return View(stock);
        }

        // Yeni Sayım
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StockCount stockCount)
        {
            if (ModelState.IsValid)
            {
                _context.StockCounts.Add(stockCount);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(stockCount);
        }

        // Düzenle
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var stock = _context.StockCounts.Find(id);
            if (stock == null) return NotFound();
            return View(stock);
        }

        [HttpPost]
        public IActionResult Edit(StockCount stockCount)
        {
            if (ModelState.IsValid)
            {
                _context.StockCounts.Update(stockCount);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(stockCount);
        }

        // Sil
        public IActionResult Delete(int id)
        {
            var stock = _context.StockCounts.Find(id);
            if (stock != null)
            {
                _context.StockCounts.Remove(stock);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
