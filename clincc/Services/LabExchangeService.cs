using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using clincc.Models;

namespace clincc.Services
{
    /// <summary>ملخص نتيجة عملية استيراد ملفات نتائج الفحوصات من المختبر الخارجي</summary>
    public class LabExchangeResultSummary
    {
        public int ImportedCount { get; set; }
        public int SkippedCount { get; set; }
        public List<string> Messages { get; set; } = new List<string>();
    }

    // هياكل JSON المصدّرة (طلبات الفحوصات)
    public class LabRequestPayload
    {
        public string requestCode { get; set; }
        public string sentAt { get; set; }
        public LabPatientPayload patient { get; set; }
        public LabDoctorPayload doctor { get; set; }
        public string notes { get; set; }
        public List<LabTestPayload> tests { get; set; } = new List<LabTestPayload>();
    }

    public class LabPatientPayload
    {
        public int patientId { get; set; }
        public string fullName { get; set; }
        public int age { get; set; }
        public string gender { get; set; }
    }

    public class LabDoctorPayload
    {
        public int doctorId { get; set; }
        public string fullName { get; set; }
    }

    public class LabTestPayload
    {
        public string testCode { get; set; }
        public string testName { get; set; }
    }

    // هياكل JSON المستوردة (نتائج الفحوصات الواردة من المختبر)
    public class LabResultPayload
    {
        public string requestCode { get; set; }
        public string completedAt { get; set; }
        public string labName { get; set; }
        public List<LabResultItemPayload> results { get; set; } = new List<LabResultItemPayload>();
    }

    public class LabResultItemPayload
    {
        public string testCode { get; set; }
        public string testName { get; set; }
        public string value { get; set; }
        public string unit { get; set; }
        public string normalRange { get; set; }
        public string status { get; set; }
        public string notes { get; set; }
    }

    /// <summary>
    /// خدمة تبادل ملفات JSON بترميز UTF-8 مع خدمة المختبر الخارجية
    /// تقوم بتصدير الطلبات في مجلد requests واستيراد النتائج من مجلد results
    /// </summary>
    public class LabExchangeService
    {
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        /// <summary>المجلد الأساسي لتبادل ملفات المختبر (قابل للتعديل من App.config)</summary>
        public string BaseFolder
        {
            get
            {
                string configured = ConfigurationManager.AppSettings["LabExchangeFolder"];
                return string.IsNullOrWhiteSpace(configured) ? @"C:\ClinicLabExchange" : configured.Trim();
            }
        }

        public string RequestsFolder => Path.Combine(BaseFolder, "requests");
        public string ResultsFolder => Path.Combine(BaseFolder, "results");
        public string ProcessedFolder => Path.Combine(ResultsFolder, "processed");

        /// <summary>التأكد من وجود المجلدات المطلوبة لتبادل الملفات وإنشاؤها إن لم تكن موجودة</summary>
        public void EnsureFolders()
        {
            Directory.CreateDirectory(RequestsFolder);
            Directory.CreateDirectory(ResultsFolder);
            Directory.CreateDirectory(ProcessedFolder);
        }

        /// <summary>تصدير طلب الفحوصات الطبية إلى ملف JSON بترميز UTF-8 داخل مجلد requests</summary>
        public string ExportRequest(LabRequestPayload payload)
        {
            EnsureFolders();
            string fileName = "REQ_" + payload.requestCode + ".json";
            string fullPath = Path.Combine(RequestsFolder, fileName);
            string json = _serializer.Serialize(payload);
            File.WriteAllText(fullPath, json, new UTF8Encoding(false));
            return fullPath;
        }

        /// <summary>
        /// فحص مجلد results وقراءة جميع ملفات JSON الواردة وتحديث نتائج الطلب في SQL Server
        /// ثم نقل الملف المعالج إلى مجلد processed لمنع تكرار الاستيراد
        /// </summary>
        public LabExchangeResultSummary ImportPendingResults()
        {
            EnsureFolders();
            var summary = new LabExchangeResultSummary();
            string[] files = Directory.GetFiles(ResultsFolder, "*.json", SearchOption.TopDirectoryOnly);

            foreach (string file in files)
            {
                try
                {
                    // قراءة الملف بترميز UTF-8 للحفاظ على النصوص العربية
                    string json = File.ReadAllText(file, Encoding.UTF8);
                    var payload = _serializer.Deserialize<LabResultPayload>(json);
                    if (payload == null || string.IsNullOrWhiteSpace(payload.requestCode))
                    {
                        summary.SkippedCount++;
                        summary.Messages.Add($"تم تجاهل الملف (بنية غير صالحة): {Path.GetFileName(file)}");
                        continue;
                    }

                    // مطابقة رمز الطلب المرجعي مع السجل الموجود في قاعدة البيانات
                    int? requestId = LabRequestModel.GetIdByCode(payload.requestCode);
                    if (!requestId.HasValue)
                    {
                        summary.SkippedCount++;
                        summary.Messages.Add($"لم يتم العثور على الطلب: {payload.requestCode}");
                        continue;
                    }

                    // حفظ نتائج كل فحص في جدول LabRequestItems
                    if (payload.results != null)
                    {
                        foreach (var item in payload.results)
                        {
                            LabRequestItemModel.ApplyResult(
                                requestId.Value,
                                item.testCode ?? string.Empty,
                                item.testName ?? string.Empty,
                                item.value ?? string.Empty,
                                item.unit ?? string.Empty,
                                item.normalRange ?? string.Empty,
                                item.status ?? "طبيعي",
                                item.notes ?? string.Empty);
                        }
                    }

                    DateTime completedAt;
                    if (!DateTime.TryParse(payload.completedAt, out completedAt))
                    {
                        completedAt = DateTime.Now;
                    }

                    // أرشفة ملف النتيجة بعد استيراده بنجاح
                    string archivePath = Path.Combine(
                        ProcessedFolder,
                        Path.GetFileNameWithoutExtension(file) + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".json");
                    File.Move(file, archivePath);

                    // تحديث حالة طلب الفحص إلى مكتمل
                    LabRequestModel.MarkCompleted(requestId.Value, completedAt, archivePath);
                    summary.ImportedCount++;
                    summary.Messages.Add($"تم استيراد نتيجة الطلب: {payload.requestCode}");
                }
                catch (Exception ex)
                {
                    summary.SkippedCount++;
                    summary.Messages.Add($"خطأ أثناء قراءة {Path.GetFileName(file)}: {ex.Message}");
                }
            }

            return summary;
        }
    }
}
