using LimePos.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;

namespace LimePos.Infrastructure.Identity.Entities
{
    // Sistemde oturum açan kullanıcıları temsil eder
    public class AppUser : IdentityUser
    {
        // ==============================
        // 🧑 KİŞİSEL BİLGİLER
        // ==============================

        // Ad Soyad
        public string? FullName { get; set; }

        // Telefon (kullanıcı güncelleyebilir)
        public string? Phone { get; set; }

        // Profil fotoğrafı yolu
        public string? ProfileImagePath { get; set; }

        // ==============================
        // 🏢 ŞİRKET / TENANT
        // ==============================

        // Hangi şirkete ait
        public Guid CompanyId { get; set; }

        // Navigation (ÖNEMLİ)
        public Company? Company { get; set; }

        // ==============================
        // 🔐 GÜVENLİK / OTURUM
        // ==============================

        // Son giriş tarihi
        public DateTime? LastLoginDate { get; set; }

        // Son giriş IP
        public string? LastLoginIp { get; set; }
        public DateTime? PasswordLastChanged { get; set; }

    }
}
