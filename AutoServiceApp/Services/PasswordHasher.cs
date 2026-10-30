using System.Security.Cryptography;
using System.Text;

namespace AutoServiceApp.Services
{
    /// <summary>Хеширование паролей: в БД хранится только SHA-256, а не сам пароль.</summary>
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder(64);
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
