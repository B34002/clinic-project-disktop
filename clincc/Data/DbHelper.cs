using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace clincc.Data
{
    /// <summary>
    /// طبقة الاتصال وتنفيذ استعلامات SQL Server باستخدام Parameters
    /// تضمن حماية الاستعلامات من SQL Injection ودعم النصوص العربية (NVARCHAR)
    /// </summary>
    public static class DbHelper
    {
        /// <summary>قراءة نص الاتصال من ملف App.config مع قيمة احتياطية لـ .\SQLEXPRESS</summary>
        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["ClinicDB"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    return setting.ConnectionString;
                }
                return @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";
            }
        }

        /// <summary>فتح اتصال جديد بقاعدة بيانات SQL Server</summary>
        public static SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>تنفيذ استعلام SELECT وإرجاع النتائج داخل DataTable</summary>
        public static DataTable ExecuteTable(string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        /// <summary>تنفيذ استعلامات INSERT / UPDATE / DELETE وإرجاع عدد الصفوف المتأثرة</summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>تنفيذ استعلام وإرجاع قيمة مفردة (مثل COUNT أو OUTPUT INSERTED.Id)</summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>إنشاء معامل عام مع معالجة القيم الفارغة (DBNull)</summary>
        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>إنشاء معامل نصي من نوع NVARCHAR لضمان سلامة ترميز اللغة العربية</summary>
        public static SqlParameter NVarChar(string name, string value, int size = -1)
        {
            var p = size > 0
                ? new SqlParameter(name, SqlDbType.NVarChar, size)
                : new SqlParameter(name, SqlDbType.NVarChar);
            p.Value = string.IsNullOrEmpty(value) ? (object)DBNull.Value : value;
            return p;
        }

        /// <summary>اختبار إمكانية الاتصال بخادم SQL Server</summary>
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (var conn = OpenConnection())
                {
                    errorMessage = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
