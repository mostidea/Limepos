using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LimePos.Web.Controllers
{
    [Authorize]
    public class StockController : Controller
    {
        private readonly AppDbContext _context;

        public StockController(AppDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // AZALAN STOKLAR
        // =====================================================
        public IActionResult LowStock()
        {
            var lowStockProducts = _context.Products
                .Where(p => p.StockQuantity <= p.MinStock)
                .OrderBy(p => p.StockQuantity)
                .ToList();

            return View(lowStockProducts);
        }
    }
}
