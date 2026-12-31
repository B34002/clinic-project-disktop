using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Models
{
    /// <summary>
    /// نموذج دليل الفحوصات المخبرية العلمية (جدول dbo.LabTestsCatalog)
    /// </summary>
    public class LabTestCatalogModel
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public int TestId { get; set; }
        public string TestCode { get; set; }
        public string TestName { get; set; }
        public string Category { get; set; }
        public string NormalRange { get; set; }
        public string Unit { get; set; }
        public bool IsActive { get; set; } = true;

        public static DataTable GetActiveCatalog()
        {
            const string sql = @"
                SELECT TestId, TestCode, TestName, Category, NormalRange, Unit
                FROM dbo.LabTestsCatalog
                WHERE IsActive = 1
                ORDER BY TestName;";
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
            return dt;
        }
    }
}
