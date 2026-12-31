using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج الموعد الطبي (جدول dbo.Appointments) — يتصل مباشرةً بقاعدة البيانات
    /// </summary>
    public class AppointmentModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int ClinicId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string VisitType { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }

        public static DataRow GetReceptionSummary()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE AppointmentDate = CAST(SYSDATETIME() AS DATE)) AS TodayTotal,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE AppointmentDate = CAST(SYSDATETIME() AS DATE) AND Status = N'منتظر') AS WaitingCount,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE AppointmentDate = CAST(SYSDATETIME() AS DATE) AND Status = N'مكتمل') AS CompletedCount,
                    (SELECT COUNT(*) FROM dbo.Patients) AS TotalPatients;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            return dt.Rows[0];
        }

        public static DataRow GetDoctorSummary(int doctorId)
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorId = @DocId AND AppointmentDate = CAST(SYSDATETIME() AS DATE) AND Status = N'مكتمل') AS CompletedCount,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorId = @DocId AND AppointmentDate = CAST(SYSDATETIME() AS DATE) AND Status IN (N'منتظر', N'قيد الفحص')) AS WaitingCount,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorId = @DocId AND AppointmentDate = CAST(SYSDATETIME() AS DATE)) AS TodayTotal,
                    (SELECT COUNT(*) FROM dbo.LabRequests WHERE DoctorId = @DocId AND Status = N'مرسل للمختبر') AS PendingLabCount;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DocId", doctorId);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt.Rows[0];
        }

        public static DataTable GetStatusSummary(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT Status, COUNT(*) AS TotalCount
                FROM dbo.Appointments
                WHERE AppointmentDate BETWEEN @From AND @To
                GROUP BY Status
                ORDER BY TotalCount DESC;";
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

        public static DataTable GetList(DateTime? date = null, int? doctorId = null, int? clinicId = null,
            string status = null, string search = null)
        {
            var conditions = new List<string>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                if (date.HasValue)
                {
                    conditions.Add("a.AppointmentDate = @Date");
                    cmd.Parameters.AddWithValue("@Date", date.Value.Date);
                }
                if (doctorId.HasValue)
                {
                    conditions.Add("a.DoctorId = @DoctorId");
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId.Value);
                }
                if (clinicId.HasValue)
                {
                    conditions.Add("a.ClinicId = @ClinicId");
                    cmd.Parameters.AddWithValue("@ClinicId", clinicId.Value);
                }
                if (!string.IsNullOrWhiteSpace(status) && status != "الكل")
                {
                    conditions.Add("a.Status = @Status");
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                }
                if (!string.IsNullOrWhiteSpace(search))
                {
                    conditions.Add("(p.FullName LIKE @Search OR p.Phone LIKE @Search OR u.FullName LIKE @Search)");
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 160).Value = "%" + search.Trim() + "%";
                }

                string where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
                cmd.CommandText = $@"
                    SELECT
                        a.AppointmentId, a.PatientId, a.DoctorId, a.AppointmentDate, a.AppointmentTime,
                        p.FullName AS PatientName, p.Phone AS PatientPhone,
                        u.FullName AS DoctorName, c.ClinicName, a.VisitType,
                        ISNULL(a.Reason, N'-') AS Reason, a.Status
                    FROM dbo.Appointments a
                    INNER JOIN dbo.Patients p ON a.PatientId = p.PatientId
                    INNER JOIN dbo.Users u ON a.DoctorId = u.UserId
                    INNER JOIN dbo.Clinics c ON a.ClinicId = c.ClinicId
                    {where}
                    ORDER BY a.AppointmentDate DESC, a.AppointmentTime ASC;";

                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        public static DataRow GetDetails(int appointmentId)
        {
            const string sql = @"
                SELECT
                    a.AppointmentId, a.PatientId, a.DoctorId, a.ClinicId, a.AppointmentDate, a.AppointmentTime,
                    a.VisitType, ISNULL(a.Reason, N'لا يوجد') AS Reason, ISNULL(a.Notes, N'لا يوجد') AS Notes, a.Status,
                    p.FullName AS PatientName, p.Gender, p.BirthDate, p.Phone,
                    ISNULL(p.Email, N'غير مسجل') AS Email, ISNULL(p.Address, N'غير مسجل') AS Address,
                    u.FullName AS DoctorName, c.ClinicName
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientId = p.PatientId
                INNER JOIN dbo.Users u ON a.DoctorId = u.UserId
                INNER JOIN dbo.Clinics c ON a.ClinicId = c.ClinicId
                WHERE a.AppointmentId = @AppointmentId;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool HasConflict(int doctorId, DateTime date, string time)
        {
            const string sql = @"
                SELECT COUNT(*) FROM dbo.Appointments
                WHERE DoctorId = @DoctorId AND AppointmentDate = @Date AND AppointmentTime = @Time AND Status <> N'ملغي';";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                cmd.Parameters.AddWithValue("@Date", date.Date);
                cmd.Parameters.Add("@Time", SqlDbType.NVarChar, 10).Value = (time ?? string.Empty).Trim();
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Create()
        {
            const string sql = @"
                INSERT INTO dbo.Appointments
                    (PatientId, DoctorId, ClinicId, AppointmentDate, AppointmentTime, VisitType, Reason, Notes, Status, CreatedBy)
                OUTPUT INSERTED.AppointmentId
                VALUES
                    (@PatientId, @DoctorId, @ClinicId, @Date, @Time, @VisitType, @Reason, @Notes, N'منتظر', @CreatedBy);";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PatientId", PatientId);
                cmd.Parameters.AddWithValue("@DoctorId", DoctorId);
                cmd.Parameters.AddWithValue("@ClinicId", ClinicId);
                cmd.Parameters.AddWithValue("@Date", AppointmentDate.Date);
                cmd.Parameters.Add("@Time", SqlDbType.NVarChar, 10).Value = (AppointmentTime ?? string.Empty).Trim();
                cmd.Parameters.Add("@VisitType", SqlDbType.NVarChar, 50).Value = VisitType ?? "كشف عام";
                cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 250).Value = (Reason ?? string.Empty).Trim();
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = (Notes ?? string.Empty).Trim();
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                conn.Open();
                AppointmentId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return AppointmentId;
        }

        public static void UpdateStatus(int appointmentId, string newStatus)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("UPDATE dbo.Appointments SET Status = @Status WHERE AppointmentId = @Id;", conn))
            {
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = newStatus;
                cmd.Parameters.AddWithValue("@Id", appointmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
