using LimePos.Domain.Entities;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LimePos.Web.Controllers
{
    public class StockTransferController : Controller
    {
        private readonly AppDbContext _context;

        public StockTransferController(AppDbContext context)
        {
            _context = context;
        }

        // 🧾 Listeleme
        public IActionResult Index()
        {
            var transfers = _context.StockTransfers
                .Include(x => x.Product)
                .Include(x => x.FromWarehouse)
                .Include(x => x.ToWarehouse)
                .OrderByDescending(x => x.TransferDate)
                .ToList();

            return View(transfers);
        }

        // ➕ Yeni Transfer
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.ToList();
            ViewBag.Warehouses = _context.Warehouses.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(StockTransfer model)
        {
            _context.StockTransfers.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
