using LimePos.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LimePos.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<AppRole> _roleManager;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<AppRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // 🟢 LOGIN SAYFASI (GET)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // 🟢 LOGIN İŞLEMİ (POST)
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string usernameOrEmail, string password, bool rememberMe)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Kullanıcı adı ve şifre zorunludur.";
                return View();
            }

            // Kullanıcı adı ya da e-posta ile bul
            var user = await _userManager.FindByNameAsync(usernameOrEmail)
                       ?? await _userManager.FindByEmailAsync(usernameOrEmail);

            if (user == null)
            {
                ViewBag.Error = "Kullanıcı bulunamadı.";
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, password, rememberMe, false);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        // 🟢 REGISTER SAYFASI (GET)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // 🟢 REGISTER İŞLEMİ (POST)
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string username, string email, string password, string fullName)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Tüm alanları doldurmanız gerekiyor.";
                return View();
            }

            // Kullanıcı adı veya e-posta zaten kayıtlı mı?
            var existingUser = await _userManager.FindByNameAsync(username)
                               ?? await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                ViewBag.Error = "Bu kullanıcı adı veya e-posta zaten kayıtlı.";
                return View();
            }

            var user = new AppUser
            {
                UserName = username,
                Email = email,
                FullName = fullName ?? string.Empty
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                // 🟢 Rol kontrolü: Admin yoksa oluştur
                if (!await _roleManager.RoleExistsAsync("Admin"))
                    await _roleManager.CreateAsync(new AppRole { Name = "Admin" });

                await _userManager.AddToRoleAsync(user, "Admin");

                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Index", "Home");
            }

            // Hata mesajlarını ViewBag’e aktar
            ViewBag.Error = string.Join("<br>", result.Errors.Select(e => e.Description));
            return View();
        }

        // 🟢 ÇIKIŞ
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // 🟢 Erişim Engellendi
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
