using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Azeu_Services_V2.Utils
{
    /// <summary>
    /// Handles storing and retrieving an encrypted password credential.
    ///
    /// Priority order:
    ///   1. Local JSON file (encrypted) — fast, offline
    ///   2. Remote API fallback         — when JSON file is missing
    ///
    /// JSON file format:
    /// {
    ///   "password": "<AES-encrypted-base64>"
    /// }
    ///
    /// API fallback expects the endpoint to return:
    /// {
    ///   "password": "<plain text password>"
    /// }
    /// </summary>
    public static class CredentialStore
    {
        // ─── CONFIGURE THESE ────────────────────────────────────────────────────
        private static readonly string CredentialFileName = "important/credentials.json";
        private static readonly bool allowFetchURL = false;
        private static readonly string FallbackApiUrl = "https://your-api.com/get-credentials"; // TODO: replace
        // ────────────────────────────────────────────────────────────────────────

        private static readonly HttpClient _http = new HttpClient();

        /// <summary>Full path of the credential file beside the running .exe.</summary>
        private static string CredentialFilePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CredentialFileName);

        // ── SAVE ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Encrypts <paramref name="plainPassword"/> and saves it to the local JSON file.
        /// </summary>
        public static void SavePassword(string plainPassword)
        {
            string encrypted = AESCrypt.Encrypt(plainPassword, AESCrypt.AES_KEY);

            var payload = new { password = encrypted };
            string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(CredentialFilePath, json);
        }

        /// <summary>
        /// Returns true if the given plain text password matches the stored credential.
        /// </summary>
        public static bool ValidatePassword(string plainPasswordToCheck)
        {
            try
            {
                if (GlobalData.IsDeployed)
                {
                    string storedPassword = LoadPassword();
                    return storedPassword == plainPasswordToCheck;
                }
                else
                {
                    if(GlobalData.DefaultPassword == plainPasswordToCheck) { 
                        return true; 
                    } else { 
                        return false;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // ── LOAD ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Returns the decrypted password.
        /// Reads from the local JSON file when available; falls back to the API otherwise.
        /// Throws <see cref="InvalidOperationException"/> if both sources fail.
        /// </summary>
        public static async Task<string> LoadPasswordAsync()
        {
            // 1. Try local file first
            if (File.Exists(CredentialFilePath))
            {
                try
                {
                    return LoadFromFile();
                }
                catch
                {
                    // File is corrupt / tampered — fall through to API
                }
            }


            if (!allowFetchURL)
            {
                //MessageBox.Show($"Password validation failed: API fetch is disabled. Please enter the default password '{GlobalData.DefaultPassword}'.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return GlobalData.DefaultPassword;
            }

            // 2. Fallback: fetch from API
            string apiPassword = await FetchPasswordFromApiAsync();

            // Persist the freshly fetched password so future launches work offline
            SavePassword(apiPassword);

            return apiPassword;
        }

        /// <summary>Synchronous convenience wrapper around <see cref="LoadPasswordAsync"/>.</summary>
        public static string LoadPassword() => LoadPasswordAsync().GetAwaiter().GetResult();

        // ── PRIVATE HELPERS ─────────────────────────────────────────────────────

        private static string LoadFromFile()
        {
            string json = File.ReadAllText(CredentialFilePath);
            var doc = JsonDocument.Parse(json);
            string encrypted = doc.RootElement.GetProperty("password").GetString()
                               ?? throw new InvalidOperationException("'password' field is null in credential file.");

            return AESCrypt.Decrypt(encrypted, AESCrypt.AES_KEY);
        }

        private static async Task<string> FetchPasswordFromApiAsync()
        {
            HttpResponseMessage response;

            try
            {
                response = await _http.GetAsync(FallbackApiUrl);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Credential file not found and API request failed: {ex.Message}", ex);
            }

            string body = await response.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(body);

            if (!doc.RootElement.TryGetProperty("password", out var passwordElement))
                throw new InvalidOperationException("API response did not contain a 'password' field.");

            string plainPassword = passwordElement.GetString()
                ?? throw new InvalidOperationException("API returned a null 'password'.");

            return plainPassword;
        }
    }
}