using System;
using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج بند الفحص المخبري ونتيجته (جدول dbo.LabRequestItems)
    /// </summary>
    public class LabRequestItemModel
    {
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
            DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@RequestId", RequestId),
                DbHelper.Param("@TestId", TestId > 0 ? (object)TestId : DBNull.Value),
                DbHelper.NVarChar("@TestCode", TestCode, 30),
                DbHelper.NVarChar("@TestName", TestName, 150),
                DbHelper.NVarChar("@NormalRange", NormalRange ?? string.Empty, 120),
                DbHelper.NVarChar("@Unit", Unit ?? string.Empty, 40));
        }

        public static DataTable GetByRequestId(int requestId)
        {
            const string sql = @"
                SELECT
                    TestCode,
                    TestName,
                    ISNULL(ResultValue, N'بانتظار النتيجة') AS ResultValue,
                    ISNULL(Unit, N'-') AS Unit,
                    ISNULL(NormalRange, N'-') AS NormalRange,
                    ResultStatus,
                    ISNULL(ResultNotes, N'-') AS ResultNotes
                FROM dbo.LabRequestItems
                WHERE RequestId = @RequestId
                ORDER BY ItemId;";
            return DbHelper.ExecuteTable(sql, DbHelper.Param("@RequestId", requestId));
        }

        public static void ApplyResult(int requestId, string testCode, string testName,
            string value, string unit, string normalRange, string resultStatus, string notes)
        {
            string normalized = NormalizeStatus(resultStatus);
            int affected = DbHelper.ExecuteNonQuery(@"
                UPDATE dbo.LabRequestItems
                SET ResultValue = @Value,
                    Unit = COALESCE(NULLIF(@Unit, N''), Unit),
                    NormalRange = COALESCE(NULLIF(@NormalRange, N''), NormalRange),
                    ResultStatus = @Status,
                    ResultNotes = @Notes
                WHERE RequestId = @RequestId AND TestCode = @TestCode;",
                DbHelper.NVarChar("@Value", value, 200),
                DbHelper.NVarChar("@Unit", unit, 40),
                DbHelper.NVarChar("@NormalRange", normalRange, 120),
                DbHelper.NVarChar("@Status", normalized, 30),
                DbHelper.NVarChar("@Notes", notes, 500),
                DbHelper.Param("@RequestId", requestId),
                DbHelper.NVarChar("@TestCode", testCode, 30));

            if (affected == 0 && !string.IsNullOrWhiteSpace(testName))
            {
                DbHelper.ExecuteNonQuery(@"
                    INSERT INTO dbo.LabRequestItems (RequestId, TestCode, TestName, ResultValue, Unit, NormalRange, ResultStatus, ResultNotes)
                    VALUES (@RequestId, @TestCode, @TestName, @Value, @Unit, @NormalRange, @Status, @Notes);",
                    DbHelper.Param("@RequestId", requestId),
                    DbHelper.NVarChar("@TestCode", testCode, 30),
                    DbHelper.NVarChar("@TestName", testName, 150),
                    DbHelper.NVarChar("@Value", value, 200),
                    DbHelper.NVarChar("@Unit", unit, 40),
                    DbHelper.NVarChar("@NormalRange", normalRange, 120),
                    DbHelper.NVarChar("@Status", normalized, 30),
                    DbHelper.NVarChar("@Notes", notes, 500));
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
