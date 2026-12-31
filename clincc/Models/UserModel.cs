using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using clincc.Core;
using clincc.ORM;

namespace clincc.Models
{
    /// <summary>
    /// نموذج المستخدم / الموظف / الطبيب (جدول dbo.Users)
    /// يستخدم الخيار (ب): Entity Framework 6 (EF6) في عمليات الموارد البشرية
    /// </summary>
    public class UserModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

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
        public string StatusText => IsActive ? "نشط" : "غير نشط";

        /// <summary>جلب جميع الموظفين باستخدام Entity Framework 6 + LINQ Include</summary>
        public static List<UserModel> GetAllEntities()
        {
            using (var db = new ClinicEfContext())
            {
                return db.Users
                    .Include(u => u.Clinic)
                    .OrderByDescending(u => u.UserId)
                    .ToList()
                    .Select(u => new UserModel
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Username = u.Username,
                        Role = u.Role,
                        JobTitle = string.IsNullOrWhiteSpace(u.JobTitle) ? "-" : u.JobTitle,
                        ClinicId = u.ClinicId,
                        ClinicName = u.Clinic != null ? u.Clinic.ClinicName : "-",
                        Phone = string.IsNullOrWhiteSpace(u.Phone) ? "-" : u.Phone,
                        Email = string.IsNullOrWhiteSpace(u.Email) ? "-" : u.Email,
                        HireDate = u.HireDate,
                        IsActive = u.IsActive
                    })
                    .ToList();
            }
        }

        /// <summary>التحقق من وجود اسم المستخدم باستخدام Entity Framework 6 LINQ</summary>
        public static bool UsernameExists(string username)
        {
            string normalized = (username ?? string.Empty).Trim();
            using (var db = new ClinicEfContext())
            {
                return db.Users.Any(u => u.Username == normalized);
            }
        }

        /// <summary>إضافة موظف/طبيب جديد باستخدام Entity Framework 6 (Add + SaveChanges)</summary>
        public int Create()
        {
            string hash = SecurityHelper.HashPassword(Password);
            using (var db = new ClinicEfContext())
            {
                var entity = new UserEntity
                {
                    FullName = (FullName ?? string.Empty).Trim(),
                    Username = (Username ?? string.Empty).Trim(),
                    PasswordHash = hash,
                    Role = (Role ?? string.Empty).Trim(),
                    JobTitle = (JobTitle ?? string.Empty).Trim(),
                    ClinicId = ClinicId,
                    Phone = (Phone ?? string.Empty).Trim(),
                    Email = (Email ?? string.Empty).Trim(),
                    HireDate = DateTime.Today,
                    IsActive = true
                };

                db.Users.Add(entity);
                db.SaveChanges();
                UserId = entity.UserId;
                return UserId;
            }
        }

        // ---- دوال مساعدة تبقى لبقية واجهات الدخول والتقارير والاستقبال ----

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

            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 80).Value = (username ?? string.Empty).Trim();
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 128).Value = hash;
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }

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

        public static DataTable GetEmployeesLookup()
        {
            const string sql = "SELECT UserId, FullName + N' (' + Role + N')' AS DisplayName FROM dbo.Users WHERE IsActive = 1 ORDER BY FullName;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            return dt;
        }

        public static DataTable GetDoctorsLookup(int? clinicId = null)
        {
            string sql = "SELECT UserId, FullName, ClinicId FROM dbo.Users WHERE Role = N'طبيب' AND IsActive = 1";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(clinicId.HasValue ? sql + " AND ClinicId = @ClinicId ORDER BY FullName;" : sql + " ORDER BY FullName;", conn))
            {
                if (clinicId.HasValue) cmd.Parameters.AddWithValue("@ClinicId", clinicId.Value);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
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
                LEFT JOIN dbo.Appointments a ON u.UserId = a.DoctorId AND a.AppointmentDate BETWEEN @From AND @To
                WHERE u.Role = N'طبيب'
                GROUP BY u.UserId, u.FullName, c.ClinicName
                ORDER BY TotalAppointments DESC, u.FullName;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@From", fromDate.Date);
                cmd.Parameters.AddWithValue("@To", toDate.Date);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }
    }
}
