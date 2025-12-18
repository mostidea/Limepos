using LimePos.Infrastructure.Identity.Entities;
using LimePos.Web.ViewModels.Settings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LimePos.Web.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public SettingsController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        // =====================================================
        // PROFİL & HESAP BİLGİLERİ (GET)
        // =====================================================
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.Users
                .Include(x => x.Company)
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
                return Unauthorized();

            // 🔐 Rolü DB'den al
            var roles = await _userManager.GetRolesAsync(user);
            var roleName = roles.FirstOrDefault() ?? "Kullanıcı";

            var vm = new ProfileVm
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Phone = user.Phone,
                ProfileImagePath = user.ProfileImagePath,

                CompanyId = user.CompanyId,
                CompanyName = user.Company?.Name ?? "-",

                LastLoginDate = user.LastLoginDate,
                LastLoginIp = user.LastLoginIp,

                Role = roleName,
                IsAdmin = roleName == "Admin"
            };

            return View(vm);
        }

        // =====================================================
        // PROFİL GÜNCELLE (POST - AJAX)
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(
            string phone,
            IFormFile? profileImage)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return Unauthorized();

            // 📞 Telefon
            user.Phone = phone;

            // 🖼️ Profil fotoğrafı
            if (profileImage != null && profileImage.Length > 0)
            {
                var ext = Path.GetExtension(profileImage.FileName);
                var fileName = $"user_{user.Id}{ext}";

                var uploadFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads/profile"
                );

                // klasör yoksa oluştur
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profileImage.CopyToAsync(stream);
                }

                user.ProfileImagePath = "/uploads/profile/" + fileName;
            }

            await _userManager.UpdateAsync(user);

            return Json(new
            {
                success = true,
                imagePath = user.ProfileImagePath
            });
        }
        // =====================================================
        // PAROLA & GÜVENLİK (GET)
        // =====================================================
        public async Task<IActionResult> Security()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);
            var roleName = roles.FirstOrDefault() ?? "Kullanıcı";

            var vm = new PasswordSecurityVm
            {
                LastLoginDate = user.LastLoginDate,
                LastLoginIp = user.LastLoginIp,
                PasswordLastChanged = user.PasswordLastChanged,
                IsAdmin = roleName == "Admin"
            };

            return View(vm);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePasswordAjax(
    [FromBody] PasswordSecurityVm model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                return Json(new { success = false, message = "Yeni şifreler eşleşmiyor." });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

            if (!result.Succeeded)
            {
                var error = result.Errors.FirstOrDefault()?.Description ?? "Şifre değiştirilemedi.";
                return Json(new { success = false, message = error });
            }

            // 🔐 parola değişim tarihi
            user.PasswordLastChanged = DateTime.Now;
            await _userManager.UpdateAsync(user);

            // 🚪 otomatik logout
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

            return Json(new
            {
                success = true,
                redirectUrl = "/Account/Login"
            });
        }


    }
}
