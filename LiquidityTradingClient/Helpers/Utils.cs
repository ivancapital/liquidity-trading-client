using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Helpers
{
    public class Utils
    {
        const string DEFAULT_SALTS = "11152025";

        public static string EncryptData(string data, string key, string iv)
        {
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv); ;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(data);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        public static string DecryptData(string data, string key, string iv)
        {
            byte[] buffer = Convert.FromBase64String(data);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }

        public static string Encrypt(string plainText, string password)
        {
            byte[] salt = Encoding.UTF8.GetBytes(DEFAULT_SALTS);

            using var key = new Rfc2898DeriveBytes(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256);

            using Aes aes = Aes.Create();
            aes.Key = key.GetBytes(32);
            aes.IV = key.GetBytes(16);

            using MemoryStream ms = new MemoryStream();
            using CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);

            byte[] data = Encoding.UTF8.GetBytes(plainText);
            cs.Write(data, 0, data.Length);
            cs.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText, string password)
        {
            byte[] salt = Encoding.UTF8.GetBytes(DEFAULT_SALTS);

            using var key = new Rfc2898DeriveBytes(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256);

            using Aes aes = Aes.Create();
            aes.Key = key.GetBytes(32);
            aes.IV = key.GetBytes(16);

            using MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }

        public static string RandomHex(int length)
        {
            int byteLength = (length + 1) / 2;
            byte[] bytes = new byte[byteLength];

            RandomNumberGenerator.Fill(bytes);

            string hex = Convert.ToHexString(bytes);
            return hex.Substring(0, length);
        }

        public static string ConvertToBase64String(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);

            return Convert.ToBase64String(bytes);
        }

        public static string ConvertToLocalTimeString(string utcTimeString)
        {
            DateTime dateTime = DateTime.Parse(utcTimeString);

            return dateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static long GetDateNowSeconds()
        {
            DateTime unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime nowUtc = DateTime.UtcNow;

            TimeSpan diff = nowUtc - unixEpoch;

            return (long)diff.TotalSeconds;
        }

        public static string ConvertEpochToLocalTimeString(long epoch)
        {
            return DateTimeOffset.FromUnixTimeSeconds(epoch).UtcDateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static decimal FloorDecimal(decimal value, int decimals)
        {
            decimal factor = (decimal)Math.Pow(10, decimals);
            return Math.Floor(value * factor) / factor;
        }
    }
}
