using System;
using System.Data;
using clincc.Models;

namespace clincc.Controllers
{
    /// <summary>
    /// Controller: تنسيق عمليات المدير (التقارير، العيادات، الموظفين، الإجازات) عبر طبقة Models
    /// </summary>
    public class ManagerController
    {
        public DataRow GetDashboardSummary(DateTime fromDate, DateTime toDate)
        {
            return ClinicModel.GetDashboardSummary(fromDate, toDate);
        }

        public DataTable GetClinicAppointmentsReport(DateTime fromDate, DateTime toDate)
        {
            return ClinicModel.GetAppointmentsReport(fromDate, toDate);
        }

        public DataTable GetDoctorPerformanceReport(DateTime fromDate, DateTime toDate)
        {
            return UserModel.GetDoctorPerformanceReport(fromDate, toDate);
        }

        public DataTable GetAppointmentsStatusSummary(DateTime fromDate, DateTime toDate)
        {
            return AppointmentModel.GetStatusSummary(fromDate, toDate);
        }

        public DataTable GetClinics() => ClinicModel.GetAll();

        public DataTable GetActiveClinicsLookup() => ClinicModel.GetActiveLookup();

        public int AddClinic(ClinicModel clinic) => clinic.Create();

        public DataTable GetEmployees() => UserModel.GetAll();

        public DataTable GetEmployeesLookup() => UserModel.GetEmployeesLookup();

        public bool UsernameExists(string username) => UserModel.UsernameExists(username);

        public int AddEmployee(UserModel user) => user.Create();

        public DataTable GetLeaveRequests() => LeaveRequestModel.GetAll();

        public int AddLeaveRequest(LeaveRequestModel leave) => leave.Create();
    }
}
