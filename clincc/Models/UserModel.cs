using System;
using System.Data;
using clincc.Core;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج المستخدم / الموظف / الطبيب (جدول dbo.Users) مع دوال المصادقة والاستعلام
    /// </summary>
    public class UserModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string JobTitle { get; set; }
        public int? ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;

        /// <summary>التحقق من تسجيل الدخول وتعبئة جلسة المستخدم الحالية</summary>
        public static bool ValidateCredentials(string username, string password)
        {
            string hash = SecurityHelper.HashPassword(password);
            const string sql = @"
                SELECT TOP 1
                    u.UserId, u.FullName, u.Username, u.Role, u.JobTitle,
                    u.ClinicId, ISNULL(c.ClinicName, N'الإدارة العامة') AS ClinicName
                FROM dbo.Users u
                LEFT JOIN dbo.Clinics c ON u.ClinicId = c.ClinicId
                WHERE u.Username = @Username
                  AND UPPER(u.PasswordHash) = UPPER(@PasswordHash)
                  AND u.IsActive = 1;";

            DataTable dt = DbHelper.ExecuteTable(
                sql,
                DbHelper.NVarChar("@Username", (username ?? string.Empty).Trim(), 80),
                DbHelper.NVarChar("@PasswordHash", hash, 128));

            if (dt.Rows.Count == 0) return false;

            DataRow r = dt.Rows[0];
            UserSession.UserId = Convert.ToInt32(r["UserId"]);
            UserSession.FullName = r["FullName"].ToString();
            UserSession.Username = r["Username"].ToString();
            UserSession.Role = r["Role"].ToString();
            UserSession.JobTitle = r["JobTitle"] == DBNull.Value ? string.Empty : r["JobTitle"].ToString();
            UserSession.ClinicId = r["ClinicId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["ClinicId"]);
            UserSession.ClinicName = r["ClinicName"].ToString();
            return true;
        }

        public static DataTable GetAll()
        {
            const string sql = @"
                SELECT
                    u.UserId,
                    u.FullName,
                    u.Username,
                    u.Role,
                    ISNULL(u.JobTitle, N'-') AS JobTitle,
                    ISNULL(c.ClinicName, N'-') AS ClinicName,
                    ISNULL(u.Phone, N'-') AS Phone,
                    ISNULL(u.Email, N'-') AS Email,
                    u.HireDate,
                    CASE WHEN u.IsActive = 1 THEN N'نشط' ELSE N'غير نشط' END AS StatusText
                FROM dbo.Users u
                LEFT JOIN dbo.Clinics c ON u.ClinicId = c.ClinicId
                ORDER BY u.UserId DESC;";
            return DbHelper.ExecuteTable(sql);
        }

        public static DataTable GetEmployeesLookup()
        {
            const string sql = @"
                SELECT UserId, FullName + N' (' + Role + N')' AS DisplayName
                FROM dbo.Users
                WHERE IsActive = 1
                ORDER BY FullName;";
            return DbHelper.ExecuteTable(sql);
        }

        public static DataTable GetDoctorsLookup(int? clinicId = null)
        {
            string sql = @"
                SELECT UserId, FullName, ClinicId
                FROM dbo.Users
                WHERE Role = N'طبيب' AND IsActive = 1";
            if (clinicId.HasValue)
            {
                sql += " AND ClinicId = @ClinicId";
                return DbHelper.ExecuteTable(sql + " ORDER BY FullName;", DbHelper.Param("@ClinicId", clinicId.Value));
            }
            return DbHelper.ExecuteTable(sql + " ORDER BY FullName;");
        }

        public static DataTable GetDoctorPerformanceReport(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT
                    u.FullName AS DoctorName,
                    ISNULL(c.ClinicName, N'-') AS ClinicName,
                    COUNT(DISTINCT a.AppointmentId) AS TotalAppointments,
                    SUM(CASE WHEN a.Status = N'مكتمل' THEN 1 ELSE 0 END) AS CompletedAppointments,
                    (SELECT COUNT(*) FROM dbo.LabRequests lr WHERE lr.DoctorId = u.UserId AND CAST(lr.SentAt AS DATE) BETWEEN @From AND @To) AS LabRequests
                FROM dbo.Users u
                LEFT JOIN dbo.Clinics c ON u.ClinicId = c.ClinicId
                LEFT JOIN dbo.Appointments a
                    ON u.UserId = a.DoctorId
                    AND a.AppointmentDate BETWEEN @From AND @To
                WHERE u.Role = N'طبيب'
                GROUP BY u.UserId, u.FullName, c.ClinicName
                ORDER BY TotalAppointments DESC, u.FullName;";
            return DbHelper.ExecuteTable(
                sql,
                DbHelper.Param("@From", fromDate.Date),
                DbHelper.Param("@To", toDate.Date));
        }

        public static bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username;",
                DbHelper.NVarChar("@Username", (username ?? string.Empty).Trim(), 80));
            return Convert.ToInt32(count) > 0;
        }

        public int Create()
        {
            string hash = SecurityHelper.HashPassword(Password);
            const string sql = @"
                INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role, JobTitle, ClinicId, Phone, Email)
                OUTPUT INSERTED.UserId
                VALUES (@FullName, @Username, @PasswordHash, @Role, @JobTitle, @ClinicId, @Phone, @Email);";
            object result = DbHelper.ExecuteScalar(
                sql,
                DbHelper.NVarChar("@FullName", (FullName ?? string.Empty).Trim(), 150),
                DbHelper.NVarChar("@Username", (Username ?? string.Empty).Trim(), 80),
                DbHelper.NVarChar("@PasswordHash", hash, 128),
                DbHelper.NVarChar("@Role", (Role ?? string.Empty).Trim(), 30),
                DbHelper.NVarChar("@JobTitle", (JobTitle ?? string.Empty).Trim(), 100),
                DbHelper.Param("@ClinicId", ClinicId.HasValue ? (object)ClinicId.Value : DBNull.Value),
                DbHelper.NVarChar("@Phone", (Phone ?? string.Empty).Trim(), 30),
                DbHelper.NVarChar("@Email", (Email ?? string.Empty).Trim(), 150));
            UserId = Convert.ToInt32(result);
            return UserId;
        }
    }
}
