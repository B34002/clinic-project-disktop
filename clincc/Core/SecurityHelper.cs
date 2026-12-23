using System;
using System.Security.Cryptography;
using System.Text;

namespace clincc.Core
{
    /// <summary>
    /// أداة تشفير كلمات المرور باستخدام خوارزمية SHA-256
    /// لضمان تطابق التجزئة مع دالة HASHBYTES('SHA2_256', ...) داخل SQL Server
    /// </summary>
    public static class SecurityHelper
    {
        /// <summary>
        /// تحويل النص الصريح إلى قيمة تجزئة SHA-256 بصيغة Hex بأحرف كبيرة
        /// </summary>
        public static string HashPassword(string plainText)
        {
            if (plainText == null) plainText = string.Empty;
            using (var sha = SHA256.Create())
            {
                // تحويل كلمة المرور إلى بايتات UTF-8 ثم حساب التجزئة
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}
