using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج طلب الإجازة للموظف (جدول dbo.LeaveRequests) — يتصل مباشرةً بقاعدة البيانات
    /// </summary>
    public class LeaveRequestModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysCount { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }

        public static DataTable GetAll()
        {
            const string sql = @"
                SELECT
                    l.LeaveId, u.FullName AS EmployeeName, u.Role, l.LeaveType,
                    l.StartDate, l.EndDate, l.DaysCount,
                    ISNULL(l.Reason, N'-') AS Reason, l.Status, l.CreatedAt
                FROM dbo.LeaveRequests l
                INNER JOIN dbo.Users u ON l.EmployeeId = u.UserId
                ORDER BY l.LeaveId DESC;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            return dt;
        }

        public static int CalculateDays(DateTime startDate, DateTime endDate)
        {
            return Math.Max(1, (endDate.Date - startDate.Date).Days + 1);
        }

        public int Create()
        {
            DaysCount = CalculateDays(StartDate, EndDate);
            const string sql = @"
                INSERT INTO dbo.LeaveRequests (EmployeeId, LeaveType, StartDate, EndDate, DaysCount, Reason, Status)
                OUTPUT INSERTED.LeaveId
                VALUES (@EmployeeId, @LeaveType, @StartDate, @EndDate, @DaysCount, @Reason, N'مسجل');";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.Add("@LeaveType", SqlDbType.NVarChar, 50).Value = LeaveType ?? "سنوية";
                cmd.Parameters.AddWithValue("@StartDate", StartDate.Date);
                cmd.Parameters.AddWithValue("@EndDate", EndDate.Date);
                cmd.Parameters.AddWithValue("@DaysCount", DaysCount);
                cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = (Reason ?? string.Empty).Trim();
                conn.Open();
                LeaveId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return LeaveId;
        }
    }
}
