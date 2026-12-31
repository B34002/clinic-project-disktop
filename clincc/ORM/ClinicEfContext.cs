using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace clincc.ORM
{
    /// <summary>
    /// ربط جدول العيادات (dbo.Clinics) بـ Entity Framework 6
    /// </summary>
    [Table("Clinics", Schema = "dbo")]
    public class ClinicEntity
    {
        [Key]
        public int ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string Specialization { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// ربط جدول المستخدمين/الموظفين (dbo.Users) بـ Entity Framework 6
    /// </summary>
    [Table("Users", Schema = "dbo")]
    public class UserEntity
    {
        [Key]
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string JobTitle { get; set; }
        public int? ClinicId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("ClinicId")]
        public virtual ClinicEntity Clinic { get; set; }
    }

    /// <summary>
    /// سياق Entity Framework 6 الرسمي — يُستخدم في الموارد البشرية (EmployeesForm)
    /// </summary>
    public class ClinicEfContext : DbContext
    {
        static ClinicEfContext()
        {
            // القاعدة ClinicDB موجودة مسبقاً، لذلك نوقف التهيئة التلقائية
            Database.SetInitializer<ClinicEfContext>(null);
        }

        public ClinicEfContext() : base("name=ClinicDB") { }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<ClinicEntity> Clinics { get; set; }
    }
}
