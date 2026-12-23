using System;
using System.Data;
using System.Windows.Forms;
using clincc.Core;
using clincc.Controllers;

namespace clincc.Forms.Reception
{
    public partial class ReceptionHomeForm : Form
    {
        private static ReceptionHomeForm _instance;
        private ReceptionForm _parent;
        private readonly ReceptionController _controller = new ReceptionController();

        public static ReceptionHomeForm GetInstance(ReceptionForm parent)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new ReceptionHomeForm(parent);
            }
            else
            {
                _instance._parent = parent;
            }
            return _instance;
        }

        public ReceptionHomeForm() : this(null) { }

        public ReceptionHomeForm(ReceptionForm parent)
        {
            _parent = parent;
            InitializeComponent();
            UITheme.StylePrimaryButton(btnNewAppointment, Properties.Resources.add_500px);
            UITheme.StyleSecondaryButton(btnRefresh, Properties.Resources.refresh);
            UITheme.StyleDataGrid(dgvToday);
            UITheme.ApplyRtl(this);
        }

        private void ReceptionHomeForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                DataRow summary = _controller.GetTodaySummary();
                lblTotalValue.Text = summary["TodayTotal"].ToString();
                lblWaitingValue.Text = summary["WaitingCount"].ToString();
                lblDoneValue.Text = summary["CompletedCount"].ToString();
                lblPatientsValue.Text = summary["TotalPatients"].ToString();

                DataTable dt = _controller.GetAppointments(date: DateTime.Today);
                dgvToday.DataSource = dt;
                FormatColumns();
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر تحميل بيانات الاستقبال: " + ex.Message, _parent);
            }
        }

        private void FormatColumns()
        {
            if (dgvToday.Columns.Contains("AppointmentId")) dgvToday.Columns["AppointmentId"].Visible = false;
            if (dgvToday.Columns.Contains("PatientId")) dgvToday.Columns["PatientId"].Visible = false;
            if (dgvToday.Columns.Contains("DoctorId")) dgvToday.Columns["DoctorId"].Visible = false;
            if (dgvToday.Columns.Contains("AppointmentDate")) dgvToday.Columns["AppointmentDate"].Visible = false;
            if (dgvToday.Columns.Contains("AppointmentTime")) dgvToday.Columns["AppointmentTime"].HeaderText = "الوقت";
            if (dgvToday.Columns.Contains("PatientName")) dgvToday.Columns["PatientName"].HeaderText = "المريض";
            if (dgvToday.Columns.Contains("PatientPhone")) dgvToday.Columns["PatientPhone"].HeaderText = "رقم الهاتف";
            if (dgvToday.Columns.Contains("DoctorName")) dgvToday.Columns["DoctorName"].HeaderText = "الطبيب";
            if (dgvToday.Columns.Contains("ClinicName")) dgvToday.Columns["ClinicName"].HeaderText = "العيادة";
            if (dgvToday.Columns.Contains("VisitType")) dgvToday.Columns["VisitType"].HeaderText = "نوع الزيارة";
            if (dgvToday.Columns.Contains("Reason")) dgvToday.Columns["Reason"].HeaderText = "السبب";
            if (dgvToday.Columns.Contains("Status")) dgvToday.Columns["Status"].HeaderText = "الحالة";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNewAppointment_Click(object sender, EventArgs e)
        {
            _parent?.OpenAddAppointment();
        }
    }
}
