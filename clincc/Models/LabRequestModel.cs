using System;
using System.Collections.Generic;
using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج طلب الفحص المخبري المرسل للمختبر الخارجي (جدول dbo.LabRequests)
    /// </summary>
    public class LabRequestModel
    {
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
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.LabRequests WHERE RequestCode LIKE @Prefix;",
                DbHelper.NVarChar("@Prefix", prefix + "%", 50));
            int next = Convert.ToInt32(count) + 1;
            return prefix + next.ToString("0000");
        }

        public int CreateWithItems(List<LabRequestItemModel> items)
        {
            const string insertHeader = @"
                INSERT INTO dbo.LabRequests (RequestCode, AppointmentId, PatientId, DoctorId, Status, Notes, RequestFilePath)
                OUTPUT INSERTED.RequestId
                VALUES (@RequestCode, @AppointmentId, @PatientId, @DoctorId, N'مرسل للمختبر', @Notes, @RequestFilePath);";
            RequestId = Convert.ToInt32(DbHelper.ExecuteScalar(
                insertHeader,
                DbHelper.NVarChar("@RequestCode", RequestCode, 40),
                DbHelper.Param("@AppointmentId", AppointmentId),
                DbHelper.Param("@PatientId", PatientId),
                DbHelper.Param("@DoctorId", DoctorId),
                DbHelper.NVarChar("@Notes", (Notes ?? string.Empty).Trim(), 500),
                DbHelper.NVarChar("@RequestFilePath", RequestFilePath, 400)));

            foreach (var item in items)
            {
                item.RequestId = RequestId;
                item.InsertPending();
            }

            return RequestId;
        }

        public static DataTable GetByDoctor(int doctorId, string statusFilter = null)
        {
            string filterSql = !string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "الكل"
                ? "AND lr.Status = @Status"
                : string.Empty;

            string sql = $@"
                SELECT
                    lr.RequestId,
                    lr.RequestCode,
                    p.FullName AS PatientName,
                    lr.Status,
                    lr.SentAt,
                    lr.ResultReceivedAt,
                    (SELECT COUNT(*) FROM dbo.LabRequestItems i WHERE i.RequestId = lr.RequestId) AS TestsCount,
                    ISNULL(lr.Notes, N'-') AS Notes
                FROM dbo.LabRequests lr
                INNER JOIN dbo.Patients p ON lr.PatientId = p.PatientId
                WHERE lr.DoctorId = @DoctorId {filterSql}
                ORDER BY lr.RequestId DESC;";

            if (!string.IsNullOrEmpty(filterSql))
            {
                return DbHelper.ExecuteTable(
                    sql,
                    DbHelper.Param("@DoctorId", doctorId),
                    DbHelper.NVarChar("@Status", statusFilter, 30));
            }
            return DbHelper.ExecuteTable(sql, DbHelper.Param("@DoctorId", doctorId));
        }

        public static int? GetIdByCode(string requestCode)
        {
            object res = DbHelper.ExecuteScalar(
                "SELECT RequestId FROM dbo.LabRequests WHERE RequestCode = @Code;",
                DbHelper.NVarChar("@Code", (requestCode ?? string.Empty).Trim(), 40));
            return res == null || res == DBNull.Value ? (int?)null : Convert.ToInt32(res);
        }

        public static void MarkCompleted(int requestId, DateTime completedAt, string resultFilePath)
        {
            DbHelper.ExecuteNonQuery(@"
                UPDATE dbo.LabRequests
                SET Status = N'مكتمل',
                    ResultReceivedAt = @CompletedAt,
                    ResultFilePath = @ResultFilePath
                WHERE RequestId = @RequestId;",
                DbHelper.Param("@CompletedAt", completedAt),
                DbHelper.NVarChar("@ResultFilePath", resultFilePath, 400),
                DbHelper.Param("@RequestId", requestId));
        }
    }
}
