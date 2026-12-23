using System;
using System.Globalization;
using System.Windows.Forms;
using clincc.Core;

namespace clincc.Forms.Manager
{
    /// <summary>
    /// القشرة الرئيسية لواجهة المدير (Singleton) مع قائمة جانبية حديثة على اليمين وأيقونات واضحة
    /// </summary>
    public partial class ManagerForm : Form
    {
        private static ManagerForm _instance;

        public static ManagerForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new ManagerForm();
            }
            return _instance;
        }

        public ManagerForm()
        {
            InitializeComponent();
            UITheme.StyleLogoutButton(btnLogout, Properties.Resources.logout);
            UITheme.ApplySidebarBorder(pnlSidebar);
            UITheme.ApplyRtl(this);
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {
            lblUserName.Text = $"{UserSession.FullName}  |  {DateTime.Now.ToString("dddd، dd MMMM yyyy", new CultureInfo("ar-YE"))}";
            var reports = ManagerReportsForm.GetInstance();
            reports.LoadReports();
            ShowChild(reports, "التقارير والمخططات الإحصائية", btnReports);
        }

        private void ShowChild(Form child, string title, Button activeButton)
        {
            lblPageTitle.Text = title;
            UITheme.StyleSidebarButton(btnReports, activeButton == btnReports, Properties.Resources.catalog);
            UITheme.StyleSidebarButton(btnClinics, activeButton == btnClinics, Properties.Resources.health_checkup_500px);
            UITheme.StyleSidebarButton(btnEmployees, activeButton == btnEmployees, Properties.Resources.person);
            UITheme.StyleSidebarButton(btnLeaves, activeButton == btnLeaves, Properties.Resources.Resume_512px);

            pnlContent.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var form = ManagerReportsForm.GetInstance();
            form.LoadReports();
            ShowChild(form, "التقارير والمخططات الإحصائية", btnReports);
        }

        private void btnClinics_Click(object sender, EventArgs e)
        {
            var form = ClinicsForm.GetInstance();
            form.LoadClinics();
            ShowChild(form, "إدارة العيادات", btnClinics);
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            var form = EmployeesForm.GetInstance();
            form.LoadEmployees();
            ShowChild(form, "الموارد البشرية والموظفون", btnEmployees);
        }

        private void btnLeaves_Click(object sender, EventArgs e)
        {
            var form = LeaveRequestForm.GetInstance();
            form.LoadLeaves();
            ShowChild(form, "تقديم واستعراض طلبات الإجازة", btnLeaves);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            Close();
        }
    }
}
