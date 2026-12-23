using System.Data;
using clincc.Data;

namespace clincc.Models
{
    /// <summary>
    /// نموذج دليل الفحوصات المخبرية العلمية (جدول dbo.LabTestsCatalog)
    /// </summary>
    public class LabTestCatalogModel
    {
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
            return DbHelper.ExecuteTable(sql);
        }
    }
}
