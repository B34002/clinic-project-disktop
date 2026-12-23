using System;
using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج العيادة (جدول dbo.Clinics) مع دوال التعامل مع قاعدة البيانات
    /// </summary>
    public class ClinicModel
    {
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
            return DbHelper.ExecuteTable(sql);
        }

        public static DataTable GetActiveLookup()
        {
            const string sql = @"
                SELECT ClinicId, ClinicName
                FROM dbo.Clinics
                WHERE IsActive = 1
                ORDER BY ClinicName;";
            return DbHelper.ExecuteTable(sql);
        }

        public int Create()
        {
            const string sql = @"
                INSERT INTO dbo.Clinics (ClinicName, Specialization, RoomNumber, Phone)
                OUTPUT INSERTED.ClinicId
                VALUES (@Name, @Spec, @Room, @Phone);";
            object result = DbHelper.ExecuteScalar(
                sql,
                DbHelper.NVarChar("@Name", (ClinicName ?? string.Empty).Trim(), 150),
                DbHelper.NVarChar("@Spec", (Specialization ?? string.Empty).Trim(), 150),
                DbHelper.NVarChar("@Room", (RoomNumber ?? string.Empty).Trim(), 30),
                DbHelper.NVarChar("@Phone", (Phone ?? string.Empty).Trim(), 30));
            ClinicId = Convert.ToInt32(result);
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
            return DbHelper.ExecuteTable(
                sql,
                DbHelper.Param("@From", fromDate.Date),
                DbHelper.Param("@To", toDate.Date)).Rows[0];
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
            return DbHelper.ExecuteTable(
                sql,
                DbHelper.Param("@From", fromDate.Date),
                DbHelper.Param("@To", toDate.Date));
        }
    }
}
