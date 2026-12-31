using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج طلب الفحص المخبري المرسل للمختبر الخارجي (جدول dbo.LabRequests)
    /// </summary>
    public class LabRequestModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int RequestId { get; set; }
        public string RequestCode { get; set; }
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public string RequestFilePath { get; set; }
        public string ResultFilePath { get; set; }

        public static string GenerateCode()
        {
            string prefix = "LAB-" + DateTime.Now.ToString("yyyyMMdd") + "-";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.LabRequests WHERE RequestCode LIKE @Prefix;", conn))
            {
                cmd.Parameters.Add("@Prefix", SqlDbType.NVarChar, 50).Value = prefix + "%";
                conn.Open();
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return prefix + next.ToString("0000");
            }
        }

        public int CreateWithItems(List<LabRequestItemModel> items)
        {
            const string insertHeader = @"
                INSERT INTO dbo.LabRequests (RequestCode, AppointmentId, PatientId, DoctorId, Status, Notes, RequestFilePath)
                OUTPUT INSERTED.RequestId
                VALUES (@RequestCode, @AppointmentId, @PatientId, @DoctorId, N'مرسل للمختبر', @Notes, @RequestFilePath);";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(insertHeader, conn))
            {
                cmd.Parameters.Add("@RequestCode", SqlDbType.NVarChar, 40).Value = RequestCode;
                cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
                cmd.Parameters.AddWithValue("@PatientId", PatientId);
                cmd.Parameters.AddWithValue("@DoctorId", DoctorId);
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = (Notes ?? string.Empty).Trim();
                cmd.Parameters.Add("@RequestFilePath", SqlDbType.NVarChar, 400).Value = (object)RequestFilePath ?? DBNull.Value;
                conn.Open();
                RequestId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var item in items)
            {
                item.RequestId = RequestId;
                item.InsertPending();
            }

            return RequestId;
        }

        public static DataTable GetByDoctor(int doctorId, string statusFilter = null)
        {
            bool hasStatus = !string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "الكل";
            string filterSql = hasStatus ? "AND lr.Status = @Status" : string.Empty;
            string sql = $@"
                SELECT
                    lr.RequestId, lr.RequestCode, p.FullName AS PatientName, lr.Status,
                    lr.SentAt, lr.ResultReceivedAt,
                    (SELECT COUNT(*) FROM dbo.LabRequestItems i WHERE i.RequestId = lr.RequestId) AS TestsCount,
                    ISNULL(lr.Notes, N'-') AS Notes
                FROM dbo.LabRequests lr
                INNER JOIN dbo.Patients p ON lr.PatientId = p.PatientId
                WHERE lr.DoctorId = @DoctorId {filterSql}
                ORDER BY lr.RequestId DESC;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                if (hasStatus) cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = statusFilter;
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }

        public static int? GetIdByCode(string requestCode)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT RequestId FROM dbo.LabRequests WHERE RequestCode = @Code;", conn))
            {
                cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 40).Value = (requestCode ?? string.Empty).Trim();
                conn.Open();
                object res = cmd.ExecuteScalar();
                return res == null || res == DBNull.Value ? (int?)null : Convert.ToInt32(res);
            }
        }

        public static void MarkCompleted(int requestId, DateTime completedAt, string resultFilePath)
        {
            const string sql = @"
                UPDATE dbo.LabRequests
                SET Status = N'مكتمل', ResultReceivedAt = @CompletedAt, ResultFilePath = @ResultFilePath
                WHERE RequestId = @RequestId;";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CompletedAt", completedAt);
                cmd.Parameters.Add("@ResultFilePath", SqlDbType.NVarChar, 400).Value = (object)resultFilePath ?? DBNull.Value;
                cmd.Parameters.AddWithValue("@RequestId", requestId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
