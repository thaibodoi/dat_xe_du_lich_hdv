using Newtonsoft.Json;
using System;
using System.Security.Cryptography;
using System.Text;

namespace QLSV01API.Infrastructure
{
    public class TokenPayload
    {
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public long ExpireUtcTicks { get; set; }
    }

    /// <summary>
    /// Hỗ trợ băm mật khẩu SHA-256 và tạo/kiểm tra Token ký bằng HMAC-SHA256.
    /// </summary>
    public static class TokenHelper
    {
        private static readonly string SecretKey = "ThueXeDuLich_HDV_SecretKey_2026!@#";

        public static string HashPassword(string rawPassword)
        {
            if (string.IsNullOrEmpty(rawPassword)) return string.Empty;
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawPassword));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }

        public static string CreateToken(string tenDangNhap, string hoTen, string vaiTro)
        {
            var payload = new TokenPayload
            {
                TenDangNhap = tenDangNhap,
                HoTen = hoTen,
                VaiTro = vaiTro,
                ExpireUtcTicks = DateTime.UtcNow.AddHours(24).Ticks
            };
            string json = JsonConvert.SerializeObject(payload);
            string base64Payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            string signature = ComputeHmac(base64Payload);
            return base64Payload + "." + signature;
        }

        public static TokenPayload ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            string[] parts = token.Split('.');
            if (parts.Length != 2) return null;

            string expectedSig = ComputeHmac(parts[0]);
            if (!string.Equals(parts[1], expectedSig, StringComparison.Ordinal))
            {
                return null;
            }

            try
            {
                byte[] bytes = Convert.FromBase64String(parts[0]);
                string json = Encoding.UTF8.GetString(bytes);
                var payload = JsonConvert.DeserializeObject<TokenPayload>(json);
                if (payload == null || payload.ExpireUtcTicks < DateTime.UtcNow.Ticks)
                {
                    return null;
                }
                return payload;
            }
            catch
            {
                return null;
            }
        }

        private static string ComputeHmac(string data)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
