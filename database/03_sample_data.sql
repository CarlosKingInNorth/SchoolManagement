-- Fictional sample data, for local use only.
-- Stops without changes if the database already has users.
USE [SCHOOLMANAGEMENTDB];
GO
IF EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    RAISERROR(N'The database already has data. Nothing was changed.', 16, 1);
    SET NOEXEC ON;
END;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

DECLARE @Today date = CAST(GETDATE() AS date);

INSERT dbo.Roles (Descript) VALUES (N'Administrator'), (N'Teacher'), (N'Accountant');
INSERT dbo.SchoolProfile (SchoolName, Address, Phone, Email)
VALUES (N'Carlos School', N'12 Example Street', N'+250 780 000 000', N'info@example.com');

INSERT dbo.AcademicYears (YearName, StartDate, EndDate, IsActive) VALUES (N'2026-2027', '2026-09-01', '2027-07-15', 1);
INSERT dbo.Terms (AcademicYearId, TermName, StartDate, EndDate) VALUES
    (1, N'Term 1', '2026-09-01', '2026-12-18'),
    (1, N'Term 2', '2027-01-04', '2027-04-02'),
    (1, N'Term 3', '2027-04-19', '2027-07-15');

INSERT dbo.Classes (ClassName) VALUES (N'S1'), (N'S2'), (N'S3');
INSERT dbo.Sections (ClassId, SectionName) VALUES (1, N'A'), (1, N'B'), (2, N'A'), (3, N'A');
INSERT dbo.Subjects (SubjectName, SubjectCode) VALUES
    (N'Mathematics', N'MATH'), (N'English', N'ENG'), (N'Kinyarwanda', N'KINY'),
    (N'Physics', N'PHY'), (N'Biology', N'BIO'), (N'Computer Science', N'ICT');
INSERT dbo.Rooms (RoomName, Capacity) VALUES (N'Room 1', 45), (N'Room 2', 45), (N'Lab 1', 30), (N'Lab 2', 30);

INSERT dbo.Staff (FirstName, LastName, Phone, Email, RoleId, HireDate) VALUES
    (N'Alice', N'Sample', N'+250 780 000 001', N'alice@example.com', 1, '2022-01-10'),
    (N'Brian', N'Demo', N'+250 780 000 002', N'brian@example.com', 2, '2023-09-01'),
    (N'Claire', N'Example', N'+250 780 000 003', N'claire@example.com', 2, '2023-09-01'),
    (N'David', N'Specimen', N'+250 780 000 004', N'david@example.com', 2, '2024-01-08'),
    (N'Emma', N'Placeholder', N'+250 780 000 005', N'emma@example.com', 3, '2024-01-08');

-- Demo account. Ps_Login compares plain text, so this value is stored as typed.
INSERT dbo.Users (Username, PasswordHash, StaffId, RoleId, FullName, Phone, Address, Connected)
VALUES (N'admin', N'Demo123!', 1, 1, 'Alice Sample', '+250 780 000 001', 'Example Street', 0);

INSERT dbo.Students (StudentCode, FirstName, LastName, DateOfBirth, Gender, ClassId, SectionId, AcademicYearId, EnrollmentDate) VALUES
    (N'STU-001', N'Aline', N'Sample', '2013-02-11', N'Female', 1, 1, 1, '2026-09-01'),
    (N'STU-002', N'Bruno', N'Demo', '2013-05-23', N'Male', 1, 1, 1, '2026-09-01'),
    (N'STU-003', N'Chloe', N'Example', '2012-11-02', N'Female', 1, 1, 1, '2026-09-01'),
    (N'STU-004', N'Daniel', N'Test', '2013-07-19', N'Male', 1, 2, 1, '2026-09-01'),
    (N'STU-005', N'Esther', N'Model', '2013-01-30', N'Female', 1, 2, 1, '2026-09-01'),
    (N'STU-006', N'Felix', N'Trial', '2012-03-14', N'Male', 2, 3, 1, '2026-09-01'),
    (N'STU-007', N'Grace', N'Draft', '2012-08-08', N'Female', 2, 3, 1, '2026-09-01'),
    (N'STU-008', N'Henry', N'Mock', '2011-10-26', N'Male', 3, 4, 1, '2026-09-01');
INSERT dbo.Guardians (FirstName, LastName, Phone, Email, Address) VALUES
    (N'Irene', N'Sample', N'+250 780 000 011', N'irene@example.com', N'1 Example Street'),
    (N'James', N'Demo', N'+250 780 000 012', N'james@example.com', N'2 Example Street'),
    (N'Karen', N'Example', N'+250 780 000 013', N'karen@example.com', N'3 Example Street');
INSERT dbo.StudentGuardians (StudentId, GuardianId, RelationshipType, IsPrimaryContact) VALUES
    (1, 1, N'Mother', 1), (2, 2, N'Father', 1), (3, 3, N'Mother', 1);

-- Class S1, section A, Term 2: five days, periods 1 to 4 and 5 to 7
INSERT dbo.Timetable (ClassId, SectionId, SubjectId, StaffId, RoomId, TermId, DayOfWeek, StartTime, EndTime)
SELECT 1, 1, s.SubjectId, 2 + s.SubjectId % 3,
       CASE s.SubjectId WHEN 4 THEN 3 WHEN 5 THEN 3 WHEN 6 THEN 4 ELSE 1 END, 2, s.Dow, s.StartTime, s.EndTime
FROM (
    SELECT d.Dow, p.StartTime, p.EndTime, 1 + (d.Dow * 2 + p.No) % 6 AS SubjectId
    FROM (VALUES (1), (2), (3), (4), (5)) d (Dow)
    CROSS JOIN (VALUES (1, '08:00', '08:40'), (2, '08:40', '09:20'), (3, '09:20', '10:00'), (4, '10:00', '10:40'),
                       (5, '11:00', '11:40'), (6, '11:40', '12:20'), (7, '12:20', '13:00')) p (No, StartTime, EndTime)
) s;

INSERT dbo.GradingScale (GradeName, MinPercent, MaxPercent, GradePoint, Remark) VALUES
    (N'A', 80, 100, 5, N'Excellent'), (N'B', 70, 79.99, 4, N'Very good'), (N'C', 60, 69.99, 3, N'Good'),
    (N'D', 50, 59.99, 2, N'Pass'), (N'F', 0, 49.99, 0, N'Needs work');
INSERT dbo.Exams (TermId, ExamName, ExamType, StartDate, EndDate) VALUES (1, N'Term 1 Final', N'Written', '2026-12-07', '2026-12-11');
INSERT dbo.Assessments (ExamId, SubjectId, ClassId, MaxMarks, AssessmentDate) VALUES (1, 1, 1, 100, '2026-12-07'), (1, 2, 1, 50, '2026-12-08');
INSERT dbo.Marks (AssessmentId, StudentId, MarksObtained, Remarks, EnteredByStaffId) VALUES
    (1, 1, 86, N'', 2), (1, 2, 64, N'', 2), (1, 3, 73.5, N'', 2), (1, 4, 48, N'Extra practice advised', 2), (1, 5, 91, N'', 2),
    (2, 1, 41, N'', 3), (2, 2, 35, N'', 3), (2, 3, 38, N'', 3);

INSERT dbo.StudentAttendance (StudentId, ClassId, SectionId, AttendanceDate, Status, RecordedByStaffId, Remarks)
SELECT s.ID, s.ClassId, s.SectionId, DATEADD(day, -d.N, @Today),
       CASE WHEN (s.ID + d.N) % 7 = 0 THEN N'Absent' WHEN (s.ID + d.N) % 5 = 0 THEN N'Late' ELSE N'Present' END, 2, N''
FROM dbo.Students s CROSS JOIN (VALUES (1), (2), (3)) d (N);
INSERT dbo.StaffAttendance (StaffId, AttendanceDate, Status, CheckInTime, CheckOutTime, Remarks)
SELECT s.ID, DATEADD(day, -d.N, @Today), N'Present', '07:45', '16:30', N''
FROM dbo.Staff s CROSS JOIN (VALUES (1), (2), (3)) d (N);

INSERT dbo.FeeStructures (ClassId, AcademicYearId, TermId, FeeCategory, Amount) VALUES
    (1, 1, 2, N'Tuition', 85000), (2, 1, 2, N'Tuition', 90000), (3, 1, 2, N'Tuition', 95000), (1, 1, 2, N'Lunch', 30000);
INSERT dbo.StudentInvoices (StudentId, TermId, InvoiceDate, DueDate, Status) VALUES
    (1, 2, @Today, DATEADD(day, 30, @Today), N'Open'),
    (2, 2, @Today, DATEADD(day, 30, @Today), N'Open'),
    (6, 2, @Today, DATEADD(day, 30, @Today), N'Closed');
INSERT dbo.InvoiceLines (InvoiceId, FeeStructureId, Description, Amount) VALUES
    (1, 1, N'Tuition, Term 2', 85000), (1, 4, N'Lunch, Term 2', 30000), (2, 1, N'Tuition, Term 2', 85000), (3, 2, N'Tuition, Term 2', 90000);
INSERT dbo.FeeDiscounts (InvoiceId, DiscountType, Amount, Reason, ApprovedByStaffId) VALUES (1, N'Scholarship', 20000, N'Merit award', 1);
INSERT dbo.FeePayments (InvoiceId, Amount, PaymentMethod, ReferenceNumber, ReceivedByStaffId) VALUES
    (1, 50000, N'MobileMoney', N'DEMO-0001', 5), (3, 90000, N'BankTransfer', N'DEMO-0002', 5);

INSERT dbo.Announcements (Title, Body, AudienceType, PublishedAt, CreatedByStaffId) VALUES
    (N'Welcome to Term 2', N'Classes start on 4 January.', N'AllParents', SYSUTCDATETIME(), 1);
GO
SET NOEXEC OFF;
GO
