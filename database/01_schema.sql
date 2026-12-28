-- Creates SCHOOLMANAGEMENTDB and its tables. Stops without changes if the database already exists.
USE master;
GO
IF DB_ID(N'SCHOOLMANAGEMENTDB') IS NOT NULL
BEGIN
    RAISERROR(N'SCHOOLMANAGEMENTDB already exists. Nothing was changed.', 16, 1);
    SET NOEXEC ON;
END;
GO
CREATE DATABASE [SCHOOLMANAGEMENTDB];
GO
USE [SCHOOLMANAGEMENTDB];
GO

CREATE TABLE dbo.[AcademicCalendarEvents]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [AcademicYearId] INT NOT NULL,
    [Title] NVARCHAR(150) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [EventDate] DATE NOT NULL,
    [EventType] NVARCHAR(30) NOT NULL CONSTRAINT [DF_AcademicCalendarEvents_EventType] DEFAULT ('General'),
    CONSTRAINT [PK_AcademicCalendarEvents] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[AcademicYears]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [YearName] NVARCHAR(20) NOT NULL,
    [StartDate] DATE NOT NULL,
    [EndDate] DATE NOT NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_AcademicYears_IsActive] DEFAULT ((0)),
    CONSTRAINT [PK_AcademicYears] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Announcements]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [Title] NVARCHAR(150) NOT NULL,
    [Body] NVARCHAR(MAX) NOT NULL,
    [AudienceType] NVARCHAR(20) NOT NULL CONSTRAINT [DF_Announcements_AudienceType] DEFAULT ('AllParents'),
    [ClassId] INT NULL,
    [PublishedAt] DATETIME2(7) NULL,
    [CreatedByStaffId] INT NULL,
    [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_Announcements_CreatedAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_Announcements] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Assessments]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [ExamId] INT NOT NULL,
    [SubjectId] INT NOT NULL,
    [ClassId] INT NOT NULL,
    [MaxMarks] DECIMAL(6,2) NOT NULL CONSTRAINT [DF_Assessments_MaxMarks] DEFAULT ((100)),
    [AssessmentDate] DATE NULL,
    CONSTRAINT [PK_Assessments] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Classes]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [ClassName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_Classes] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Exams]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [TermId] INT NOT NULL,
    [ExamName] NVARCHAR(100) NOT NULL,
    [ExamType] NVARCHAR(30) NOT NULL CONSTRAINT [DF_Exams_ExamType] DEFAULT ('Written'),
    [StartDate] DATE NOT NULL,
    [EndDate] DATE NOT NULL,
    CONSTRAINT [PK_Exams] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[FeeDiscounts]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [InvoiceId] INT NOT NULL,
    [DiscountType] NVARCHAR(50) NOT NULL,
    [Amount] DECIMAL(12,2) NOT NULL,
    [Reason] NVARCHAR(255) NULL,
    [ApprovedByStaffId] INT NULL,
    [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_FeeDiscounts_CreatedAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_FeeDiscounts] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[FeePayments]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [InvoiceId] INT NOT NULL,
    [Amount] DECIMAL(12,2) NOT NULL,
    [PaymentMethod] NVARCHAR(30) NOT NULL,
    [ReferenceNumber] NVARCHAR(100) NULL,
    [ReceivedByStaffId] INT NULL,
    [PaidAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_FeePayments_PaidAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_FeePayments] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[FeeStructures]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [ClassId] INT NOT NULL,
    [AcademicYearId] INT NOT NULL,
    [TermId] INT NULL,
    [FeeCategory] NVARCHAR(50) NOT NULL,
    [Amount] DECIMAL(12,2) NOT NULL,
    CONSTRAINT [PK_FeeStructures] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[GradingScale]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [GradeName] NVARCHAR(10) NOT NULL,
    [MinPercent] DECIMAL(5,2) NOT NULL,
    [MaxPercent] DECIMAL(5,2) NOT NULL,
    [GradePoint] DECIMAL(4,2) NULL,
    [Remark] NVARCHAR(50) NULL,
    CONSTRAINT [PK_GradingScale] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Guardians]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Phone] NVARCHAR(30) NULL,
    [Email] NVARCHAR(150) NULL,
    [Address] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Guardians] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[InvoiceLines]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [InvoiceId] INT NOT NULL,
    [FeeStructureId] INT NULL,
    [Description] NVARCHAR(255) NOT NULL,
    [Amount] DECIMAL(12,2) NOT NULL,
    CONSTRAINT [PK_InvoiceLines] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Marks]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [AssessmentId] INT NOT NULL,
    [StudentId] INT NOT NULL,
    [MarksObtained] DECIMAL(6,2) NOT NULL,
    [Remarks] NVARCHAR(255) NULL,
    [EnteredByStaffId] INT NULL,
    [EnteredAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_Marks_EnteredAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_Marks] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[MessageLog]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [RecipientType] NVARCHAR(20) NOT NULL,
    [RecipientId] INT NOT NULL,
    [Channel] NVARCHAR(20) NOT NULL,
    [MessageBody] NVARCHAR(MAX) NOT NULL,
    [SentAt] DATETIME2(7) NULL,
    [Status] NVARCHAR(20) NOT NULL CONSTRAINT [DF_MessageLog_Status] DEFAULT ('Pending'),
    CONSTRAINT [PK_MessageLog] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Roles]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [Descript] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_Roles_Descript] UNIQUE ([Descript])
);
GO

CREATE TABLE dbo.[Rooms]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [RoomName] NVARCHAR(50) NOT NULL,
    [Capacity] INT NULL,
    CONSTRAINT [PK_Rooms] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[SchoolProfile]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [SchoolName] NVARCHAR(150) NOT NULL,
    [Address] NVARCHAR(255) NULL,
    [Phone] NVARCHAR(30) NULL,
    [Email] NVARCHAR(150) NULL,
    [LogoUrl] NVARCHAR(255) NULL,
    CONSTRAINT [PK_SchoolProfile] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Sections]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [ClassId] INT NOT NULL,
    [SectionName] NVARCHAR(20) NOT NULL,
    CONSTRAINT [PK_Sections] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Staff]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [Phone] NVARCHAR(30) NULL,
    [Email] NVARCHAR(150) NULL,
    [RoleId] INT NOT NULL,
    [HireDate] DATE NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_Staff_IsActive] DEFAULT ((1)),
    [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_Staff_CreatedAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_Staff] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[StaffAttendance]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StaffId] INT NOT NULL,
    [AttendanceDate] DATE NOT NULL,
    [Status] NVARCHAR(20) NOT NULL,
    [CheckInTime] TIME(7) NULL,
    [CheckOutTime] TIME(7) NULL,
    [Remarks] NVARCHAR(255) NULL,
    CONSTRAINT [PK_StaffAttendance] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_StaffAttendance_StaffId_AttendanceDate] UNIQUE ([StaffId], [AttendanceDate])
);
GO

CREATE TABLE dbo.[StudentAttendance]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StudentId] INT NOT NULL,
    [ClassId] INT NOT NULL,
    [SectionId] INT NULL,
    [AttendanceDate] DATE NOT NULL,
    [Status] NVARCHAR(20) NOT NULL,
    [RecordedByStaffId] INT NULL,
    [Remarks] NVARCHAR(255) NULL,
    CONSTRAINT [PK_StudentAttendance] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_StudentAttendance_StudentId_AttendanceDate] UNIQUE ([StudentId], [AttendanceDate])
);
GO

CREATE TABLE dbo.[StudentDocuments]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StudentId] INT NOT NULL,
    [DocumentType] NVARCHAR(50) NOT NULL,
    [FileName] NVARCHAR(255) NOT NULL,
    [FilePath] NVARCHAR(500) NOT NULL,
    [UploadedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_StudentDocuments_UploadedAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_StudentDocuments] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[StudentGuardians]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StudentId] INT NOT NULL,
    [GuardianId] INT NOT NULL,
    [RelationshipType] NVARCHAR(30) NOT NULL,
    [IsPrimaryContact] BIT NOT NULL CONSTRAINT [DF_StudentGuardians_IsPrimaryContact] DEFAULT ((0)),
    CONSTRAINT [PK_StudentGuardians] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[StudentInvoices]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StudentId] INT NOT NULL,
    [TermId] INT NOT NULL,
    [InvoiceDate] DATE NOT NULL CONSTRAINT [DF_StudentInvoices_InvoiceDate] DEFAULT (CONVERT([date],sysutcdatetime())),
    [DueDate] DATE NULL,
    [Status] NVARCHAR(20) NOT NULL CONSTRAINT [DF_StudentInvoices_Status] DEFAULT ('Open'),
    [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_StudentInvoices_CreatedAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_StudentInvoices] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Students]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StudentCode] NVARCHAR(20) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [DateOfBirth] DATE NULL,
    [Gender] NVARCHAR(10) NULL,
    [ClassId] INT NOT NULL,
    [SectionId] INT NULL,
    [AcademicYearId] INT NOT NULL,
    [EnrollmentDate] DATE NOT NULL,
    [Status] NVARCHAR(20) NOT NULL CONSTRAINT [DF_Students_Status] DEFAULT ('Active'),
    [PhotoUrl] NVARCHAR(255) NULL,
    [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_Students_CreatedAt] DEFAULT (sysutcdatetime()),
    CONSTRAINT [PK_Students] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_Students_StudentCode] UNIQUE ([StudentCode])
);
GO

CREATE TABLE dbo.[StudentTransfers]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StudentId] INT NOT NULL,
    [FromClassId] INT NULL,
    [ToClassId] INT NOT NULL,
    [TransferDate] DATE NOT NULL,
    [Reason] NVARCHAR(255) NULL,
    [RecordedByStaffId] INT NULL,
    CONSTRAINT [PK_StudentTransfers] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Subjects]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [SubjectName] NVARCHAR(100) NOT NULL,
    [SubjectCode] NVARCHAR(20) NULL,
    CONSTRAINT [PK_Subjects] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[TeacherSubjects]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StaffId] INT NOT NULL,
    [SubjectId] INT NOT NULL,
    CONSTRAINT [PK_TeacherSubjects] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[TeachingAssignments]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [StaffId] INT NOT NULL,
    [SubjectId] INT NOT NULL,
    [ClassId] INT NOT NULL,
    [SectionId] INT NULL,
    [AcademicYearId] INT NOT NULL,
    [TermId] INT NULL,
    CONSTRAINT [PK_TeachingAssignments] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Terms]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [AcademicYearId] INT NOT NULL,
    [TermName] NVARCHAR(30) NOT NULL,
    [StartDate] DATE NOT NULL,
    [EndDate] DATE NOT NULL,
    CONSTRAINT [PK_Terms] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Timetable]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [ClassId] INT NOT NULL,
    [SectionId] INT NULL,
    [SubjectId] INT NOT NULL,
    [StaffId] INT NOT NULL,
    [RoomId] INT NULL,
    [TermId] INT NOT NULL,
    [DayOfWeek] TINYINT NOT NULL,
    [StartTime] TIME(7) NOT NULL,
    [EndTime] TIME(7) NOT NULL,
    CONSTRAINT [PK_Timetable] PRIMARY KEY CLUSTERED ([ID])
);
GO

CREATE TABLE dbo.[Users]
(
    [ID] INT IDENTITY(1,1) NOT NULL,
    [Username] NVARCHAR(100) NOT NULL,
    [PasswordHash] NVARCHAR(255) NOT NULL,
    [StaffId] INT NULL,
    [RoleId] INT NOT NULL,
    [IsActive] BIT NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT ((1)),
    [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_Users_CreatedAt] DEFAULT (sysutcdatetime()),
    [FullName] VARCHAR(50) NULL,
    [Phone] VARCHAR(50) NULL,
    [Address] VARCHAR(50) NULL,
    [Connected] BIT NULL,
    [Enabled] BIT NOT NULL CONSTRAINT [DF_Users_Enabled] DEFAULT ((1)),
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [UQ_Users_Username] UNIQUE ([Username])
);
GO

CREATE INDEX [IX_AcademicCalendarEvents_Date] ON dbo.[AcademicCalendarEvents] ([EventDate]);
CREATE INDEX [IX_Assessments_ExamId] ON dbo.[Assessments] ([ExamId]);
CREATE INDEX [IX_Exams_TermId] ON dbo.[Exams] ([TermId]);
CREATE INDEX [IX_FeeDiscounts_InvoiceId] ON dbo.[FeeDiscounts] ([InvoiceId]);
CREATE INDEX [IX_FeePayments_InvoiceId] ON dbo.[FeePayments] ([InvoiceId]);
CREATE INDEX [IX_FeeStructures_ClassId] ON dbo.[FeeStructures] ([ClassId]);
CREATE INDEX [IX_InvoiceLines_InvoiceId] ON dbo.[InvoiceLines] ([InvoiceId]);
CREATE INDEX [IX_Marks_AssessmentId] ON dbo.[Marks] ([AssessmentId]);
CREATE INDEX [IX_Marks_StudentId] ON dbo.[Marks] ([StudentId]);
CREATE INDEX [IX_MessageLog_RecipientId] ON dbo.[MessageLog] ([RecipientId]);
CREATE INDEX [IX_Sections_ClassId] ON dbo.[Sections] ([ClassId]);
CREATE INDEX [IX_Staff_RoleId] ON dbo.[Staff] ([RoleId]);
CREATE INDEX [IX_StaffAttendance_Date] ON dbo.[StaffAttendance] ([AttendanceDate]);
CREATE INDEX [IX_StudentAttendance_Date] ON dbo.[StudentAttendance] ([AttendanceDate]);
CREATE INDEX [IX_StudentAttendance_ClassId] ON dbo.[StudentAttendance] ([ClassId]);
CREATE INDEX [IX_StudentDocuments_StudentId] ON dbo.[StudentDocuments] ([StudentId]);
CREATE INDEX [IX_StudentGuardians_StudentId] ON dbo.[StudentGuardians] ([StudentId]);
CREATE INDEX [IX_StudentGuardians_GuardianId] ON dbo.[StudentGuardians] ([GuardianId]);
CREATE INDEX [IX_StudentInvoices_StudentId] ON dbo.[StudentInvoices] ([StudentId]);
CREATE INDEX [IX_StudentInvoices_TermId] ON dbo.[StudentInvoices] ([TermId]);
CREATE INDEX [IX_Students_ClassId] ON dbo.[Students] ([ClassId]);
CREATE INDEX [IX_Students_Status] ON dbo.[Students] ([Status]);
CREATE INDEX [IX_Students_LastName] ON dbo.[Students] ([LastName]);
CREATE INDEX [IX_StudentTransfers_StudentId] ON dbo.[StudentTransfers] ([StudentId]);
CREATE INDEX [IX_TeacherSubjects_StaffId] ON dbo.[TeacherSubjects] ([StaffId]);
CREATE INDEX [IX_TeachingAssignments_StaffId] ON dbo.[TeachingAssignments] ([StaffId]);
CREATE INDEX [IX_TeachingAssignments_ClassId] ON dbo.[TeachingAssignments] ([ClassId]);
CREATE INDEX [IX_Terms_AcademicYearId] ON dbo.[Terms] ([AcademicYearId]);
CREATE INDEX [IX_Timetable_ClassId] ON dbo.[Timetable] ([ClassId]);
CREATE INDEX [IX_Timetable_StaffId] ON dbo.[Timetable] ([StaffId]);
ALTER TABLE dbo.[AcademicCalendarEvents] ADD CONSTRAINT [FK_AcademicCalendarEvents_AcademicYears_AcademicYearId] FOREIGN KEY ([AcademicYearId]) REFERENCES dbo.[AcademicYears] ([ID]);
ALTER TABLE dbo.[Announcements] ADD CONSTRAINT [FK_Announcements_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[Announcements] ADD CONSTRAINT [FK_Announcements_Staff_CreatedByStaffId] FOREIGN KEY ([CreatedByStaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[Assessments] ADD CONSTRAINT [FK_Assessments_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[Assessments] ADD CONSTRAINT [FK_Assessments_Exams_ExamId] FOREIGN KEY ([ExamId]) REFERENCES dbo.[Exams] ([ID]);
ALTER TABLE dbo.[Assessments] ADD CONSTRAINT [FK_Assessments_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES dbo.[Subjects] ([ID]);
ALTER TABLE dbo.[Exams] ADD CONSTRAINT [FK_Exams_Terms_TermId] FOREIGN KEY ([TermId]) REFERENCES dbo.[Terms] ([ID]);
ALTER TABLE dbo.[FeeDiscounts] ADD CONSTRAINT [FK_FeeDiscounts_Staff_ApprovedByStaffId] FOREIGN KEY ([ApprovedByStaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[FeeDiscounts] ADD CONSTRAINT [FK_FeeDiscounts_StudentInvoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES dbo.[StudentInvoices] ([ID]);
ALTER TABLE dbo.[FeePayments] ADD CONSTRAINT [FK_FeePayments_StudentInvoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES dbo.[StudentInvoices] ([ID]);
ALTER TABLE dbo.[FeePayments] ADD CONSTRAINT [FK_FeePayments_Staff_ReceivedByStaffId] FOREIGN KEY ([ReceivedByStaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[FeeStructures] ADD CONSTRAINT [FK_FeeStructures_AcademicYears_AcademicYearId] FOREIGN KEY ([AcademicYearId]) REFERENCES dbo.[AcademicYears] ([ID]);
ALTER TABLE dbo.[FeeStructures] ADD CONSTRAINT [FK_FeeStructures_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[FeeStructures] ADD CONSTRAINT [FK_FeeStructures_Terms_TermId] FOREIGN KEY ([TermId]) REFERENCES dbo.[Terms] ([ID]);
ALTER TABLE dbo.[InvoiceLines] ADD CONSTRAINT [FK_InvoiceLines_FeeStructures_FeeStructureId] FOREIGN KEY ([FeeStructureId]) REFERENCES dbo.[FeeStructures] ([ID]);
ALTER TABLE dbo.[InvoiceLines] ADD CONSTRAINT [FK_InvoiceLines_StudentInvoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES dbo.[StudentInvoices] ([ID]);
ALTER TABLE dbo.[Marks] ADD CONSTRAINT [FK_Marks_Assessments_AssessmentId] FOREIGN KEY ([AssessmentId]) REFERENCES dbo.[Assessments] ([ID]);
ALTER TABLE dbo.[Marks] ADD CONSTRAINT [FK_Marks_Staff_EnteredByStaffId] FOREIGN KEY ([EnteredByStaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[Marks] ADD CONSTRAINT [FK_Marks_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES dbo.[Students] ([ID]);
ALTER TABLE dbo.[Sections] ADD CONSTRAINT [FK_Sections_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[Staff] ADD CONSTRAINT [FK_Staff_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES dbo.[Roles] ([ID]);
ALTER TABLE dbo.[StaffAttendance] ADD CONSTRAINT [FK_StaffAttendance_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[StudentAttendance] ADD CONSTRAINT [FK_StudentAttendance_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[StudentAttendance] ADD CONSTRAINT [FK_StudentAttendance_Staff_RecordedByStaffId] FOREIGN KEY ([RecordedByStaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[StudentAttendance] ADD CONSTRAINT [FK_StudentAttendance_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES dbo.[Sections] ([ID]);
ALTER TABLE dbo.[StudentAttendance] ADD CONSTRAINT [FK_StudentAttendance_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES dbo.[Students] ([ID]);
ALTER TABLE dbo.[StudentDocuments] ADD CONSTRAINT [FK_StudentDocuments_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES dbo.[Students] ([ID]);
ALTER TABLE dbo.[StudentGuardians] ADD CONSTRAINT [FK_StudentGuardians_Guardians_GuardianId] FOREIGN KEY ([GuardianId]) REFERENCES dbo.[Guardians] ([ID]);
ALTER TABLE dbo.[StudentGuardians] ADD CONSTRAINT [FK_StudentGuardians_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES dbo.[Students] ([ID]);
ALTER TABLE dbo.[StudentInvoices] ADD CONSTRAINT [FK_StudentInvoices_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES dbo.[Students] ([ID]);
ALTER TABLE dbo.[StudentInvoices] ADD CONSTRAINT [FK_StudentInvoices_Terms_TermId] FOREIGN KEY ([TermId]) REFERENCES dbo.[Terms] ([ID]);
ALTER TABLE dbo.[Students] ADD CONSTRAINT [FK_Students_AcademicYears_AcademicYearId] FOREIGN KEY ([AcademicYearId]) REFERENCES dbo.[AcademicYears] ([ID]);
ALTER TABLE dbo.[Students] ADD CONSTRAINT [FK_Students_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[Students] ADD CONSTRAINT [FK_Students_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES dbo.[Sections] ([ID]);
ALTER TABLE dbo.[StudentTransfers] ADD CONSTRAINT [FK_StudentTransfers_Classes_FromClassId] FOREIGN KEY ([FromClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[StudentTransfers] ADD CONSTRAINT [FK_StudentTransfers_Staff_RecordedByStaffId] FOREIGN KEY ([RecordedByStaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[StudentTransfers] ADD CONSTRAINT [FK_StudentTransfers_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES dbo.[Students] ([ID]);
ALTER TABLE dbo.[StudentTransfers] ADD CONSTRAINT [FK_StudentTransfers_Classes_ToClassId] FOREIGN KEY ([ToClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[TeacherSubjects] ADD CONSTRAINT [FK_TeacherSubjects_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[TeacherSubjects] ADD CONSTRAINT [FK_TeacherSubjects_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES dbo.[Subjects] ([ID]);
ALTER TABLE dbo.[TeachingAssignments] ADD CONSTRAINT [FK_TeachingAssignments_AcademicYears_AcademicYearId] FOREIGN KEY ([AcademicYearId]) REFERENCES dbo.[AcademicYears] ([ID]);
ALTER TABLE dbo.[TeachingAssignments] ADD CONSTRAINT [FK_TeachingAssignments_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[TeachingAssignments] ADD CONSTRAINT [FK_TeachingAssignments_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES dbo.[Sections] ([ID]);
ALTER TABLE dbo.[TeachingAssignments] ADD CONSTRAINT [FK_TeachingAssignments_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[TeachingAssignments] ADD CONSTRAINT [FK_TeachingAssignments_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES dbo.[Subjects] ([ID]);
ALTER TABLE dbo.[TeachingAssignments] ADD CONSTRAINT [FK_TeachingAssignments_Terms_TermId] FOREIGN KEY ([TermId]) REFERENCES dbo.[Terms] ([ID]);
ALTER TABLE dbo.[Terms] ADD CONSTRAINT [FK_Terms_AcademicYears_AcademicYearId] FOREIGN KEY ([AcademicYearId]) REFERENCES dbo.[AcademicYears] ([ID]);
ALTER TABLE dbo.[Timetable] ADD CONSTRAINT [FK_Timetable_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES dbo.[Classes] ([ID]);
ALTER TABLE dbo.[Timetable] ADD CONSTRAINT [FK_Timetable_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES dbo.[Rooms] ([ID]);
ALTER TABLE dbo.[Timetable] ADD CONSTRAINT [FK_Timetable_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES dbo.[Sections] ([ID]);
ALTER TABLE dbo.[Timetable] ADD CONSTRAINT [FK_Timetable_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES dbo.[Staff] ([ID]);
ALTER TABLE dbo.[Timetable] ADD CONSTRAINT [FK_Timetable_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES dbo.[Subjects] ([ID]);
ALTER TABLE dbo.[Timetable] ADD CONSTRAINT [FK_Timetable_Terms_TermId] FOREIGN KEY ([TermId]) REFERENCES dbo.[Terms] ([ID]);
ALTER TABLE dbo.[Users] ADD CONSTRAINT [FK_Users_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES dbo.[Roles] ([ID]);
ALTER TABLE dbo.[Users] ADD CONSTRAINT [FK_Users_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES dbo.[Staff] ([ID]);
GO

SET NOEXEC OFF;
GO
