using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using clincc.ORM;

namespace clincc.Models
{
    /// <summary>
    /// نموذج العيادة (جدول dbo.Clinics) — يستخدم الخيار (أ): Custom Mini-ORM (ClinicOrmContext)
    /// </summary>
    [OrmTable("Clinics")]
    public class ClinicModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        [OrmKey]
        public int ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string Specialization { get; set; }
        public string RoomNumber { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; } = true;

        // خصائص عرض محسوبة (لا تُدرج في SQL INSERT)
        [OrmIgnore]
        public int DoctorsCount { get; set; }

        [OrmIgnore]
        public string StatusText => IsActive ? "نشطة" : "متوقفة";

        /// <summary>جلب العيادات كقائمة كائنات List&lt;ClinicModel&gt; باستخدام Custom ORM + حساب عدد الأطباء بـ LINQ</summary>
        public static List<ClinicModel> GetAllEntities()
        {
            List<ClinicModel> clinics = ClinicOrmContext.GetAll<ClinicModel>("ClinicId DESC");

            // حساب عدد الأطباء النشطين لكل عيادة عبر استعلام خفيف + LINQ
            var doctorCounts = new Dictionary<int, int>();
            const string sql = "SELECT ClinicId, COUNT(*) AS Cnt FROM dbo.Users WHERE Role = N'طبيب' AND IsActive = 1 AND ClinicId IS NOT NULL GROUP BY ClinicId;";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        doctorCounts[Convert.ToInt32(reader["ClinicId"])] = Convert.ToInt32(reader["Cnt"]);
                    }
                }
            }

            foreach (var c in clinics)
            {
                c.DoctorsCount = doctorCounts.ContainsKey(c.ClinicId) ? doctorCounts[c.ClinicId] : 0;
            }
            return clinics;
        }

        /// <summary>إضافة عيادة جديدة عبر Custom ORM (Reflection + Parameterized NVARCHAR)</summary>
        public int Create()
        {
            IsActive = true;
            ClinicId = ClinicOrmContext.Insert(this);
            return ClinicId;
        }

        // ---- دوال مساعدة تبقى لبقية واجهات الاستقبال والتقارير ----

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
