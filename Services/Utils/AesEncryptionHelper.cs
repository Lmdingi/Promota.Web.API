using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services.Utils
{
    public static class AesEncryptionHelper
    {
        // props

        // fields
        private static readonly string key = "ThisIsA32ByteLongSecretKey123456";
        private static readonly string iv = "ThisIsAnIV123456";

        // ctors

        // methods
        public static string? Encrypt<T>(T? obj)
        {
            if (obj == null)
            {
                return null;
            }

            string json = JsonSerializer.Serialize(obj);
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform encryptor = aes.CreateEncryptor();

                using MemoryStream ms = new();
                using CryptoStream cs = new(ms, encryptor, CryptoStreamMode.Write);
                using (StreamWriter writer = new(cs))
                {
                    writer.Write(json);
                }

                return Convert.ToBase64String(ms.ToArray());
            }
        }

        public static T? Decrypt<T>(string? encrypted)
        {
            if (string.IsNullOrEmpty(encrypted))
            {
                return default;
            }

            byte[] cipherBytes = Convert.FromBase64String(encrypted);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform decryptor = aes.CreateDecryptor();

                using MemoryStream ms = new(cipherBytes);
                using CryptoStream cs = new(ms, decryptor, CryptoStreamMode.Read);
                using StreamReader reader = new(cs);
                {
                    string json = reader.ReadToEnd();
                    return JsonSerializer.Deserialize<T>(json);
                }
            }
        }
    }
}
