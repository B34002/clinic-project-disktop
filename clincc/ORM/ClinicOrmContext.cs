using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;

namespace clincc.ORM
{
    // سمات (Attributes) بسيطة لربط الكلاس والخصائص بجدول قاعدة البيانات
    [AttributeUsage(AttributeTargets.Class)]
    public class OrmTableAttribute : Attribute
    {
        public string TableName { get; }
        public OrmTableAttribute(string tableName) => TableName = tableName;
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class OrmKeyAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public class OrmIgnoreAttribute : Attribute { }

    /// <summary>
    /// محرك ORM خفيف (Custom Mini-ORM) — يُستخدم في إدارة العيادات
    /// الفكرة: يقرأ خصائص الكلاس تلقائياً ويحوّلها من/إلى صفوف SQL Server
    /// </summary>
    public static class ClinicOrmContext
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
            ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True;TrustServerCertificate=True;";

        // 1. جلب كل السجلات كقائمة كائنات List<T>
        public static List<T> GetAll<T>(string orderBy = null) where T : new()
        {
            string table = typeof(T).GetCustomAttribute<OrmTableAttribute>().TableName;
            var props = typeof(T).GetProperties()
                .Where(p => p.CanWrite && p.GetCustomAttribute<OrmIgnoreAttribute>() == null)
                .ToList();

            string cols = string.Join(", ", props.Select(p => "[" + p.Name + "]"));
            string sql = $"SELECT {cols} FROM dbo.[{table}]"
                + (string.IsNullOrWhiteSpace(orderBy) ? "" : $" ORDER BY {orderBy}");

            var list = new List<T>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var item = new T();
                        foreach (var p in props)
                        {
                            if (r[p.Name] == DBNull.Value) continue;
                            Type t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                            p.SetValue(item, Convert.ChangeType(r[p.Name], t));
                        }
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        // 2. حفظ كائن جديد وإرجاع رقم المعرّف (Id)
        public static int Insert<T>(T entity)
        {
            string table = typeof(T).GetCustomAttribute<OrmTableAttribute>().TableName;
            var key = typeof(T).GetProperties()
                .FirstOrDefault(p => p.GetCustomAttribute<OrmKeyAttribute>() != null);

            var props = typeof(T).GetProperties()
                .Where(p => p.CanRead
                    && p.GetCustomAttribute<OrmKeyAttribute>() == null
                    && p.GetCustomAttribute<OrmIgnoreAttribute>() == null)
                .ToList();

            string cols = string.Join(", ", props.Select(p => "[" + p.Name + "]"));
            string vals = string.Join(", ", props.Select(p => "@" + p.Name));
            string sql = $"INSERT INTO dbo.[{table}] ({cols}) OUTPUT INSERTED.[{key.Name}] VALUES ({vals});";

            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                foreach (var p in props)
                {
                    object val = p.GetValue(entity);
                    if (p.PropertyType == typeof(string))
                        cmd.Parameters.Add("@" + p.Name, SqlDbType.NVarChar).Value = val?.ToString().Trim() ?? (object)DBNull.Value;
                    else
                        cmd.Parameters.AddWithValue("@" + p.Name, val ?? DBNull.Value);
                }

                conn.Open();
                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                key.SetValue(entity, newId);
                return newId;
            }
        }
    }
}
