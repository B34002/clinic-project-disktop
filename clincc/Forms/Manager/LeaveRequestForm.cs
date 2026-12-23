using System;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Manager
{
    public partial class LeaveRequestForm : Form
    {
        private static LeaveRequestForm _instance;
        private readonly ManagerController _controller = new ManagerController();

        public static LeaveRequestForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new LeaveRequestForm();
            }
            return _instance;
        }

        public LeaveRequestForm()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnSave, Properties.Resources.add_500px);
            UITheme.StyleDataGrid(dgvLeaves);
            UITheme.ApplyRtl(this);
        }

        private void LeaveRequestForm_Load(object sender, EventArgs e)
        {
            cmbType.SelectedIndex = 0;
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today.AddDays(1);
            LoadEmployeesLookup();
            LoadLeaves();
        }

        private void LoadEmployeesLookup()
        {
            cmbEmployee.DataSource = _controller.GetEmployeesLookup();
            cmbEmployee.DisplayMember = "DisplayName";
            cmbEmployee.ValueMember = "UserId";
        }

        public void LoadLeaves()
        {
            dgvLeaves.DataSource = _controller.GetLeaveRequests();
            if (dgvLeaves.Columns.Contains("LeaveId")) dgvLeaves.Columns["LeaveId"].HeaderText = "الرقم";
            if (dgvLeaves.Columns.Contains("EmployeeName")) dgvLeaves.Columns["EmployeeName"].HeaderText = "الموظف";
            if (dgvLeaves.Columns.Contains("Role")) dgvLeaves.Columns["Role"].HeaderText = "الدور";
            if (dgvLeaves.Columns.Contains("LeaveType")) dgvLeaves.Columns["LeaveType"].HeaderText = "نوع الإجازة";
            if (dgvLeaves.Columns.Contains("StartDate")) dgvLeaves.Columns["StartDate"].HeaderText = "من تاريخ";
            if (dgvLeaves.Columns.Contains("EndDate")) dgvLeaves.Columns["EndDate"].HeaderText = "إلى تاريخ";
            if (dgvLeaves.Columns.Contains("DaysCount")) dgvLeaves.Columns["DaysCount"].HeaderText = "الأيام";
            if (dgvLeaves.Columns.Contains("Reason")) dgvLeaves.Columns["Reason"].HeaderText = "السبب";
            if (dgvLeaves.Columns.Contains("Status")) dgvLeaves.Columns["Status"].HeaderText = "الحالة";
            if (dgvLeaves.Columns.Contains("CreatedAt")) dgvLeaves.Columns["CreatedAt"].Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedValue == null)
            {
                ToastNotification.Warning("يرجى اختيار الموظف.");
                return;
            }
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                ToastNotification.Warning("تاريخ نهاية الإجازة يجب أن يكون بعد أو مساوياً لتاريخ البداية.");
                return;
            }
            try
            {
                _controller.AddLeaveRequest(new LeaveRequestModel
                {
                    EmployeeId = Convert.ToInt32(cmbEmployee.SelectedValue),
                    LeaveType = cmbType.SelectedItem?.ToString() ?? "سنوية",
                    StartDate = dtpStart.Value.Date,
                    EndDate = dtpEnd.Value.Date,
                    Reason = txtReason.Text
                });
                txtReason.Clear();
                LoadLeaves();
                ToastNotification.Success("تم حفظ طلب الإجازة بنجاح.");
            }
            catch (Exception ex)
            {
                ToastNotification.Error("حدث خطأ أثناء حفظ طلب الإجازة: " + ex.Message);
            }
        }
    }
}
