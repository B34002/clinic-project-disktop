using System;
using System.Globalization;
using System.Windows.Forms;
using clincc.Core;

namespace clincc.Forms.Reception
{
    /// <summary>
    /// القشرة الرئيسية لواجهة الاستقبال (Singleton) مع قائمة جانبية حديثة على اليمين وأيقونات واضحة
    /// </summary>
    public partial class ReceptionForm : Form
    {
        private static ReceptionForm _instance;

        public static ReceptionForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new ReceptionForm();
            }
            return _instance;
        }

        public ReceptionForm()
        {
            InitializeComponent();
            UITheme.StyleLogoutButton(btnLogout, Properties.Resources.logout);
            UITheme.ApplySidebarBorder(pnlSidebar);
            UITheme.ApplyRtl(this);
        }

        private void ReceptionForm_Load(object sender, EventArgs e)
        {
            lblUserName.Text = $"{UserSession.FullName}  |  {DateTime.Now.ToString("dddd، dd MMMM yyyy", new CultureInfo("ar-YE"))}";
            OpenHome();
        }

        private void ShowChild(Form child, string title, Button activeButton)
        {
            lblPageTitle.Text = title;
            UITheme.StyleSidebarButton(btnHome, activeButton == btnHome, Properties.Resources.home);
            UITheme.StyleSidebarButton(btnAddAppointment, activeButton == btnAddAppointment, Properties.Resources.add_500px);
            UITheme.StyleSidebarButton(btnAppointments, activeButton == btnAppointments, Properties.Resources.timeline);

            pnlContent.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.Show();
        }

        public void OpenHome()
        {
            var form = ReceptionHomeForm.GetInstance(this);
            form.LoadData();
            ShowChild(form, "الرئيسية - لوحة الاستقبال", btnHome);
        }

        public void OpenAddAppointment()
        {
            var form = AddAppointmentForm.GetInstance();
            ShowChild(form, "إضافة موعد لمريض", btnAddAppointment);
        }

        public void OpenAppointmentsList()
        {
            var form = AppointmentsListForm.GetInstance();
            form.LoadAppointments();
            ShowChild(form, "استعراض مواعيد المرضى والأطباء", btnAppointments);
        }

        private void btnHome_Click(object sender, EventArgs e) => OpenHome();
        private void btnAddAppointment_Click(object sender, EventArgs e) => OpenAddAppointment();
        private void btnAppointments_Click(object sender, EventArgs e) => OpenAppointmentsList();

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            Close();
        }
    }
}
