-- =====================================================================
-- قاعدة بيانات مجمع العيادات (ClinicDB)
-- الترميز: Arabic_CI_AS لدعم اللغة العربية بشكل كامل داخل SQL Server
-- تشغيل السكربت: sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i ClinicDB.sql
-- =====================================================================

IF DB_ID(N'ClinicDB') IS NULL
BEGIN
    CREATE DATABASE [ClinicDB] COLLATE Arabic_CI_AS;
END
GO

USE [ClinicDB];
GO

-- التأكد من ترميز القاعدة عند إعادة التشغيل
IF (SELECT collation_name FROM sys.databases WHERE name = N'ClinicDB') <> N'Arabic_CI_AS'
BEGIN
    ALTER DATABASE [ClinicDB] COLLATE Arabic_CI_AS;
END
GO

-- 1. جدول العيادات
IF OBJECT_ID(N'dbo.Clinics', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clinics (
        ClinicId       INT IDENTITY(1,1) PRIMARY KEY,
        ClinicName     NVARCHAR(150) NOT NULL,
        Specialization NVARCHAR(150) NOT NULL,
        RoomNumber     NVARCHAR(30)  NULL,
        Phone          NVARCHAR(30)  NULL,
        IsActive       BIT           NOT NULL DEFAULT 1,
        CreatedAt      DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

-- 2. جدول المستخدمين / الموظفين / الأطباء
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId       INT IDENTITY(1,1) PRIMARY KEY,
        FullName     NVARCHAR(150) NOT NULL,
        Username     NVARCHAR(80)  NOT NULL UNIQUE,
        PasswordHash NVARCHAR(128) NOT NULL,
        Role         NVARCHAR(30)  NOT NULL CHECK (Role IN (N'مدير', N'طبيب', N'استقبال')),
        JobTitle     NVARCHAR(100) NULL,
        ClinicId     INT           NULL REFERENCES dbo.Clinics(ClinicId),
        Phone        NVARCHAR(30)  NULL,
        Email        NVARCHAR(150) NULL,
        HireDate     DATE          NOT NULL DEFAULT CAST(SYSDATETIME() AS DATE),
        IsActive     BIT           NOT NULL DEFAULT 1,
        CreatedAt    DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

-- 3. جدول المرضى
IF OBJECT_ID(N'dbo.Patients', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients (
        PatientId INT IDENTITY(1,1) PRIMARY KEY,
        FullName  NVARCHAR(150) NOT NULL,
        Gender    NVARCHAR(20)  NOT NULL CHECK (Gender IN (N'ذكر', N'أنثى')),
        BirthDate DATE          NOT NULL,
        Phone     NVARCHAR(30)  NOT NULL,
        Email     NVARCHAR(150) NULL,
        Address   NVARCHAR(250) NULL,
        CreatedAt DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

-- 4. جدول المواعيد
IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments (
        AppointmentId   INT IDENTITY(1,1) PRIMARY KEY,
        PatientId       INT           NOT NULL REFERENCES dbo.Patients(PatientId),
        DoctorId        INT           NOT NULL REFERENCES dbo.Users(UserId),
        ClinicId        INT           NOT NULL REFERENCES dbo.Clinics(ClinicId),
        AppointmentDate DATE          NOT NULL,
        AppointmentTime NVARCHAR(10)  NOT NULL,
        VisitType       NVARCHAR(50)  NOT NULL DEFAULT N'كشف عام',
        Reason          NVARCHAR(250) NULL,
        Notes           NVARCHAR(500) NULL,
        Status          NVARCHAR(30)  NOT NULL DEFAULT N'منتظر'
                        CHECK (Status IN (N'منتظر', N'قيد الفحص', N'مكتمل', N'ملغي')),
        CreatedBy       INT           NULL REFERENCES dbo.Users(UserId),
        CreatedAt       DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

-- 5. جدول التشخيصات الطبية
IF OBJECT_ID(N'dbo.Diagnoses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Diagnoses (
        DiagnosisId   INT IDENTITY(1,1) PRIMARY KEY,
        AppointmentId INT            NOT NULL REFERENCES dbo.Appointments(AppointmentId),
        DoctorId      INT            NOT NULL REFERENCES dbo.Users(UserId),
        PatientId     INT            NOT NULL REFERENCES dbo.Patients(PatientId),
        Symptoms      NVARCHAR(1000) NULL,
        DiagnosisText NVARCHAR(1000) NOT NULL,
        Prescription  NVARCHAR(1000) NULL,
        Notes         NVARCHAR(1000) NULL,
        CreatedAt     DATETIME2      NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

-- 6. دليل الفحوصات المخبرية
IF OBJECT_ID(N'dbo.LabTestsCatalog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LabTestsCatalog (
        TestId      INT IDENTITY(1,1) PRIMARY KEY,
        TestCode    NVARCHAR(30)  NOT NULL UNIQUE,
        TestName    NVARCHAR(150) NOT NULL,
        Category    NVARCHAR(100) NULL,
        NormalRange NVARCHAR(120) NULL,
        Unit        NVARCHAR(40)  NULL,
        IsActive    BIT           NOT NULL DEFAULT 1
    );
END
GO

-- 7. طلبات الفحوصات المرسلة للمختبر الخارجي
IF OBJECT_ID(N'dbo.LabRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LabRequests (
        RequestId        INT IDENTITY(1,1) PRIMARY KEY,
        RequestCode      NVARCHAR(40)  NOT NULL UNIQUE,
        AppointmentId    INT           NOT NULL REFERENCES dbo.Appointments(AppointmentId),
        PatientId        INT           NOT NULL REFERENCES dbo.Patients(PatientId),
        DoctorId         INT           NOT NULL REFERENCES dbo.Users(UserId),
        Status           NVARCHAR(30)  NOT NULL DEFAULT N'مرسل للمختبر'
                         CHECK (Status IN (N'مرسل للمختبر', N'مكتمل')),
        Notes            NVARCHAR(500) NULL,
        RequestFilePath  NVARCHAR(400) NULL,
        ResultFilePath   NVARCHAR(400) NULL,
        SentAt           DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        ResultReceivedAt DATETIME2     NULL
    );
END
GO

-- 8. بنود طلبات الفحوصات والنتائج
IF OBJECT_ID(N'dbo.LabRequestItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LabRequestItems (
        ItemId       INT IDENTITY(1,1) PRIMARY KEY,
        RequestId    INT           NOT NULL REFERENCES dbo.LabRequests(RequestId) ON DELETE CASCADE,
        TestId       INT           NULL REFERENCES dbo.LabTestsCatalog(TestId),
        TestCode     NVARCHAR(30)  NOT NULL,
        TestName     NVARCHAR(150) NOT NULL,
        ResultValue  NVARCHAR(200) NULL,
        Unit         NVARCHAR(40)  NULL,
        NormalRange  NVARCHAR(120) NULL,
        ResultStatus NVARCHAR(30)  NOT NULL DEFAULT N'قيد الانتظار'
                     CHECK (ResultStatus IN (N'قيد الانتظار', N'طبيعي', N'مرتفع', N'منخفض')),
        ResultNotes  NVARCHAR(500) NULL
    );
END
GO

-- 9. جدول طلبات الإجازة
IF OBJECT_ID(N'dbo.LeaveRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LeaveRequests (
        LeaveId    INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeId INT           NOT NULL REFERENCES dbo.Users(UserId),
        LeaveType  NVARCHAR(50)  NOT NULL CHECK (LeaveType IN (N'سنوية', N'مرضية', N'اضطرارية')),
        StartDate  DATE          NOT NULL,
        EndDate    DATE          NOT NULL,
        DaysCount  INT           NOT NULL,
        Reason     NVARCHAR(500) NULL,
        Status     NVARCHAR(30)  NOT NULL DEFAULT N'مسجل',
        CreatedAt  DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

-- =====================================================================
-- البيانات الأولية التجريبية (Seed Data) باللغة العربية
-- كلمة المرور الافتراضية لجميع الحسابات التجريبية: 1234
-- =====================================================================
DECLARE @DefaultHash NVARCHAR(128) = CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', '1234'), 2);

IF NOT EXISTS (SELECT 1 FROM dbo.Clinics)
BEGIN
    INSERT INTO dbo.Clinics (ClinicName, Specialization, RoomNumber, Phone)
    VALUES
        (N'عيادة الباطنية',      N'أمراض باطنية وعامة',     N'101', N'04-210101'),
        (N'عيادة الأطفال',       N'طب الأطفال وحديثي الولادة', N'102', N'04-210102'),
        (N'عيادة العظام',        N'جراحة العظام والمفاصل',  N'201', N'04-210201'),
        (N'عيادة الجلدية',       N'الأمراض الجلدية',         N'202', N'04-210202');
END
GO

DECLARE @DefaultHash2 NVARCHAR(128) = CONVERT(NVARCHAR(128), HASHBYTES('SHA2_256', '1234'), 2);
DECLARE @InternalId INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة الباطنية');
DECLARE @PedsId     INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة الأطفال');
DECLARE @OrthoId    INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة العظام');

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role, JobTitle, ClinicId, Phone, Email)
    VALUES
        (N'أ. خالد المنصور',   N'admin',     @DefaultHash2, N'مدير',     N'مدير المجمع الطبي',    NULL,        N'770000101', N'admin@clinic.local'),
        (N'د. أحمد الحميري',   N'dr.ahmed',  @DefaultHash2, N'طبيب',     N'استشاري باطنية',       @InternalId, N'770000201', N'ahmed@clinic.local'),
        (N'د. سارة العتيبي',   N'dr.sara',   @DefaultHash2, N'طبيب',     N'أخصائية أطفال',        @PedsId,     N'770000202', N'sara@clinic.local'),
        (N'د. محمد الصلاحي',   N'dr.moh',    @DefaultHash2, N'طبيب',     N'أخصائي عظام ومفاصل',   @OrthoId,    N'770000203', N'mohammed@clinic.local'),
        (N'أ. ريم القاضي',     N'reception', @DefaultHash2, N'استقبال',  N'موظفة استقبال وحجوزات', NULL,       N'770000301', N'reception@clinic.local');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Patients)
BEGIN
    INSERT INTO dbo.Patients (FullName, Gender, BirthDate, Phone, Email, Address)
    VALUES
        (N'علي محمد قاسم',      N'ذكر',  '1998-05-12', N'773776771', N'ali.qasem@mail.com',     N'تعز - الحوبان'),
        (N'قاسم عبدالله سعيد',  N'ذكر',  '1991-09-20', N'773776772', N'qasem.s@mail.com',       N'تعز - التحرير الأسفل'),
        (N'نور الهدى صالح',     N'أنثى', '2002-01-15', N'773776773', N'noor.saleh@mail.com',    N'تعز - جمال'),
        (N'مصطفى حسن علي',      N'ذكر',  '1985-11-03', N'773776774', N'mustafa.h@mail.com',     N'تعز - وادي القاضي'),
        (N'أمل عبدالرحمن ناصر', N'أنثى', '1996-07-28', N'773776775', N'amal.nasser@mail.com',   N'تعز - المسبح'),
        (N'يوسف نبيل الشرعبي',  N'ذكر',  '2018-03-10', N'773776776', N'yousef.parent@mail.com', N'تعز - الدحي');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LabTestsCatalog)
BEGIN
    INSERT INTO dbo.LabTestsCatalog (TestCode, TestName, Category, NormalRange, Unit)
    VALUES
        (N'CBC',   N'تعداد الدم الكامل',           N'أمراض الدم',     N'4.5 - 11.0',  N'10^9/L'),
        (N'FBS',   N'سكر الدم الصائم',             N'الكيمياء الحيوية', N'70 - 100',   N'mg/dL'),
        (N'HBA1C', N'السكر التراكمي',              N'الكيمياء الحيوية', N'4.0 - 5.6',  N'%'),
        (N'LIPID', N'ملف الدهون الكامل',           N'الكيمياء الحيوية', N'< 200',      N'mg/dL'),
        (N'TSH',   N'هرمون الغدة الدرقية',         N'الهرمونات',      N'0.4 - 4.0',   N'mIU/L'),
        (N'VITD',  N'فيتامين د (25-OH)',           N'الفيتامينات',    N'30 - 100',    N'ng/mL'),
        (N'CREAT', N'وظائف الكلى (كرياتينين)',     N'الكيمياء الحيوية', N'0.7 - 1.3',  N'mg/dL'),
        (N'ALT',   N'إنزيمات الكبد (ALT)',         N'الكيمياء الحيوية', N'7 - 56',     N'U/L'),
        (N'URINE', N'تحليل البول العام',           N'الفحوصات العامة', N'سلبي / طبيعي', N'-'),
        (N'CRP',   N'بروتين سي التفاعلي',          N'المناعة',        N'< 5.0',       N'mg/L');
END
GO

DECLARE @DrAhmed INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.ahmed');
DECLARE @DrSara  INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.sara');
DECLARE @DrMoh   INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.moh');
DECLARE @RecId   INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'reception');
DECLARE @C1      INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة الباطنية');
DECLARE @C2      INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة الأطفال');
DECLARE @C3      INT = (SELECT TOP 1 ClinicId FROM dbo.Clinics WHERE ClinicName = N'عيادة العظام');
DECLARE @Today   DATE = CAST(SYSDATETIME() AS DATE);

IF NOT EXISTS (SELECT 1 FROM dbo.Appointments)
BEGIN
    INSERT INTO dbo.Appointments (PatientId, DoctorId, ClinicId, AppointmentDate, AppointmentTime, VisitType, Reason, Notes, Status, CreatedBy)
    VALUES
        (1, @DrAhmed, @C1, @Today, N'08:00', N'كشف عام',  N'صداع متكرر وإرهاق',          N'لا يوجد',           N'منتظر',    @RecId),
        (2, @DrAhmed, @C1, @Today, N'08:30', N'متابعة',   N'متابعة ضغط الدم',            N'إحضار قراءات الأسبوع', N'مكتمل', @RecId),
        (3, @DrAhmed, @C1, @Today, N'09:00', N'كشف عام',  N'ألم في المعدة',              N'يفضل صائم للفحص',   N'قيد الفحص', @RecId),
        (4, @DrAhmed, @C1, @Today, N'09:30', N'متابعة',   N'مراجعة نتائج السكر',         N'لا يوجد',           N'منتظر',    @RecId),
        (5, @DrMoh,   @C3, @Today, N'10:00', N'استشارة',  N'ألم في أسفل الظهر',          N'لا يوجد',           N'منتظر',    @RecId),
        (6, @DrSara,  @C2, @Today, N'10:30', N'كشف عام',  N'ارتفاع حرارة خفيف',          N'مرافق ولي الأمر',   N'منتظر',    @RecId);
END
GO

DECLARE @AppDone INT = (SELECT TOP 1 AppointmentId FROM dbo.Appointments WHERE Status = N'مكتمل' ORDER BY AppointmentId);
DECLARE @DrA     INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.ahmed');

IF @AppDone IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Diagnoses)
BEGIN
    INSERT INTO dbo.Diagnoses (AppointmentId, DoctorId, PatientId, Symptoms, DiagnosisText, Prescription, Notes)
    VALUES
        (@AppDone, @DrA, 2, N'دوخة خفيفة وارتفاع بسيط في الضغط', N'ارتفاع ضغط الدم من الدرجة الأولى', N'أملوديبين 5 ملغ مرة يومياً صباحاً', N'تقليل الملح ومراجعة بعد أسبوعين');
END
GO

DECLARE @AppDone2 INT = (SELECT TOP 1 AppointmentId FROM dbo.Appointments WHERE Status = N'مكتمل' ORDER BY AppointmentId);
DECLARE @DrA2     INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.ahmed');

IF @AppDone2 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.LabRequests)
BEGIN
    DECLARE @TestCBC INT = (SELECT TestId FROM dbo.LabTestsCatalog WHERE TestCode = N'CBC');
    DECLARE @TestFBS INT = (SELECT TestId FROM dbo.LabTestsCatalog WHERE TestCode = N'FBS');

    INSERT INTO dbo.LabRequests (RequestCode, AppointmentId, PatientId, DoctorId, Status, Notes, SentAt, ResultReceivedAt)
    VALUES (N'LAB-SAMPLE-0001', @AppDone2, 2, @DrA2, N'مكتمل', N'فحص روتيني لمتابعة الضغط', DATEADD(HOUR, -2, SYSDATETIME()), SYSDATETIME());

    DECLARE @ReqId INT = SCOPE_IDENTITY();
    INSERT INTO dbo.LabRequestItems (RequestId, TestId, TestCode, TestName, ResultValue, Unit, NormalRange, ResultStatus, ResultNotes)
    VALUES
        (@ReqId, @TestCBC, N'CBC', N'تعداد الدم الكامل', N'7.2', N'10^9/L', N'4.5 - 11.0', N'طبيعي', N'نتيجة طبيعية'),
        (@ReqId, @TestFBS, N'FBS', N'سكر الدم الصائم',   N'112', N'mg/dL',  N'70 - 100',   N'مرتفع', N'يرجى إعادة الفحص بعد أسبوعين');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LeaveRequests)
BEGIN
    DECLARE @DrS INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'dr.sara');
    INSERT INTO dbo.LeaveRequests (EmployeeId, LeaveType, StartDate, EndDate, DaysCount, Reason, Status)
    VALUES (@DrS, N'سنوية', DATEADD(DAY, 5, CAST(SYSDATETIME() AS DATE)), DATEADD(DAY, 7, CAST(SYSDATETIME() AS DATE)), 3, N'إجازة عائلية مجدولة', N'مسجل');
END
GO
