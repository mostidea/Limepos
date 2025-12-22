using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LimePos.Infrastructure.Identity.Entities
{
    public class UserOtp
    {
        [Key]
        public Guid Id { get; set; }

        // Hangi kullanıcıya ait
        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public AppUser User { get; set; } = null!;

        // 6 haneli OTP kodu
        [Required]
        [MaxLength(6)]
        public string Code { get; set; } = null!;

        // Ne zaman üretildi
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Ne zamana kadar geçerli
        public DateTime ExpireAt { get; set; }

        // Kullanıldı mı?
        public bool IsUsed { get; set; } = false;

        // SMS mi Mail mi?
        [MaxLength(20)]
        public string? Channel { get; set; } // SMS / EMAIL
    }
}
