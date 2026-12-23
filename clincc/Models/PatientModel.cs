using System;
using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج المريض (جدول dbo.Patients) مع دوال الحفظ والاستعلام وحساب العمر
    /// </summary>
    public class PatientModel
    {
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
                SELECT
                    PatientId,
                    FullName + N' - ' + Phone AS DisplayText,
                    FullName,
                    Gender,
                    BirthDate,
                    Phone
                FROM dbo.Patients
                ORDER BY FullName;";
            return DbHelper.ExecuteTable(sql);
        }

        public static DataRow GetById(int patientId)
        {
            const string sql = @"
                SELECT
                    PatientId,
                    FullName,
                    Gender,
                    BirthDate,
                    Phone,
                    ISNULL(Email, N'غير مسجل') AS Email,
                    ISNULL(Address, N'غير مسجل') AS Address
                FROM dbo.Patients
                WHERE PatientId = @PatientId;";
            DataTable dt = DbHelper.ExecuteTable(sql, DbHelper.Param("@PatientId", patientId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Create()
        {
            const string sql = @"
                INSERT INTO dbo.Patients (FullName, Gender, BirthDate, Phone, Email, Address)
                OUTPUT INSERTED.PatientId
                VALUES (@FullName, @Gender, @BirthDate, @Phone, @Email, @Address);";
            object result = DbHelper.ExecuteScalar(
                sql,
                DbHelper.NVarChar("@FullName", (FullName ?? string.Empty).Trim(), 150),
                DbHelper.NVarChar("@Gender", Gender ?? "ذكر", 20),
                DbHelper.Param("@BirthDate", BirthDate.Date),
                DbHelper.NVarChar("@Phone", (Phone ?? string.Empty).Trim(), 30),
                DbHelper.NVarChar("@Email", (Email ?? string.Empty).Trim(), 150),
                DbHelper.NVarChar("@Address", (Address ?? string.Empty).Trim(), 250));
            PatientId = Convert.ToInt32(result);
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
