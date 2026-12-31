using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج التشخيص الطبي (جدول dbo.Diagnoses) — يتصل مباشرةً بقاعدة البيانات
    /// </summary>
    public class DiagnosisModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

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
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Save(bool markCompleted)
        {
            const string sql = @"
                INSERT INTO dbo.Diagnoses (AppointmentId, DoctorId, PatientId, Symptoms, DiagnosisText, Prescription, Notes)
                OUTPUT INSERTED.DiagnosisId
                VALUES (@AppointmentId, @DoctorId, @PatientId, @Symptoms, @DiagnosisText, @Prescription, @Notes);";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
                cmd.Parameters.AddWithValue("@DoctorId", DoctorId);
                cmd.Parameters.AddWithValue("@PatientId", PatientId);
                cmd.Parameters.Add("@Symptoms", SqlDbType.NVarChar, 1000).Value = (Symptoms ?? string.Empty).Trim();
                cmd.Parameters.Add("@DiagnosisText", SqlDbType.NVarChar, 1000).Value = (DiagnosisText ?? string.Empty).Trim();
                cmd.Parameters.Add("@Prescription", SqlDbType.NVarChar, 1000).Value = (Prescription ?? string.Empty).Trim();
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (Notes ?? string.Empty).Trim();
                conn.Open();
                DiagnosisId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            AppointmentModel.UpdateStatus(AppointmentId, markCompleted ? "مكتمل" : "قيد الفحص");
            return DiagnosisId;
        }
    }
}
