using System;

namespace LimePos.Infrastructure.Identity.Entities
{
    public class PasswordResetOtp
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public string Code { get; set; } = null!;

        public DateTime ExpireAt { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
