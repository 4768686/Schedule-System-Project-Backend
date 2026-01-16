using System.Security.Cryptography;
using System.Text;

namespace Service
{
    public static class PasswordHelper
    {
        // 生成盐值
        public static string GenerateSalt()
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        // 生成哈希密码
        public static string HashPassword(string password, string salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(16);
                return Convert.ToBase64String(hash);
            }
        }

        // 验证密码
        public static bool VerifyPassword(string inputPassword, string storedHash, string storedSalt)
        {
            string hashOfInput = HashPassword(inputPassword, storedSalt);
            return hashOfInput.Equals(storedHash);
        }
    }
}