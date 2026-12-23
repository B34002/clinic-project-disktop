using System;
using System.Data;
using clincc.Models;

namespace clincc.Controllers
{
    /// <summary>
    /// Controller: تنسيق عمليات الطبيب (المواعيد، تفاصيل المريض، التشخيص) عبر طبقة Models
    /// </summary>
    public class DoctorController
    {
        public DataRow GetDoctorSummary(int doctorId) => AppointmentModel.GetDoctorSummary(doctorId);

        public DataTable GetDoctorAppointments(int doctorId, DateTime? date = null,
            string status = null, string search = null)
        {
            return AppointmentModel.GetList(date, doctorId, null, status, search);
        }

        public DataRow GetAppointmentDetails(int appointmentId) => AppointmentModel.GetDetails(appointmentId);

        public DataRow GetLatestDiagnosis(int appointmentId) => DiagnosisModel.GetLatestForAppointment(appointmentId);

        public int SaveDiagnosis(DiagnosisModel diagnosis, bool markCompleted)
        {
            return diagnosis.Save(markCompleted);
        }

        public void MarkInProgress(int appointmentId)
        {
            AppointmentModel.UpdateStatus(appointmentId, "قيد الفحص");
        }
    }
}
