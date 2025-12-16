namespace LimePos.Infrastructure.Services.Otp
{
    public interface IOtpService
    {
        /// <summary>
        /// Kullanıcı için OTP üretir
        /// </summary>
        Task<string> GenerateOtpAsync(string userId, int expireMinutes = 5);

        /// <summary>
        /// OTP doğrular (tek kullanımlık)
        /// </summary>
        Task<bool> VerifyOtpAsync(string userId, string code);
    }
}
