using Microsoft.AspNetCore.Mvc;

namespace LimePos.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
