using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج العيادة (جدول dbo.Clinics) — يتصل مباشرةً بقاعدة البيانات وينفذ استعلاماته
    /// </summary>
    public class ClinicModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string Specialization { get; set; }
        public string RoomNumber { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; } = true;

        public static DataTable GetAll()
        {
            const string sql = @"
                SELECT
                    c.ClinicId,
                    c.ClinicName,
                    c.Specialization,
                    ISNULL(c.RoomNumber, N'-') AS RoomNumber,
                    ISNULL(c.Phone, N'-') AS Phone,
                    CASE WHEN c.IsActive = 1 THEN N'نشطة' ELSE N'متوقفة' END AS StatusText,
                    (SELECT COUNT(*) FROM dbo.Users u WHERE u.ClinicId = c.ClinicId AND u.Role = N'طبيب' AND u.IsActive = 1) AS DoctorsCount
                FROM dbo.Clinics c
                ORDER BY c.ClinicId DESC;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetActiveLookup()
        {
            const string sql = "SELECT ClinicId, ClinicName FROM dbo.Clinics WHERE IsActive = 1 ORDER BY ClinicName;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public int Create()
        {
            const string sql = @"
                INSERT INTO dbo.Clinics (ClinicName, Specialization, RoomNumber, Phone)
                OUTPUT INSERTED.ClinicId
                VALUES (@Name, @Spec, @Room, @Phone);";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = (ClinicName ?? string.Empty).Trim();
                cmd.Parameters.Add("@Spec", SqlDbType.NVarChar, 150).Value = (Specialization ?? string.Empty).Trim();
                cmd.Parameters.Add("@Room", SqlDbType.NVarChar, 30).Value = (RoomNumber ?? string.Empty).Trim();
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = (Phone ?? string.Empty).Trim();
                conn.Open();
                ClinicId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return ClinicId;
        }

        public static DataRow GetDashboardSummary(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Patients) AS TotalPatients,
                    (SELECT COUNT(*) FROM dbo.Clinics WHERE IsActive = 1) AS TotalClinics,
                    (SELECT COUNT(*) FROM dbo.Users WHERE IsActive = 1) AS TotalEmployees,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE AppointmentDate BETWEEN @From AND @To) AS PeriodAppointments,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE AppointmentDate BETWEEN @From AND @To AND Status = N'مكتمل') AS CompletedAppointments,
                    (SELECT COUNT(*) FROM dbo.LabRequests WHERE CAST(SentAt AS DATE) BETWEEN @From AND @To) AS LabRequestsCount,
                    (SELECT COUNT(*) FROM dbo.LeaveRequests) AS LeaveRequestsCount;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@From", fromDate.Date);
                cmd.Parameters.AddWithValue("@To", toDate.Date);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt.Rows[0];
        }

        public static DataTable GetAppointmentsReport(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT
                    c.ClinicName,
                    COUNT(a.AppointmentId) AS TotalAppointments,
                    SUM(CASE WHEN a.Status = N'منتظر' THEN 1 ELSE 0 END) AS WaitingCount,
                    SUM(CASE WHEN a.Status = N'قيد الفحص' THEN 1 ELSE 0 END) AS InProgressCount,
                    SUM(CASE WHEN a.Status = N'مكتمل' THEN 1 ELSE 0 END) AS CompletedCount,
                    SUM(CASE WHEN a.Status = N'ملغي' THEN 1 ELSE 0 END) AS CancelledCount
                FROM dbo.Clinics c
                LEFT JOIN dbo.Appointments a
                    ON c.ClinicId = a.ClinicId
                    AND a.AppointmentDate BETWEEN @From AND @To
                GROUP BY c.ClinicName
                ORDER BY TotalAppointments DESC, c.ClinicName;";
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
