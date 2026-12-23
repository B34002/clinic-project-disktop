using System;
using System.Data;
using System.Windows.Forms;
using clincc.Core;
using clincc.Controllers;

namespace clincc.Forms.Reception
{
    public partial class AppointmentsListForm : Form
    {
        private static AppointmentsListForm _instance;
        private readonly ReceptionController _controller = new ReceptionController();

        public static AppointmentsListForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new AppointmentsListForm();
            }
            return _instance;
        }

        public AppointmentsListForm()
        {
            InitializeComponent();
            UITheme.StylePrimaryButton(btnSearch, Properties.Resources.refresh);
            UITheme.StyleDangerButton(btnCancelAppointment);
            UITheme.StyleDataGrid(dgvAppointments);
            UITheme.ApplyRtl(this);
        }

        private void AppointmentsListForm_Load(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            LoadDoctorsFilter();
            LoadAppointments();
        }

        private void LoadDoctorsFilter()
        {
            DataTable dt = _controller.GetDoctorsLookup();
            DataRow allRow = dt.NewRow();
            allRow["UserId"] = 0;
            allRow["FullName"] = "جميع الأطباء";
            dt.Rows.InsertAt(allRow, 0);

            cmbDoctor.DataSource = dt;
            cmbDoctor.DisplayMember = "FullName";
            cmbDoctor.ValueMember = "UserId";
        }

        public void LoadAppointments()
        {
            try
            {
                DateTime? dateFilter = chkUseDate.Checked ? (DateTime?)dtpDate.Value.Date : null;
                int? doctorId = null;
                if (cmbDoctor.SelectedValue != null && Convert.ToInt32(cmbDoctor.SelectedValue) > 0)
                {
                    doctorId = Convert.ToInt32(cmbDoctor.SelectedValue);
                }

                DataTable dt = _controller.GetAppointments(
                    dateFilter,
                    doctorId,
                    cmbStatus.SelectedItem?.ToString(),
                    txtSearch.Text);

                dgvAppointments.DataSource = dt;
                if (dgvAppointments.Columns.Contains("AppointmentId")) dgvAppointments.Columns["AppointmentId"].Visible = false;
                if (dgvAppointments.Columns.Contains("PatientId")) dgvAppointments.Columns["PatientId"].Visible = false;
                if (dgvAppointments.Columns.Contains("DoctorId")) dgvAppointments.Columns["DoctorId"].Visible = false;
                if (dgvAppointments.Columns.Contains("AppointmentDate")) dgvAppointments.Columns["AppointmentDate"].HeaderText = "التاريخ";
                if (dgvAppointments.Columns.Contains("AppointmentTime")) dgvAppointments.Columns["AppointmentTime"].HeaderText = "الوقت";
                if (dgvAppointments.Columns.Contains("PatientName")) dgvAppointments.Columns["PatientName"].HeaderText = "المريض";
                if (dgvAppointments.Columns.Contains("PatientPhone")) dgvAppointments.Columns["PatientPhone"].HeaderText = "الهاتف";
                if (dgvAppointments.Columns.Contains("DoctorName")) dgvAppointments.Columns["DoctorName"].HeaderText = "الطبيب";
                if (dgvAppointments.Columns.Contains("ClinicName")) dgvAppointments.Columns["ClinicName"].HeaderText = "العيادة";
                if (dgvAppointments.Columns.Contains("VisitType")) dgvAppointments.Columns["VisitType"].HeaderText = "نوع الزيارة";
                if (dgvAppointments.Columns.Contains("Reason")) dgvAppointments.Columns["Reason"].HeaderText = "السبب";
                if (dgvAppointments.Columns.Contains("Status")) dgvAppointments.Columns["Status"].HeaderText = "الحالة";
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر تحميل المواعيد: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                ToastNotification.Warning("يرجى تحديد موعد أولاً.");
                return;
            }
            int appId = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["AppointmentId"].Value);
            string patientName = dgvAppointments.CurrentRow.Cells["PatientName"].Value.ToString();

            _controller.CancelAppointment(appId);
            LoadAppointments();
            ToastNotification.Info($"تم إلغاء موعد المريض ({patientName}).");
        }
    }
}
