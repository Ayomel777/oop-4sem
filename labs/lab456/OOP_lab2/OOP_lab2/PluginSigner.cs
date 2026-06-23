using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace OOP_lab2
{
    public static class PluginSigner
    {
        private static readonly byte[] SecretKey =
            Encoding.UTF8.GetBytes("OOP_Lab4");
        
        private const int MaxSignatureAgeDays = 3650;
        
        private const string SigExtension = ".sig";


        private class SignatureData
        {
            public string FileHash { get; set; }
            
            public DateTime SignedAt { get; set; }
            
            public string PluginName { get; set; }
            
            public string Hmac { get; set; }
        }
        
        public static void Sign(string dllPath, string pluginName)
        {
            if (!File.Exists(dllPath))
                throw new FileNotFoundException($"DLL not found: {dllPath}");
            
            string fileHash = ComputeFileHash(dllPath);

            var data = new SignatureData
            {
                FileHash   = fileHash,
                SignedAt   = DateTime.UtcNow,
                PluginName = pluginName,
                Hmac       = "" 
            };
            
            data.Hmac = ComputeHmac(data.FileHash, data.SignedAt, data.PluginName);
            
            string sigPath = dllPath + SigExtension;
            string json    = JsonSerializer.Serialize(data,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(sigPath, json);

            Console.WriteLine($"Signed: {Path.GetFileName(dllPath)}");
            Console.WriteLine($"Hash:   {fileHash}");
            Console.WriteLine($"Time:   {data.SignedAt:u}");
            Console.WriteLine($"Sig:    {sigPath}");
        }
        
        public static bool Verify(string dllPath, out string message)
        {
            string sigPath = dllPath + SigExtension;

            if (!File.Exists(sigPath))
            {
                message = "No signature file (.sig) found - plugin not trusted";
                return false;
            }

            SignatureData data;
            try
            {
                string json = File.ReadAllText(sigPath);
                data = JsonSerializer.Deserialize<SignatureData>(json);

                if (data == null)
                {
                    message = "Signature file is empty or invalid JSON";
                    return false;
                }
            }
            catch (Exception ex)
            {
                message = $"Failed to read signature file: {ex.Message}";
                return false;
            }
            
            string expectedHmac = ComputeHmac(data.FileHash, data.SignedAt, data.PluginName);
            if (!CryptographicEquals(expectedHmac, data.Hmac))
            {
                message = "Signature HMAC mismatch - signature file was tampered";
                return false;
            }
            
            TimeSpan age = DateTime.UtcNow - data.SignedAt;
            if (age.TotalDays > MaxSignatureAgeDays)
            {
                message = $"Signature expired ({age.TotalDays:F0} days old, max {MaxSignatureAgeDays})";
                return false;
            }
            
            if (data.SignedAt > DateTime.UtcNow.AddMinutes(5))
            {
                message = "Signature has future timestamp - possible clock manipulation";
                return false;
            }
            
            string actualHash = ComputeFileHash(dllPath);
            if (!CryptographicEquals(actualHash, data.FileHash))
            {
                message = "DLL hash mismatch - file was modified after signing";
                return false;
            }

            message = $"Valid (signed {data.SignedAt:u}, plugin: {data.PluginName})";
            return true;
        }
        
        private static string ComputeFileHash(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            byte[] hash = sha256.ComputeHash(stream);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        private static string ComputeHmac(string fileHash, DateTime signedAt, string pluginName)
        {

            string payload = $"{fileHash}|{signedAt:O}|{pluginName}";

            using var hmac = new HMACSHA256(SecretKey);
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
        
        private static bool CryptographicEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length)  return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];

            return diff == 0;
        }
    }
}