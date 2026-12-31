using System;
using System.Data;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Doctor
{
    public partial class DiagnosisForm : Form
    {
        private static DiagnosisForm inst;
        private readonly DoctorController _controller = new DoctorController();
        private int _appointmentId;
        private int _patientId;
        private string _patientName;
        private int _patientAge;
        private string _patientGender;

        public DiagnosisForm()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnSave, Properties.Resources.health_checkup_500px);
            UITheme.StylePrimaryButton(btnLab, Properties.Resources.lab_items);
            UITheme.StyleSecondaryButton(btnBack);
            UITheme.ApplyRtl(this);
        }

        public static DiagnosisForm getInst(int appointmentId, int patientId, string patientName, int age, string gender)
        {
            if (inst == null || inst.IsDisposed)
            {
                inst = new DiagnosisForm();
            }
            inst.LoadContext(appointmentId, patientId, patientName, age, gender);
            return inst;
        }

        private void LoadContext(int appointmentId, int patientId, string patientName, int age, string gender)
        {
            _appointmentId = appointmentId;
            _patientId = patientId;
            _patientName = patientName;
            _patientAge = age;
            _patientGender = gender;

            diagnosis_name.Text = $"{patientName}  —  العمر: {age} سنة";
            diagnosis_meta.Text = $"الجنس: {gender}";
            diagnosis_name.BringToFront();
            diagnosis_meta.BringToFront();

            txtSymptoms.Clear();
            txtDiagnosis.Clear();
            txtPrescription.Clear();
            txtNotes.Clear();

            DataRow latest = _controller.GetLatestDiagnosis(appointmentId);
            if (latest != null)
            {
                txtSymptoms.Text = latest["Symptoms"] == DBNull.Value ? string.Empty : latest["Symptoms"].ToString();
                txtDiagnosis.Text = latest["DiagnosisText"] == DBNull.Value ? string.Empty : latest["DiagnosisText"].ToString();
                txtPrescription.Text = latest["Prescription"] == DBNull.Value ? string.Empty : latest["Prescription"].ToString();
                txtNotes.Text = latest["Notes"] == DBNull.Value ? string.Empty : latest["Notes"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                ToastNotification.Warning("يرجى إدخال التشخيص الطبي.", DocForm.getInst());
                return;
            }
            try
            {
                _controller.SaveDiagnosis(new DiagnosisModel
                {
                    AppointmentId = _appointmentId,
                    DoctorId = UserSession.UserId,
                    PatientId = _patientId,
                    Symptoms = txtSymptoms.Text,
                    DiagnosisText = txtDiagnosis.Text,
                    Prescription = txtPrescription.Text,
                    Notes = txtNotes.Text
                }, chkComplete.Checked);

                // تفريغ حقول التشخيص فور الحفظ بنجاح
                txtSymptoms.Clear();
                txtDiagnosis.Clear();
                txtPrescription.Clear();
                txtNotes.Clear();
                txtSymptoms.Focus();

                ToastNotification.Success("تم حفظ التشخيص الطبي وتفريغ الحقول بنجاح.", DocForm.getInst());
            }
            catch (Exception ex)
            {
                ToastNotification.Error("حدث خطأ أثناء حفظ التشخيص: " + ex.Message, DocForm.getInst());
            }
        }

        private void btnLab_Click(object sender, EventArgs e)
        {
            DocForm.getInst().showFormDailog(Lab.getInst(_appointmentId, _patientId, _patientName, _patientAge, _patientGender));
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DocForm.getInst().showForm(DetailsDate.getInst(_appointmentId), "تفاصيل المريض والموعد");
        }
    }
}
