using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AuthenticationService.Services
{
    public interface IEncryptionService
    {
        string EncryptPassword(string text);
        string DecryptPassword(string text);
    }

    public class EncryptionService(IConfiguration configuration) : IEncryptionService
    {
        private readonly string secretKey =
            configuration["Secret:AppKey"]
            ?? throw new InvalidOperationException(
                "Secret:AppKey is required in appsettings.json"
            );

        public string EncryptPassword(string password)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(secretKey);
            aes.IV = new byte[16];
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(GetPaddedPassword(password));
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            return Convert.ToBase64String(cipherBytes);
        }
        public string DecryptPassword(string text)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(secretKey);
            aes.IV = new byte[16];
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            var cipherBytes = Convert.FromBase64String(text);
            var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            return GetUnpaddedPassword(Encoding.UTF8.GetString(plainBytes));
        }
        private static string GetPaddedPassword(string password)
        {
            int padding = 256 - password.Length;
            string newPassword = password.PadRight(256 - padding.ToString().Length,'=') + padding.ToString();
            return newPassword;
        }
        private static string GetUnpaddedPassword(string paddedPassword)
        {
            var digitChars = paddedPassword
                .Reverse()
                .TakeWhile(char.IsDigit)
                .Reverse()
                .ToArray();

            var number = new string(digitChars);
            string result = paddedPassword.Substring(0, 256 - int.Parse(number));
            return result;
        }
    }
}
