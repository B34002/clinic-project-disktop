using System;
using System.Collections.Generic;
using System.Data;
using clincc.Models;
using clincc.Services;

namespace clincc.Controllers
{
    /// <summary>
    /// Controller: إدارة طلبات الفحوصات المخبرية والتبادل الخارجي عبر JSON
    /// </summary>
    public class LabController
    {
        private readonly LabExchangeService _exchangeService = new LabExchangeService();

        public string ExchangeFolder => _exchangeService.BaseFolder;
        public string RequestsFolder => _exchangeService.RequestsFolder;
        public string ResultsFolder => _exchangeService.ResultsFolder;

        public DataTable GetCatalog() => LabTestCatalogModel.GetActiveCatalog();

        public DataTable GetRequestsByDoctor(int doctorId, string statusFilter = null)
        {
            return LabRequestModel.GetByDoctor(doctorId, statusFilter);
        }

        public DataTable GetRequestItems(int requestId)
        {
            return LabRequestItemModel.GetByRequestId(requestId);
        }

        public string SendLabRequest(int appointmentId, int patientId, string patientName,
            int patientAge, string patientGender, int doctorId, string doctorName,
            string notes, List<LabRequestItemModel> items, out string filePath)
        {
            string code = LabRequestModel.GenerateCode();
            var payload = new LabRequestPayload
            {
                requestCode = code,
                sentAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                patient = new LabPatientPayload
                {
                    patientId = patientId,
                    fullName = patientName,
                    age = patientAge,
                    gender = patientGender
                },
                doctor = new LabDoctorPayload
                {
                    doctorId = doctorId,
                    fullName = doctorName
                },
                notes = notes ?? string.Empty
            };

            foreach (var item in items)
            {
                payload.tests.Add(new LabTestPayload
                {
                    testCode = item.TestCode,
                    testName = item.TestName
                });
            }

            filePath = _exchangeService.ExportRequest(payload);

            var request = new LabRequestModel
            {
                RequestCode = code,
                AppointmentId = appointmentId,
                PatientId = patientId,
                DoctorId = doctorId,
                Notes = notes ?? string.Empty,
                RequestFilePath = filePath
            };
            request.CreateWithItems(items);
            return code;
        }

        public LabExchangeResultSummary SyncResultsFromLab()
        {
            return _exchangeService.ImportPendingResults();
        }
    }
}
