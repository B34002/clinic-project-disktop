using System;
using System.Data;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Manager
{
    public partial class EmployeesForm : Form
    {
        private static EmployeesForm _instance;
        private readonly ManagerController _controller = new ManagerController();

        public static EmployeesForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new EmployeesForm();
            }
            return _instance;
        }

        public EmployeesForm()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnAdd, Properties.Resources.add_500px);
            UITheme.StyleDataGrid(dgvEmployees);
            UITheme.ApplyRtl(this);
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
            LoadClinicsLookup();
            LoadEmployees();
        }

        private void LoadClinicsLookup()
        {
            DataTable dt = _controller.GetActiveClinicsLookup();
            DataRow noneRow = dt.NewRow();
            noneRow["ClinicId"] = 0;
            noneRow["ClinicName"] = "-- بدون عيادة --";
            dt.Rows.InsertAt(noneRow, 0);
            cmbClinic.DataSource = dt;
            cmbClinic.DisplayMember = "ClinicName";
            cmbClinic.ValueMember = "ClinicId";
        }

        public void LoadEmployees()
        {
            // الخيار (ب): ربط مباشر بقائمة كائنات List<UserModel> من Entity Framework 6 (EF6)
            dgvEmployees.DataSource = _controller.GetEmployees();
            if (dgvEmployees.Columns.Contains("UserId")) dgvEmployees.Columns["UserId"].Visible = false;
            if (dgvEmployees.Columns.Contains("Password")) dgvEmployees.Columns["Password"].Visible = false;
            if (dgvEmployees.Columns.Contains("ClinicId")) dgvEmployees.Columns["ClinicId"].Visible = false;
            if (dgvEmployees.Columns.Contains("IsActive")) dgvEmployees.Columns["IsActive"].Visible = false;
            if (dgvEmployees.Columns.Contains("FullName")) dgvEmployees.Columns["FullName"].HeaderText = "الاسم الكامل";
            if (dgvEmployees.Columns.Contains("Username")) dgvEmployees.Columns["Username"].HeaderText = "اسم المستخدم";
            if (dgvEmployees.Columns.Contains("Role")) dgvEmployees.Columns["Role"].HeaderText = "الدور";
            if (dgvEmployees.Columns.Contains("JobTitle")) dgvEmployees.Columns["JobTitle"].HeaderText = "المسمى الوظيفي";
            if (dgvEmployees.Columns.Contains("ClinicName")) dgvEmployees.Columns["ClinicName"].HeaderText = "العيادة";
            if (dgvEmployees.Columns.Contains("Phone")) dgvEmployees.Columns["Phone"].HeaderText = "الهاتف";
            if (dgvEmployees.Columns.Contains("Email")) dgvEmployees.Columns["Email"].HeaderText = "البريد";
            if (dgvEmployees.Columns.Contains("HireDate")) dgvEmployees.Columns["HireDate"].HeaderText = "تاريخ التعيين";
            if (dgvEmployees.Columns.Contains("StatusText")) dgvEmployees.Columns["StatusText"].HeaderText = "الحالة";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ToastNotification.Warning("يرجى إدخال الاسم الكامل واسم المستخدم وكلمة المرور.");
                return;
            }

            try
            {
                if (_controller.UsernameExists(txtUsername.Text))
                {
                    ToastNotification.Warning("اسم المستخدم مستخدم مسبقاً، يرجى اختيار اسم آخر.");
                    return;
                }

                int? clinicId = null;
                if (cmbClinic.SelectedValue != null && Convert.ToInt32(cmbClinic.SelectedValue) > 0)
                {
                    clinicId = Convert.ToInt32(cmbClinic.SelectedValue);
                }

                _controller.AddEmployee(new UserModel
                {
                    FullName = txtFullName.Text,
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                    Role = cmbRole.SelectedItem?.ToString() ?? "طبيب",
                    JobTitle = txtJobTitle.Text,
                    ClinicId = clinicId,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text
                });

                txtFullName.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtJobTitle.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                LoadEmployees();
                ToastNotification.Success("تمت إضافة الموظف بنجاح.");
            }
            catch (Exception ex)
            {
                ToastNotification.Error("حدث خطأ أثناء إضافة الموظف: " + ex.Message);
            }
        }
    }
}
