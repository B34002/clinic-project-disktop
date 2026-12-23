using System;
using System.Data;
using clincc.Core;
using clincc.Models;

namespace clincc.Controllers
{
    /// <summary>
    /// Controller: تنسيق عمليات الاستقبال وحجز واستعراض المواعيد عبر طبقة Models مباشرةً
    /// </summary>
    public class ReceptionController
    {
        public DataRow GetTodaySummary() => AppointmentModel.GetReceptionSummary();

        public DataTable GetAppointments(DateTime? date = null, int? doctorId = null,
            string status = null, string search = null)
        {
            return AppointmentModel.GetList(date, doctorId, null, status, search);
        }

        public DataTable GetPatientsLookup() => PatientModel.GetLookup();

        public DataTable GetActiveClinicsLookup() => ClinicModel.GetActiveLookup();

        public DataTable GetDoctorsLookup(int? clinicId = null) => UserModel.GetDoctorsLookup(clinicId);

        public bool HasConflict(int doctorId, DateTime date, string time)
        {
            return AppointmentModel.HasConflict(doctorId, date, time);
        }

        public int RegisterPatientAndBook(PatientModel patient, AppointmentModel appointment)
        {
            int patientId = patient.Create();
            appointment.PatientId = patientId;
            appointment.CreatedBy = UserSession.UserId;
            return appointment.Create();
        }

        public int BookAppointment(AppointmentModel appointment)
        {
            appointment.CreatedBy = UserSession.UserId;
            return appointment.Create();
        }

        public void CancelAppointment(int appointmentId)
        {
            AppointmentModel.UpdateStatus(appointmentId, "ملغي");
        }
    }
}
