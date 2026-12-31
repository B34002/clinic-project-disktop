using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج بند الفحص المخبري ونتيجته (جدول dbo.LabRequestItems)
    /// </summary>
    public class LabRequestItemModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int ItemId { get; set; }
        public int RequestId { get; set; }
        public int TestId { get; set; }
        public string TestCode { get; set; }
        public string TestName { get; set; }
        public string ResultValue { get; set; }
        public string Unit { get; set; }
        public string NormalRange { get; set; }
        public string ResultStatus { get; set; }
        public string ResultNotes { get; set; }

        public void InsertPending()
        {
            const string sql = @"
                INSERT INTO dbo.LabRequestItems (RequestId, TestId, TestCode, TestName, NormalRange, Unit, ResultStatus)
                VALUES (@RequestId, @TestId, @TestCode, @TestName, @NormalRange, @Unit, N'قيد الانتظار');";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@TestId", TestId > 0 ? (object)TestId : DBNull.Value);
                cmd.Parameters.Add("@TestCode", SqlDbType.NVarChar, 30).Value = TestCode ?? string.Empty;
                cmd.Parameters.Add("@TestName", SqlDbType.NVarChar, 150).Value = TestName ?? string.Empty;
                cmd.Parameters.Add("@NormalRange", SqlDbType.NVarChar, 120).Value = NormalRange ?? string.Empty;
                cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 40).Value = Unit ?? string.Empty;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetByRequestId(int requestId)
        {
            const string sql = @"
                SELECT
                    TestCode, TestName,
                    ISNULL(ResultValue, N'بانتظار النتيجة') AS ResultValue,
                    ISNULL(Unit, N'-') AS Unit,
                    ISNULL(NormalRange, N'-') AS NormalRange,
                    ResultStatus,
                    ISNULL(ResultNotes, N'-') AS ResultNotes
                FROM dbo.LabRequestItems
                WHERE RequestId = @RequestId
                ORDER BY ItemId;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@RequestId", requestId);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }

        public static void ApplyResult(int requestId, string testCode, string testName,
            string value, string unit, string normalRange, string resultStatus, string notes)
        {
            string normalized = NormalizeStatus(resultStatus);
            using (var conn = new SqlConnection(ConnStr))
            {
                conn.Open();
                int affected;
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.LabRequestItems
                    SET ResultValue = @Value,
                        Unit = COALESCE(NULLIF(@Unit, N''), Unit),
                        NormalRange = COALESCE(NULLIF(@NormalRange, N''), NormalRange),
                        ResultStatus = @Status,
                        ResultNotes = @Notes
                    WHERE RequestId = @RequestId AND TestCode = @TestCode;", conn))
                {
                    cmd.Parameters.Add("@Value", SqlDbType.NVarChar, 200).Value = value ?? string.Empty;
                    cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 40).Value = unit ?? string.Empty;
                    cmd.Parameters.Add("@NormalRange", SqlDbType.NVarChar, 120).Value = normalRange ?? string.Empty;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = normalized;
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = notes ?? string.Empty;
                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    cmd.Parameters.Add("@TestCode", SqlDbType.NVarChar, 30).Value = testCode ?? string.Empty;
                    affected = cmd.ExecuteNonQuery();
                }

                if (affected == 0 && !string.IsNullOrWhiteSpace(testName))
                {
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO dbo.LabRequestItems (RequestId, TestCode, TestName, ResultValue, Unit, NormalRange, ResultStatus, ResultNotes)
                        VALUES (@RequestId, @TestCode, @TestName, @Value, @Unit, @NormalRange, @Status, @Notes);", conn))
                    {
                        cmd.Parameters.AddWithValue("@RequestId", requestId);
                        cmd.Parameters.Add("@TestCode", SqlDbType.NVarChar, 30).Value = testCode ?? string.Empty;
                        cmd.Parameters.Add("@TestName", SqlDbType.NVarChar, 150).Value = testName;
                        cmd.Parameters.Add("@Value", SqlDbType.NVarChar, 200).Value = value ?? string.Empty;
                        cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 40).Value = unit ?? string.Empty;
                        cmd.Parameters.Add("@NormalRange", SqlDbType.NVarChar, 120).Value = normalRange ?? string.Empty;
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = normalized;
                        cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = notes ?? string.Empty;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static string NormalizeStatus(string status)
        {
            if (status == "طبيعي" || status == "مرتفع" || status == "منخفض" || status == "قيد الانتظار")
            {
                return status;
            }
            if (string.IsNullOrWhiteSpace(status)) return "طبيعي";
            string s = status.Trim().ToLowerInvariant();
            if (s == "high") return "مرتفع";
            if (s == "low") return "منخفض";
            return "طبيعي";
        }
    }
}
