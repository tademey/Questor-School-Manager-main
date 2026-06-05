namespace FeeManagerWeb.Models.Account
{
    public class UserSettingsViewModel
    {
        public bool EmailNotifications { get; set; }
        public bool SmsNotifications { get; set; }
        public bool DarkMode { get; set; }
        public string Language { get; set; } = "en";
        public string TimeZone { get; set; } = "UTC";
        public bool TwoFactorAuthentication { get; set; }
    }
}
