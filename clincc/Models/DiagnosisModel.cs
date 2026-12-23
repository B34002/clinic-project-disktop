using System;
using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج التشخيص الطبي (جدول dbo.Diagnoses) مع دوال الحفظ والجلب
    /// </summary>
    public class DiagnosisModel
    {
        public int DiagnosisId { get; set; }
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public string Symptoms { get; set; }
        public string DiagnosisText { get; set; }
        public string Prescription { get; set; }
        public string Notes { get; set; }

        public static DataRow GetLatestForAppointment(int appointmentId)
        {
            const string sql = @"
                SELECT TOP 1 DiagnosisId, Symptoms, DiagnosisText, Prescription, Notes, CreatedAt
                FROM dbo.Diagnoses
                WHERE AppointmentId = @AppointmentId
                ORDER BY DiagnosisId DESC;";
            DataTable dt = DbHelper.ExecuteTable(sql, DbHelper.Param("@AppointmentId", appointmentId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Save(bool markCompleted)
        {
            const string sql = @"
                INSERT INTO dbo.Diagnoses (AppointmentId, DoctorId, PatientId, Symptoms, DiagnosisText, Prescription, Notes)
                OUTPUT INSERTED.DiagnosisId
                VALUES (@AppointmentId, @DoctorId, @PatientId, @Symptoms, @DiagnosisText, @Prescription, @Notes);";
            object result = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@AppointmentId", AppointmentId),
                DbHelper.Param("@DoctorId", DoctorId),
                DbHelper.Param("@PatientId", PatientId),
                DbHelper.NVarChar("@Symptoms", (Symptoms ?? string.Empty).Trim(), 1000),
                DbHelper.NVarChar("@DiagnosisText", (DiagnosisText ?? string.Empty).Trim(), 1000),
                DbHelper.NVarChar("@Prescription", (Prescription ?? string.Empty).Trim(), 1000),
                DbHelper.NVarChar("@Notes", (Notes ?? string.Empty).Trim(), 1000));

            AppointmentModel.UpdateStatus(AppointmentId, markCompleted ? "مكتمل" : "قيد الفحص");
            DiagnosisId = Convert.ToInt32(result);
            return DiagnosisId;
        }
    }
}
