using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج الموعد الطبي (جدول dbo.Appointments) مع دوال الحجز والاستعلام والإحصاء
    /// </summary>
    public class AppointmentModel
    {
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
            return DbHelper.ExecuteTable(sql).Rows[0];
        }

        public static DataRow GetDoctorSummary(int doctorId)
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorId = @DocId AND AppointmentDate = CAST(SYSDATETIME() AS DATE) AND Status = N'مكتمل') AS CompletedCount,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorId = @DocId AND AppointmentDate = CAST(SYSDATETIME() AS DATE) AND Status IN (N'منتظر', N'قيد الفحص')) AS WaitingCount,
                    (SELECT COUNT(*) FROM dbo.Appointments WHERE DoctorId = @DocId AND AppointmentDate = CAST(SYSDATETIME() AS DATE)) AS TodayTotal,
                    (SELECT COUNT(*) FROM dbo.LabRequests WHERE DoctorId = @DocId AND Status = N'مرسل للمختبر') AS PendingLabCount;";
            return DbHelper.ExecuteTable(sql, DbHelper.Param("@DocId", doctorId)).Rows[0];
        }

        public static DataTable GetStatusSummary(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT Status, COUNT(*) AS TotalCount
                FROM dbo.Appointments
                WHERE AppointmentDate BETWEEN @From AND @To
                GROUP BY Status
                ORDER BY TotalCount DESC;";
            return DbHelper.ExecuteTable(
                sql,
                DbHelper.Param("@From", fromDate.Date),
                DbHelper.Param("@To", toDate.Date));
        }

        public static DataTable GetList(DateTime? date = null, int? doctorId = null, int? clinicId = null,
            string status = null, string search = null)
        {
            var conditions = new List<string>();
            var parameters = new List<SqlParameter>();

            if (date.HasValue)
            {
                conditions.Add("a.AppointmentDate = @Date");
                parameters.Add(DbHelper.Param("@Date", date.Value.Date));
            }
            if (doctorId.HasValue)
            {
                conditions.Add("a.DoctorId = @DoctorId");
                parameters.Add(DbHelper.Param("@DoctorId", doctorId.Value));
            }
            if (clinicId.HasValue)
            {
                conditions.Add("a.ClinicId = @ClinicId");
                parameters.Add(DbHelper.Param("@ClinicId", clinicId.Value));
            }
            if (!string.IsNullOrWhiteSpace(status) && status != "الكل")
            {
                conditions.Add("a.Status = @Status");
                parameters.Add(DbHelper.NVarChar("@Status", status, 30));
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                conditions.Add("(p.FullName LIKE @Search OR p.Phone LIKE @Search OR u.FullName LIKE @Search)");
                parameters.Add(DbHelper.NVarChar("@Search", "%" + search.Trim() + "%", 160));
            }

            string where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
            string sql = $@"
                SELECT
                    a.AppointmentId,
                    a.PatientId,
                    a.DoctorId,
                    a.AppointmentDate,
                    a.AppointmentTime,
                    p.FullName AS PatientName,
                    p.Phone AS PatientPhone,
                    u.FullName AS DoctorName,
                    c.ClinicName,
                    a.VisitType,
                    ISNULL(a.Reason, N'-') AS Reason,
                    a.Status
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientId = p.PatientId
                INNER JOIN dbo.Users u ON a.DoctorId = u.UserId
                INNER JOIN dbo.Clinics c ON a.ClinicId = c.ClinicId
                {where}
                ORDER BY a.AppointmentDate DESC, a.AppointmentTime ASC;";

            return DbHelper.ExecuteTable(sql, parameters.ToArray());
        }

        public static DataRow GetDetails(int appointmentId)
        {
            const string sql = @"
                SELECT
                    a.AppointmentId,
                    a.PatientId,
                    a.DoctorId,
                    a.ClinicId,
                    a.AppointmentDate,
                    a.AppointmentTime,
                    a.VisitType,
                    ISNULL(a.Reason, N'لا يوجد') AS Reason,
                    ISNULL(a.Notes, N'لا يوجد') AS Notes,
                    a.Status,
                    p.FullName AS PatientName,
                    p.Gender,
                    p.BirthDate,
                    p.Phone,
                    ISNULL(p.Email, N'غير مسجل') AS Email,
                    ISNULL(p.Address, N'غير مسجل') AS Address,
                    u.FullName AS DoctorName,
                    c.ClinicName
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientId = p.PatientId
                INNER JOIN dbo.Users u ON a.DoctorId = u.UserId
                INNER JOIN dbo.Clinics c ON a.ClinicId = c.ClinicId
                WHERE a.AppointmentId = @AppointmentId;";
            DataTable dt = DbHelper.ExecuteTable(sql, DbHelper.Param("@AppointmentId", appointmentId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool HasConflict(int doctorId, DateTime date, string time)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.Appointments
                WHERE DoctorId = @DoctorId
                  AND AppointmentDate = @Date
                  AND AppointmentTime = @Time
                  AND Status <> N'ملغي';";
            object count = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@DoctorId", doctorId),
                DbHelper.Param("@Date", date.Date),
                DbHelper.NVarChar("@Time", (time ?? string.Empty).Trim(), 10));
            return Convert.ToInt32(count) > 0;
        }

        public int Create()
        {
            const string sql = @"
                INSERT INTO dbo.Appointments
                    (PatientId, DoctorId, ClinicId, AppointmentDate, AppointmentTime, VisitType, Reason, Notes, Status, CreatedBy)
                OUTPUT INSERTED.AppointmentId
                VALUES
                    (@PatientId, @DoctorId, @ClinicId, @Date, @Time, @VisitType, @Reason, @Notes, N'منتظر', @CreatedBy);";
            object result = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@PatientId", PatientId),
                DbHelper.Param("@DoctorId", DoctorId),
                DbHelper.Param("@ClinicId", ClinicId),
                DbHelper.Param("@Date", AppointmentDate.Date),
                DbHelper.NVarChar("@Time", (AppointmentTime ?? string.Empty).Trim(), 10),
                DbHelper.NVarChar("@VisitType", VisitType ?? "كشف عام", 50),
                DbHelper.NVarChar("@Reason", (Reason ?? string.Empty).Trim(), 250),
                DbHelper.NVarChar("@Notes", (Notes ?? string.Empty).Trim(), 500),
                DbHelper.Param("@CreatedBy", CreatedBy));
            AppointmentId = Convert.ToInt32(result);
            return AppointmentId;
        }

        public static void UpdateStatus(int appointmentId, string newStatus)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.Appointments SET Status = @Status WHERE AppointmentId = @Id;",
                DbHelper.NVarChar("@Status", newStatus, 30),
                DbHelper.Param("@Id", appointmentId));
        }
    }
}
