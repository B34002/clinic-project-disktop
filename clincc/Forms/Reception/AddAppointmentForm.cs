using System;
using System.Data;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Reception
{
    public partial class AddAppointmentForm : Form
    {
        private static AddAppointmentForm _instance;
        private readonly ReceptionController _controller = new ReceptionController();

        public static AddAppointmentForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new AddAppointmentForm();
            }
            return _instance;
        }

        public AddAppointmentForm()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnSave, Properties.Resources.add_500px);
            UITheme.StyleSecondaryButton(btnClear, Properties.Resources.refresh);
            UITheme.ApplyRtl(this);
        }

        private void AddAppointmentForm_Load(object sender, EventArgs e)
        {
            cmbPatGender.SelectedIndex = 0;
            cmbVisitType.SelectedIndex = 0;
            cmbTime.SelectedIndex = 0;
            dtpPatBirth.Value = new DateTime(1995, 1, 1);
            dtpDate.Value = DateTime.Today;
            LoadPatients();
            LoadClinics();
        }

        private void LoadPatients()
        {
            DataTable dt = _controller.GetPatientsLookup();
            cmbPatient.DataSource = dt;
            cmbPatient.DisplayMember = "DisplayText";
            cmbPatient.ValueMember = "PatientId";
        }

        private void LoadClinics()
        {
            DataTable dt = _controller.GetActiveClinicsLookup();
            cmbClinic.DataSource = dt;
            cmbClinic.DisplayMember = "ClinicName";
            cmbClinic.ValueMember = "ClinicId";
            LoadDoctorsForSelectedClinic();
        }

        private void LoadDoctorsForSelectedClinic()
        {
            if (cmbClinic.SelectedValue == null || !(cmbClinic.SelectedValue is int))
            {
                cmbDoctor.DataSource = null;
                return;
            }
            int clinicId = Convert.ToInt32(cmbClinic.SelectedValue);
            DataTable dt = _controller.GetDoctorsLookup(clinicId);
            cmbDoctor.DataSource = dt;
            cmbDoctor.DisplayMember = "FullName";
            cmbDoctor.ValueMember = "UserId";
        }

        private void PatientMode_CheckedChanged(object sender, EventArgs e)
        {
            pnlExisting.Visible = rdoExisting.Checked;
            pnlNewPatient.Visible = rdoNew.Checked;
        }

        private void cmbClinic_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDoctorsForSelectedClinic();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbClinic.SelectedValue == null || cmbDoctor.SelectedValue == null)
                {
                    ToastNotification.Warning("يرجى اختيار العيادة والطبيب أولاً.");
                    return;
                }

                int clinicId = Convert.ToInt32(cmbClinic.SelectedValue);
                int doctorId = Convert.ToInt32(cmbDoctor.SelectedValue);
                string time = cmbTime.SelectedItem?.ToString() ?? "08:00";

                if (_controller.HasConflict(doctorId, dtpDate.Value, time))
                {
                    ToastNotification.Warning("يوجد موعد محجوز مسبقاً لنفس الطبيب في هذا التاريخ والوقت.");
                    return;
                }

                var appointment = new AppointmentModel
                {
                    DoctorId = doctorId,
                    ClinicId = clinicId,
                    AppointmentDate = dtpDate.Value.Date,
                    AppointmentTime = time,
                    VisitType = cmbVisitType.SelectedItem?.ToString() ?? "كشف عام",
                    Reason = txtReason.Text,
                    Notes = txtNotes.Text
                };

                if (rdoNew.Checked)
                {
                    if (string.IsNullOrWhiteSpace(txtPatName.Text) || string.IsNullOrWhiteSpace(txtPatPhone.Text))
                    {
                        ToastNotification.Warning("يرجى إدخال اسم المريض ورقم الهاتف.");
                        return;
                    }
                    var patient = new PatientModel
                    {
                        FullName = txtPatName.Text,
                        Gender = cmbPatGender.SelectedItem?.ToString() ?? "ذكر",
                        BirthDate = dtpPatBirth.Value.Date,
                        Phone = txtPatPhone.Text,
                        Address = txtPatAddress.Text
                    };
                    _controller.RegisterPatientAndBook(patient, appointment);
                }
                else
                {
                    if (cmbPatient.SelectedValue == null)
                    {
                        ToastNotification.Warning("يرجى اختيار مريض من القائمة.");
                        return;
                    }
                    appointment.PatientId = Convert.ToInt32(cmbPatient.SelectedValue);
                    _controller.BookAppointment(appointment);
                }

                ToastNotification.Success("تم حفظ الموعد بنجاح في قاعدة البيانات.");
                LoadPatients();
                ClearFields();
            }
            catch (Exception ex)
            {
                ToastNotification.Error("حدث خطأ أثناء حفظ الموعد: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtPatName.Clear();
            txtPatPhone.Clear();
            txtPatAddress.Clear();
            txtReason.Clear();
            txtNotes.Clear();
            dtpDate.Value = DateTime.Today;
            cmbVisitType.SelectedIndex = 0;
            cmbTime.SelectedIndex = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
