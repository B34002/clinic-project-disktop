-- =====================================================================
-- بيانات إضافية شاملة لضمان ظهور مرضى ومواعيد وتشخيصات وطلبات مختبر لجميع الأطباء
-- =====================================================================
USE [ClinicDB];
GO

DECLARE @RecId   INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'reception');
DECLARE @DrAhmed INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.ahmed');
DECLARE @DrSara  INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.sara');
DECLARE @DrMoh   INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.moh');
DECLARE @C1      INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة الباطنية');
DECLARE @C2      INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة الأطفال');
DECLARE @C3      INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة العظام');
DECLARE @Today   DATE = CAST(SYSDATETIME() AS DATE);

-- إضافة مرضى إضافيين إن لم يكونوا موجودين
IF NOT EXISTS (SELECT 1 FROM dbo.Patients WHERE FullName = N'خالد عبدالقادر المقطري')
BEGIN
    INSERT INTO dbo.Patients (FullName, Gender, BirthDate, Phone, Email, Address)
    VALUES
        (N'خالد عبدالقادر المقطري', N'ذكر',  '1988-04-14', N'771122331', N'khaled.m@mail.com',  N'تعز - شارع جمال'),
        (N'مريم سعيد غالب',        N'أنثى', '2016-08-22', N'771122332', N'maryam.p@mail.com',  N'تعز - الحصبة'),
        (N'طارق محمد الشيباني',    N'ذكر',  '1979-12-05', N'771122333', N'tareq.sh@mail.com',  N'تعز - صالة'),
        (N'لينا عادل الحسام',      N'أنثى', '2019-06-18', N'771122334', N'lina.p@mail.com',    N'تعز - المسبح'),
        (N'عبدالله فؤاد العليمي',  N'ذكر',  '1994-02-27', N'771122335', N'abdullah.f@mail.com',N'تعز - التحرير');
END

DECLARE @P1 INT = (SELECT TOP 1 PatientId FROM dbo.Patients WHERE FullName = N'خالد عبدالقادر المقطري');
DECLARE @P2 INT = (SELECT TOP 1 PatientId FROM dbo.Patients WHERE FullName = N'مريم سعيد غالب');
DECLARE @P3 INT = (SELECT TOP 1 PatientId FROM dbo.Patients WHERE FullName = N'طارق محمد الشيباني');
DECLARE @P4 INT = (SELECT TOP 1 PatientId FROM dbo.Patients WHERE FullName = N'لينا عادل الحسام');
DECLARE @P5 INT = (SELECT TOP 1 PatientId FROM dbo.Patients WHERE FullName = N'عبدالله فؤاد العليمي');

-- التأكد من وجود مواعيد متعددة لجميع الأطباء اليوم (لإثراء الواجهات والمخططات)
IF @DrSara IS NOT NULL AND @P2 IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM dbo.Appointments WHERE DoctorId = @DrSara AND PatientId = @P2 AND AppointmentDate = @Today)
BEGIN
    INSERT INTO dbo.Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, AppointmentTime, VisitType, Reason, Notes, Status, CreatedBy)
    VALUES
        (@P2, @DrSara, @C2, @Today, N'09:00', N'كشف عام',  N'سعال وارتفاع حرارة',      N'مرافق الأم',         N'مكتمل',    @RecId),
        (@P4, @DrSara, @C2, @Today, N'11:00', N'متابعة',   N'متابعة لقاحات الطفل',     N'إحضار كرت التطعيم',  N'قيد الفحص', @RecId),
        (1,   @DrSara, @C2, @Today, N'11:30', N'استشارة',  N'استشارة تغذية للأطفال',   N'لا يوجد',            N'منتظر',    @RecId),
        (3,   @DrSara, @C2, DATEADD(DAY, -1, @Today), N'10:00', N'كشف عام', N'فحص دوري', N'لا يوجد', N'ملغي', @RecId);
END

IF @DrMoh IS NOT NULL AND @P3 IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM dbo.Appointments WHERE DoctorId = @DrMoh AND PatientId = @P3 AND AppointmentDate = @Today)
BEGIN
    INSERT INTO dbo.Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, AppointmentTime, VisitType, Reason, Notes, Status, CreatedBy)
    VALUES
        (@P3, @DrMoh, @C3, @Today, N'09:30', N'كشف عام',  N'آلام في الركبة اليمنى',     N'إحضار أشعة سابقة',   N'مكتمل',    @RecId),
        (@P1, @DrMoh, @C3, @Today, N'10:30', N'متابعة',   N'متابعة التهاب الكتف',       N'لا يوجد',            N'قيد الفحص', @RecId),
        (@P5, @DrMoh, @C3, @Today, N'11:30', N'استشارة',  N'إصابة رياضية خفيفة',        N'لا يوجد',            N'منتظر',    @RecId),
        (4,   @DrMoh, @C3, DATEADD(DAY, -2, @Today), N'16:00', N'متابعة', N'مراجعة جبيرة', N'لا يوجد', N'ملغي', @RecId);
END

IF @DrAhmed IS NOT NULL AND @P1 IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM dbo.Appointments WHERE DoctorId = @DrAhmed AND PatientId = @P1 AND AppointmentDate = @Today)
BEGIN
    INSERT INTO dbo.Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, AppointmentTime, VisitType, Reason, Notes, Status, CreatedBy)
    VALUES
        (@P1, @DrAhmed, @C1, @Today, N'10:00', N'كشف عام', N'ألم في الصدر وخفقان', N'فحص تخطيط قلب', N'منتظر', @RecId),
        (@P5, @DrAhmed, @C1, @Today, N'10:30', N'متابعة',  N'مراجعة تحاليل الدهون', N'صائم 12 ساعة',   N'قيد الفحص', @RecId);
END

-- إضافة طلبات مختبر تجريبية لباقي الأطباء أيضاً
DECLARE @AppSara INT = (SELECT TOP 1 AppointmentId FROM dbo.Appointments WHERE DoctorId = @DrSara AND Status = N'مكتمل' ORDER BY AppointmentId DESC);
DECLARE @AppMoh  INT = (SELECT TOP 1 AppointmentId FROM dbo.Appointments WHERE DoctorId = @DrMoh AND Status = N'مكتمل' ORDER BY AppointmentId DESC);
DECLARE @TCBC INT = (SELECT TestId FROM dbo.LabTestsCatalog WHERE TestCode = N'CBC');
DECLARE @TCRP INT = (SELECT TestId FROM dbo.LabTestsCatalog WHERE TestCode = N'CRP');
DECLARE @TVIT INT = (SELECT TestId FROM dbo.LabTestsCatalog WHERE TestCode = N'VITD');

IF @AppSara IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.LabRequests WHERE RequestCode = N'LAB-SARA-0001')
BEGIN
    INSERT INTO dbo.LabRequests (RequestCode, AppointmentId, PatientId, DoctorId, Status, Notes, SentAt, ResultReceivedAt)
    VALUES (N'LAB-SARA-0001', @AppSara, @P2, @DrSara, N'مكتمل', N'فحص التهابات أطفال', DATEADD(HOUR, -3, SYSDATETIME()), SYSDATETIME());
    DECLARE @RS INT = SCOPE_IDENTITY();
    INSERT INTO dbo.LabRequestItems (RequestId, TestId, TestCode, TestName, ResultValue, Unit, NormalRange, ResultStatus, ResultNotes)
    VALUES
        (@RS, @TCBC, N'CBC', N'تعداد الدم الكامل', N'9.1', N'10^9/L', N'4.5 - 11.0', N'طبيعي', N'طبيعي'),
        (@RS, @TCRP, N'CRP', N'بروتين سي التفاعلي', N'7.4', N'mg/L', N'< 5.0', N'مرتفع', N'يوجد التهاب خفيف');
END

IF @AppMoh IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.LabRequests WHERE RequestCode = N'LAB-MOH-0001')
BEGIN
    INSERT INTO dbo.LabRequests (RequestCode, AppointmentId, PatientId, DoctorId, Status, Notes, SentAt)
    VALUES (N'LAB-MOH-0001', @AppMoh, @P3, @DrMoh, N'مرسل للمختبر', N'فحص فيتامين د للمفاصل', DATEADD(MINUTE, -45, SYSDATETIME()));
    DECLARE @RM INT = SCOPE_IDENTITY();
    INSERT INTO dbo.LabRequestItems (RequestId, TestId, TestCode, TestName, ResultStatus)
    VALUES (@RM, @TVIT, N'VITD', N'فيتامين د (25-OH)', N'قيد الانتظار');
END
GO
