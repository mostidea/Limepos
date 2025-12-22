using LimePos.Domain.Entities;
using LimePos.Infrastructure.Identity.Entities;
using LimePos.Infrastructure.Persistence;
using LimePos.Infrastructure.Services.Otp;
using LimePos.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LimePos.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AppDbContext appDbContext;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            AppDbContext appDbContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            this.appDbContext = appDbContext;
        }

        // =====================================================
        // LOGIN
        // =====================================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "E-posta / Telefon ve şifre zorunludur.");
                return View();
            }

            // 🔍 Email veya Telefon ile kullanıcı bul
            var user =
                await _userManager.FindByEmailAsync(email)
                ?? _userManager.Users.FirstOrDefault(u => u.PhoneNumber == email);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı.");
                return View();
            }

            // 🔐 Giriş denemesi
            var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                //yanlış şifre için tabloya kayıt eklenebilir   

                var dto = new UserLog
                {
                    AppUserId = Guid.Parse(user.Id),
                    Message = "Yanlış şifre denemesi"
                };
                await appDbContext.UserLogs.AddAsync(dto);
                await appDbContext.SaveChangesAsync();

                ModelState.AddModelError("", "Giriş başarısız. Bilgilerinizi kontrol edin." + "Yanlış şifre denemesi" + user.AccessFailedCount);
                return View();
            }
            // ===============================
            // AKTİF OTURUM KAYDI OLUŞTUR
            // ===============================
            var session = new UserSession
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Parse(user.Id),
                CompanyId = Guid.Empty,
                // ⚠️ AppUser’da CompanyId varsa
                SessionToken = Guid.NewGuid().ToString(),
                DeviceName = Request.Headers["User-Agent"].ToString(),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                LoginAt = DateTime.UtcNow,
                IsActive = true
            };

            await appDbContext.UserSessions.AddAsync(session);
            await appDbContext.SaveChangesAsync();


            // ✅ SON GİRİŞ BİLGİLERİNİ DB'YE YAZ (TEK YER)
            user.LastLoginDate = DateTime.Now;
            user.LastLoginIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _userManager.UpdateAsync(user);

            // 🔐 ROLÜ DB'DEN AL
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Kullanıcı";

            // 🔁 ROL BAZLI YÖNLENDİRME
            if (role == "Admin")
                return RedirectToAction("Index", "AdminDashboard");

            return RedirectToAction("Index", "Home");
        }


        // =====================================================
        // REGISTER
        // =====================================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string fullName,
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "E-posta ve şifre zorunludur.");
                return View();
            }

            var user = new AppUser
            {
                UserName = email,
                Email = email,
                FullName = string.IsNullOrWhiteSpace(fullName)
                    ? "İsimsiz Kullanıcı"
                    : fullName
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Business");
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View();
        }

        // =====================================================
        // FORGOT PASSWORD
        // =====================================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("", "E-posta adresi zorunludur.");
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);

            // 🔐 Güvenlik: kullanıcı yoksa bile başarılı gibi davran
            if (user == null)
            {
                ViewBag.Success = true;
                return View();
            }

            // 🔢 OTP üretimi (email / sms)
            // otpService burada çağrılabilir (ileride)
            // şimdilik VerifyOtp ekranına yönlendiriyoruz

            return RedirectToAction("VerifyOtp", new { userId = user.Id });
        }

        // =====================================================
        // OTP VERIFY
        // =====================================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult VerifyOtp(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            return View(new VerifyOtpVm { UserId = userId });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(
            VerifyOtpVm model,
            [FromServices] IOtpService otpService)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isValid = await otpService.VerifyOtpAsync(model.UserId, model.Code);

            if (!isValid)
            {
                ModelState.AddModelError("", "OTP kodu geçersiz veya süresi dolmuş.");
                return View(model);
            }

            return RedirectToAction("ResetPassword", new { userId = model.UserId });
        }

        // =====================================================
        // RESET PASSWORD (OTP SONRASI)
        // =====================================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            return View(new ResetPasswordVm
            {
                UserId = userId
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVm model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return RedirectToAction("Login");

            // 🔐 Token burada güvenli şekilde üretilir
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                model.NewPassword
            );

            if (result.Succeeded)
                return RedirectToAction("Login");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // =====================================================
        // LOGOUT
        // =====================================================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var activeSessions = appDbContext.UserSessions
                .Where(x => x.UserId == userId && x.IsActive)
                .ToList();

            foreach (var session in activeSessions)
            {
                session.IsActive = false;
                session.LogoutAt = DateTime.UtcNow;
            }

            await appDbContext.SaveChangesAsync();
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginAjax(
     string email,
     string password,
     bool rememberMe = false)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return Json(new
                {
                    success = false,
                    message = "E-posta ve şifre zorunludur."
                });
            }

            var user =
                await _userManager.FindByEmailAsync(email)
                ?? _userManager.Users.FirstOrDefault(u => u.PhoneNumber == email);

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Kullanıcı bulunamadı."
                });
            }

            // 🔒 HESAP ZATEN KİLİTLİ Mİ?
            if (await _userManager.IsLockedOutAsync(user))
            {
                return Json(new
                {
                    success = false,
                    locked = true
                });
            }

            // 🔐 GİRİŞ DENEMESİ
            var result = await _signInManager.PasswordSignInAsync(
                user,
                password,
                rememberMe,
                lockoutOnFailure: true // ❗ ÇOK ÖNEMLİ
            );

            // ❌ HATALI ŞİFRE
            if (!result.Succeeded)
            {
                var failedCount = await _userManager.GetAccessFailedCountAsync(user);
                var maxAttempts = _userManager.Options.Lockout.MaxFailedAccessAttempts;
                var remaining = maxAttempts - failedCount;

                return Json(new
                {
                    success = false,
                    message = remaining > 0
                        ? $"Hatalı şifre. Kalan deneme hakkı: {remaining}"
                        : "Hesabınız kilitlendi.",
                    locked = remaining <= 0
                });
            }

            // ✅ BAŞARILI GİRİŞ → SAYAÇ SIFIRLANIR
            await _userManager.ResetAccessFailedCountAsync(user);
            var session = new UserSession
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Parse(user.Id),
                CompanyId = Guid.Empty,

                SessionToken = Guid.NewGuid().ToString(),
                DeviceName = Request.Headers["User-Agent"].ToString(),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                LoginAt = DateTime.UtcNow,
                IsActive = true
            };

            await appDbContext.UserSessions.AddAsync(session);
            await appDbContext.SaveChangesAsync();

            user.LastLoginDate = DateTime.Now;
            user.LastLoginIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _userManager.UpdateAsync(user);

            return Json(new
            {
                success = true,
                redirectUrl = Url.Action("Index", "Home")
            });
        }


    }
}
