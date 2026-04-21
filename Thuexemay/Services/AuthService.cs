using Thuexemay.Models;

namespace Thuexemay.Services
{
    /// <summary>
    /// Service xử lý authentication
    /// </summary>
    public static class AuthService
    {
        private const int WorkFactor = 12;

        /// <summary>
        /// Hash mật khẩu sử dụng BCrypt
        /// </summary>
        public static string HashPassword(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Mật khẩu không được để trống", nameof(plainText));

            return BCrypt.Net.BCrypt.HashPassword(plainText, WorkFactor);
        }

        /// <summary>
        /// Xác thực mật khẩu
        /// </summary>
        public static bool VerifyPassword(string plainText, string hash)
        {
            if (string.IsNullOrEmpty(plainText) || string.IsNullOrEmpty(hash))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(plainText, hash);
            }
            catch
            {
                return false;
            }
        }
    }
}
