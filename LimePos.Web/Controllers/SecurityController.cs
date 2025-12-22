using LimePos.Infrastructure.Persistence;
using LimePos.Infrastructure.Identity.Entities;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LimePos.Web.Controllers
{
    [Authorize]
    public class SecurityController : Controller
    {
        private readonly AppDbContext _db;

        public SecurityController(AppDbContext db)
        {
            _db = db;
        }

        // =====================================
        // AKTİF OTURUMLAR
        // =====================================
        public async Task<IActionResult> Sessions()
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var sessions = await _db.UserSessions
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.LoginAt)
                .ToListAsync();

            return View(sessions);
        }

        // =====================================
        // TEK OTURUM SONLANDIR
        // =====================================
        [HttpPost]
        public async Task<IActionResult> Terminate(Guid id)
        {
            var session = await _db.UserSessions
                .FirstOrDefaultAsync(x => x.Id == id);

            if (session == null)
                return NotFound();

            session.IsActive = false;
            session.LogoutAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok();
        }

        // =====================================
        // TÜM OTURUMLARI SONLANDIR
        // =====================================
        [HttpPost]
        public async Task<IActionResult> TerminateAll()
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var sessions = await _db.UserSessions
                .Where(x => x.UserId == userId && x.IsActive)
                .ToListAsync();

            foreach (var s in sessions)
            {
                s.IsActive = false;
                s.LogoutAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
