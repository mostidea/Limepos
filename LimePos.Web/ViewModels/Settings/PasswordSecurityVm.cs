namespace LimePos.Web.ViewModels.Settings
{
    public class PasswordSecurityVm
    {
        // 🔐 Parola değiştirme
        public string CurrentPassword { get; set; } = "";
        public string NewPassword { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";

        // 🔎 Güvenlik bilgileri (read-only)
        public DateTime? LastLoginDate { get; set; }
        public string? LastLoginIp { get; set; }
        public DateTime? PasswordLastChanged { get; set; }

        // 👑 Yetki
        public bool IsAdmin { get; set; }
    }
}
