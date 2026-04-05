using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Azeu_Services_V2.Utils
{
    /// <summary>
    /// AES-256 encryption/decryption helper.
    /// Replace AES_KEY with any string — no length requirement.
    /// </summary>
    public static class AESCrypt
    {
        // ─── REPLACE THIS KEY — any length is fine ──────────────────────────────
        public static string AES_KEY = "azeu";
        // ────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Encrypts plain text using AES-256-CBC.
        /// Returns a Base64 string: [16-byte IV] + [cipher bytes].
        /// </summary>
        public static string Encrypt(string plainText, string key)
        {
            byte[] keyBytes = GetKeyBytes(key);

            using var aes = Aes.Create();
            aes.KeySize = 256;
            aes.BlockSize = 128;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = keyBytes;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // Prepend IV to cipher so we can extract it during decryption
            byte[] result = new byte[aes.IV.Length + cipherBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// Decrypts a Base64 AES-256-CBC cipher string produced by <see cref="Encrypt"/>.
        /// </summary>
        public static string Decrypt(string cipherText, string key)
        {
            byte[] keyBytes = GetKeyBytes(key);
            byte[] fullBytes = Convert.FromBase64String(cipherText);

            // First 16 bytes are the IV
            byte[] iv = new byte[16];
            byte[] cipherBytes = new byte[fullBytes.Length - 16];
            Buffer.BlockCopy(fullBytes, 0, iv, 0, 16);
            Buffer.BlockCopy(fullBytes, 16, cipherBytes, 0, cipherBytes.Length);

            using var aes = Aes.Create();
            aes.KeySize = 256;
            aes.BlockSize = 128;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = keyBytes;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            return Encoding.UTF8.GetString(plainBytes);
        }

        // Ensures the key is always exactly 32 bytes (truncates or zero-pads)
        private static byte[] GetKeyBytes(string key)
        {
            byte[] keyBytes = new byte[32];
            byte[] rawBytes = Encoding.UTF8.GetBytes(key);
            Buffer.BlockCopy(rawBytes, 0, keyBytes, 0, Math.Min(rawBytes.Length, 32));
            return keyBytes;
        }
    }
}