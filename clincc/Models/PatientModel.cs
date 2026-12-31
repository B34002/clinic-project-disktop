using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج المريض (جدول dbo.Patients) — يتصل مباشرةً بقاعدة البيانات
    /// </summary>
    public class PatientModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int PatientId { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public static DataTable GetLookup()
        {
            const string sql = @"
                SELECT PatientId, FullName + N' - ' + Phone AS DisplayText, FullName, Gender, BirthDate, Phone
                FROM dbo.Patients
                ORDER BY FullName;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            return dt;
        }

        public static DataRow GetById(int patientId)
        {
            const string sql = @"
                SELECT PatientId, FullName, Gender, BirthDate, Phone,
                       ISNULL(Email, N'غير مسجل') AS Email,
                       ISNULL(Address, N'غير مسجل') AS Address
                FROM dbo.Patients WHERE PatientId = @PatientId;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PatientId", patientId);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Create()
        {
            const string sql = @"
                INSERT INTO dbo.Patients (FullName, Gender, BirthDate, Phone, Email, Address)
                OUTPUT INSERTED.PatientId
                VALUES (@FullName, @Gender, @BirthDate, @Phone, @Email, @Address);";
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = (FullName ?? string.Empty).Trim();
                cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value = Gender ?? "ذكر";
                cmd.Parameters.AddWithValue("@BirthDate", BirthDate.Date);
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = (Phone ?? string.Empty).Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (Email ?? string.Empty).Trim();
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 250).Value = (Address ?? string.Empty).Trim();
                conn.Open();
                PatientId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return PatientId;
        }

        public static int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return Math.Max(0, age);
        }
    }
}
