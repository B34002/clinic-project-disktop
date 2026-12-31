using System;
using System.Windows.Forms;
using clincc.Core;
using clincc.Forms;
using clincc.Forms.Doctor;
using clincc.Forms.Manager;
using clincc.Forms.Reception;

namespace clincc
{
    /// <summary>
    /// نقطة الدخول الرئيسية لتطبيق مجمع العيادات
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // حلقة تشغيل تسمح بالعودة لشاشة الدخول عند تسجيل الخروج
            while (true)
            {
                UserSession.Clear();

                // فتح شاشة تسجيل الدخول الموحدة أولاً
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                // توجيه المستخدم إلى الواجهة المناسبة حسب دوره في قاعدة البيانات
                Form dashboard;
                switch (UserSession.Role)
                {
                    case "مدير":
                        dashboard = ManagerForm.GetInstance();
                        break;
                    case "استقبال":
                        dashboard = ReceptionForm.GetInstance();
                        break;
                    case "طبيب":
                    default:
                        dashboard = DocForm.getInst();
                        break;
                }

                Application.Run(dashboard);

                // إذا تم تفريغ الجلسة عبر زر (تسجيل الخروج)، نعيد عرض شاشة الدخول
                if (UserSession.UserId == 0)
                {
                    continue;
                }
                break;
            }
        }
    }
}
