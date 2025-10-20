using LimePos.Infrastructure;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LimePos.Web.Controllers
{
    public class StockController : Controller
    {
        private readonly AppDbContext _context;
        public StockController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult LowStock()
        {
            var lowStockProducts = _context.Products
                .Where(p => p.StockQuantity <= p.MinStock)
                .ToList();
            return View(lowStockProducts);
        }
    }
}
