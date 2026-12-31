using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Doctor
{
    public enum DetailsOrigin
    {
        Home,
        TodayAppointments
    }

    /// <summary>
    /// واجهة تفاصيل المريض والموعد (Singleton) مع زر عودة ذكي يعود للشاشة التي فُتحت منها
    /// </summary>
    public partial class DetailsDate : Form
    {
        private static DetailsDate inst;
        private readonly DoctorController _controller = new DoctorController();
        private DetailsOrigin _origin = DetailsOrigin.TodayAppointments;
        private int _appointmentId;
        private int _patientId;
        private string _patientName;
        private int _patientAge;
        private string _patientGender;

        public DetailsDate()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnDiagnosis, Properties.Resources.health_checkup_500px);
            UITheme.StylePrimaryButton(btnLab, Properties.Resources.lab_items);
            UITheme.StyleSecondaryButton(btnBack);
            UITheme.ApplyRtl(this);
        }

        public static DetailsDate getInst(int appointmentId, DetailsOrigin origin = DetailsOrigin.TodayAppointments)
        {
            if (inst == null || inst.IsDisposed)
            {
                inst = new DetailsDate();
            }
            inst._origin = origin;
            inst.btnBack.Text = origin == DetailsOrigin.Home ? "عودة للرئيسية" : "عودة للمواعيد";
            inst.LoadAppointment(appointmentId);
            return inst;
        }

        public void LoadAppointment(int appointmentId)
        {
            _appointmentId = appointmentId;
            DataRow r = _controller.GetAppointmentDetails(appointmentId);
            if (r == null)
            {
                ToastNotification.Warning("لم يتم العثور على بيانات الموعد.", DocForm.getInst());
                return;
            }

            _patientId = Convert.ToInt32(r["PatientId"]);
            _patientName = r["PatientName"].ToString();
            _patientGender = r["Gender"].ToString();
            DateTime birthDate = Convert.ToDateTime(r["BirthDate"]);
            _patientAge = PatientModel.CalculateAge(birthDate);

            details_name.Text = $"{_patientName}  —  العمر: {_patientAge} سنة";
            details_meta.Text = $"الجنس: {_patientGender}  |  العيادة: {r["ClinicName"]}  |  الحالة: {r["Status"]}";
            details_name.BringToFront();
            details_meta.BringToFront();

            details_phonNum.Text = r["Phone"].ToString();
            details_email.Text = r["Email"].ToString();
            details_address.Text = r["Address"].ToString();
            details_birth.Text = birthDate.ToString("yyyy-MM-dd");

            details_date_datee.Text = Convert.ToDateTime(r["AppointmentDate"]).ToString("dddd، dd MMMM yyyy", new CultureInfo("ar-YE"));
            details_date_time.Text = r["AppointmentTime"].ToString();
            details_visit_type.Text = r["VisitType"].ToString();
            details_visit_reson.Text = r["Reason"].ToString();
            details_date_note.Text = r["Notes"].ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_origin == DetailsOrigin.Home)
            {
                Home h = Home.getInst();
                h.RefreshData();
                DocForm.getInst().showForm(h, "الرئيسية - لوحة الطبيب");
            }
            else
            {
                TodayDate d = TodayDate.getInst();
                d.RefreshData();
                DocForm.getInst().showForm(d, "مواعيد المرضى");
            }
        }

        private void btnDiagnosis_Click(object sender, EventArgs e)
        {
            DocForm.getInst().showForm(
                DiagnosisForm.getInst(_appointmentId, _patientId, _patientName, _patientAge, _patientGender),
                "التشخيص الطبي");
        }

        private void btnLab_Click(object sender, EventArgs e)
        {
            DocForm.getInst().showFormDailog(
                Lab.getInst(_appointmentId, _patientId, _patientName, _patientAge, _patientGender));
        }
    }
}
