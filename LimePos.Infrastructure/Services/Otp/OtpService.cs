using LimePos.Infrastructure.Identity.Entities;
using LimePos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LimePos.Infrastructure.Services.Otp
{
    public class OtpService : IOtpService
    {
        private readonly AppDbContext _context;

        public OtpService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateOtpAsync(string userId, int expireMinutes = 5)
        {
            // 1️⃣ Önce eski aktif OTP'leri pasif yap
            var oldOtps = await _context.UserOtps
                .Where(x => x.UserId == userId && !x.IsUsed)
                .ToListAsync();

            foreach (var otp in oldOtps)
                otp.IsUsed = true;

            // 2️⃣ 6 haneli OTP üret
            var code = new Random().Next(100000, 999999).ToString();

            // 3️⃣ Veritabanına yaz
            _context.UserOtps.Add(new UserOtp
            {
                UserId = userId,
                Code = code,
                ExpireAt = DateTime.UtcNow.AddMinutes(expireMinutes),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return code;
        }

        public async Task<bool> VerifyOtpAsync(string userId, string code)
        {
            var otp = await _context.UserOtps
                .Where(x =>
                    x.UserId == userId &&
                    x.Code == code &&
                    !x.IsUsed &&
                    x.ExpireAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null)
                return false;

            otp.IsUsed = true;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
