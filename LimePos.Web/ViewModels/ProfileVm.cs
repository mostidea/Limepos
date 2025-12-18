using System;

namespace LimePos.Web.ViewModels.Settings
{
    public class ProfileVm
    {
        public string UserId { get; set; } = null!;

        public string? FullName { get; set; }
        public string Role { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public string? ProfileImagePath { get; set; }

        public int? CompanyId { get; set; }
        public string CompanyName { get; set; } = "-";

        public DateTime? LastLoginDate { get; set; }
        public string? LastLoginIp { get; set; }

        public bool IsAdmin { get; set; }
    }
}
