using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LimePos.Web.Controllers
{
    [Authorize]  // ?? Bu satýr sayesinde sadece giriþ yapan kullanýcý eriþebilir
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
