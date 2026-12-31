using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using clincc.Core;

namespace clincc.Models
{
    /// <summary>
    /// نموذج المستخدم / الموظف / الطبيب (جدول dbo.Users) — يتصل مباشرةً بقاعدة البيانات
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

        public static DataTable GetAll()
        {
            const string sql = @"
                SELECT
                    u.UserId, u.FullName, u.Username, u.Role,
                    ISNULL(u.JobTitle, N'-') AS JobTitle,
                    ISNULL(c.ClinicName, N'-') AS ClinicName,
                    ISNULL(u.Phone, N'-') AS Phone,
                    ISNULL(u.Email, N'-') AS Email,
                    u.HireDate,
                    CASE WHEN u.IsActive = 1 THEN N'نشط' ELSE N'غير نشط' END AS StatusText
                FROM dbo.Users u
                LEFT JOIN dbo.Clinics c ON u.ClinicId = c.ClinicId
                ORDER BY u.UserId DESC;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            return dt;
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

        public static bool UsernameExists(string username)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username;", conn))
            {
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 80).Value = (username ?? string.Empty).Trim();
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Create()
        {
            string hash = SecurityHelper.HashPassword(Password);
            const string sql = @"
                INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role, JobTitle, ClinicId, Phone, Email)
                OUTPUT INSERTED.UserId
                VALUES (@FullName, @Username, @PasswordHash, @Role, @JobTitle, @ClinicId, @Phone, @Email);";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = (FullName ?? string.Empty).Trim();
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 80).Value = (Username ?? string.Empty).Trim();
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 128).Value = hash;
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 30).Value = (Role ?? string.Empty).Trim();
                cmd.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100).Value = (JobTitle ?? string.Empty).Trim();
                cmd.Parameters.AddWithValue("@ClinicId", ClinicId.HasValue ? (object)ClinicId.Value : DBNull.Value);
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = (Phone ?? string.Empty).Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (Email ?? string.Empty).Trim();
                conn.Open();
                UserId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return UserId;
        }
    }
}
