using Microsoft.AspNetCore.Identity;

namespace LimePos.Infrastructure.Identity.Entities
{
    // Sistemde oturum açan kullanıcıları temsil eder
    public class AppUser : IdentityUser
    {
        // Hangi şirkete ait olduğunu tutar
        public int? CompanyId { get; set; }

        // 👇 Ad Soyad bilgisi
        public string? FullName { get; set; }
    }
}
