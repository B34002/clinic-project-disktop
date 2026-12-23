using System;

namespace clincc.Core
{
    /// <summary>
    /// بيانات جلسة المستخدم المسجل حالياً في النظام
    /// </summary>
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }
        public static string JobTitle { get; set; }
        public static int? ClinicId { get; set; }
        public static string ClinicName { get; set; }

        public static void Clear()
        {
            UserId = 0;
            FullName = string.Empty;
            Username = string.Empty;
            Role = string.Empty;
            JobTitle = string.Empty;
            ClinicId = null;
            ClinicName = string.Empty;
        }
    }
}
