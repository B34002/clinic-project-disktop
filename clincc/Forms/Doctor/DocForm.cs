using System;
using System.Globalization;
using System.Windows.Forms;
using clincc.Core;
using clincc.Forms.Doctor;

namespace clincc.Forms.Doctor
{
    /// <summary>
    /// القشرة الرئيسية لواجهة الطبيب (Singleton) مع قائمة جانبية حديثة على اليمين وأيقونات واضحة
    /// </summary>
    public partial class DocForm : Form
    {
        private static DocForm inst;

        public DocForm()
        {
            InitializeComponent();
            UITheme.StyleLogoutButton(btnLogout, Properties.Resources.logout);
            UITheme.ApplySidebarBorder(pnlSidebar);
            UITheme.ApplyRtl(this);
        }

        public static DocForm getInst()
        {
            if (inst == null || inst.IsDisposed)
            {
                inst = new DocForm();
            }
            return inst;
        }

        public void showFormDailog(Form form)
        {
            form.ShowDialog(this);
        }

        public void showForm(Form form, string title = null, Button activeButton = null)
        {
            if (!string.IsNullOrEmpty(title)) lblPageTitle.Text = title;
            if (activeButton != null)
            {
                UITheme.StyleSidebarButton(btnHome, activeButton == btnHome, Properties.Resources.home);
                UITheme.StyleSidebarButton(btnAppointments, activeButton == btnAppointments, Properties.Resources.timeline);
                UITheme.StyleSidebarButton(btnLabReports, activeButton == btnLabReports, Properties.Resources.lab_items);
            }

            contentPanel_doc.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            contentPanel_doc.Controls.Add(form);
            form.Show();
        }

        private void DocForm_Load(object sender, EventArgs e)
        {
            string clinic = string.IsNullOrEmpty(UserSession.ClinicName) ? string.Empty : UserSession.ClinicName;
            lblUserName.Text = $"{UserSession.FullName}\r\n{clinic}\r\n{DateTime.Now.ToString("dddd، dd MMMM yyyy", new CultureInfo("ar-YE"))}";
            lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            Home h = Home.getInst();
            h.RefreshData();
            showForm(h, "الرئيسية - لوحة الطبيب", btnHome);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home h = Home.getInst();
            h.RefreshData();
            showForm(h, "الرئيسية - لوحة الطبيب", btnHome);
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            TodayDate t = TodayDate.getInst();
            t.RefreshData();
            showForm(t, "مواعيد المرضى", btnAppointments);
        }

        private void btnLabReports_Click(object sender, EventArgs e)
        {
            LabReportsForm reports = LabReportsForm.GetInstance();
            reports.RefreshData();
            showForm(reports, "تقارير الفحوصات المخبرية", btnLabReports);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            Close();
        }
    }
}
