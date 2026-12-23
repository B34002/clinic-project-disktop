using System;
using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج طلب الإجازة للموظف (جدول dbo.LeaveRequests)
    /// </summary>
    public class LeaveRequestModel
    {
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
                    l.LeaveId,
                    u.FullName AS EmployeeName,
                    u.Role,
                    l.LeaveType,
                    l.StartDate,
                    l.EndDate,
                    l.DaysCount,
                    ISNULL(l.Reason, N'-') AS Reason,
                    l.Status,
                    l.CreatedAt
                FROM dbo.LeaveRequests l
                INNER JOIN dbo.Users u ON l.EmployeeId = u.UserId
                ORDER BY l.LeaveId DESC;";
            return DbHelper.ExecuteTable(sql);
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
            object result = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@EmployeeId", EmployeeId),
                DbHelper.NVarChar("@LeaveType", LeaveType ?? "سنوية", 50),
                DbHelper.Param("@StartDate", StartDate.Date),
                DbHelper.Param("@EndDate", EndDate.Date),
                DbHelper.Param("@DaysCount", DaysCount),
                DbHelper.NVarChar("@Reason", (Reason ?? string.Empty).Trim(), 500));
            LeaveId = Convert.ToInt32(result);
            return LeaveId;
        }
    }
}
