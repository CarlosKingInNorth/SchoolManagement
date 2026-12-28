-- Stored procedures used by the API. Safe to run again.
USE [SCHOOLMANAGEMENTDB];
GO

-- ============================================================
-- AcademicCalendarEvents
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_AcademicCalendarEvents
    @ID             INT,
    @AcademicYearId INT,
    @Title          NVARCHAR(150),
    @Description    NVARCHAR(500),
    @EventDate      DATE,
    @EventType      NVARCHAR(30),
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO AcademicCalendarEvents (AcademicYearId, Title, Description, EventDate, EventType)
            VALUES (@AcademicYearId, @Title, @Description, @EventDate, ISNULL(@EventType, 'General'))

            SELECT 'Calendar event added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE AcademicCalendarEvents
            SET AcademicYearId = @AcademicYearId, Title = @Title, Description = @Description,
                EventDate = @EventDate, EventType = @EventType
            WHERE ID = @ID

            SELECT 'Calendar event updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM AcademicCalendarEvents WHERE ID = @ID
            SELECT 'Calendar event removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_AcademicYears
    @ID         INT,
    @YearName   NVARCHAR(20),
    @StartDate  DATE,
    @EndDate    DATE,
    @IsActive   BIT,
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF @EndDate <= @StartDate
            BEGIN
                SELECT 'End date must be after start date' AS Result
                RETURN
            END

            IF EXISTS (SELECT 1 FROM AcademicYears WHERE YearName = @YearName)
            BEGIN
                SELECT 'Academic year already exists' AS Result
                RETURN
            END

            -- Only one academic year should be marked active at a time
            IF @IsActive = 1
                UPDATE AcademicYears SET IsActive = 0 WHERE IsActive = 1

            INSERT INTO AcademicYears (YearName, StartDate, EndDate, IsActive)
            VALUES (@YearName, @StartDate, @EndDate, @IsActive)

            SELECT 'Academic year inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            IF @EndDate <= @StartDate
            BEGIN
                SELECT 'End date must be after start date' AS Result
                RETURN
            END

            IF @IsActive = 1
                UPDATE AcademicYears SET IsActive = 0 WHERE IsActive = 1 AND ID <> @ID

            UPDATE AcademicYears
            SET YearName = @YearName, StartDate = @StartDate, EndDate = @EndDate, IsActive = @IsActive
            WHERE ID = @ID

            SELECT 'Academic year updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Terms WHERE AcademicYearId = @ID)
               OR EXISTS (SELECT 1 FROM Students WHERE AcademicYearId = @ID)
            BEGIN
                SELECT 'Cannot delete an academic year that has terms or students attached' AS Result
                RETURN
            END

            DELETE FROM AcademicYears WHERE ID = @ID
            SELECT 'Academic year deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Announcements
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Announcements
    @ID                 INT,
    @Title              NVARCHAR(150),
    @Body               NVARCHAR(MAX),
    @AudienceType       NVARCHAR(20),
    @ClassId            INT,
    @PublishedAt        DATETIME2,
    @CreatedByStaffId   INT,
    @TpMaj              INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO Announcements (Title, Body, AudienceType, ClassId, PublishedAt, CreatedByStaffId, CreatedAt)
            VALUES (@Title, @Body, ISNULL(@AudienceType, 'AllParents'), @ClassId, @PublishedAt, @CreatedByStaffId, SYSUTCDATETIME())

            SELECT 'Announcement created' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Announcements
            SET Title = @Title, Body = @Body, AudienceType = @AudienceType,
                ClassId = @ClassId, PublishedAt = @PublishedAt
            WHERE ID = @ID

            SELECT 'Announcement updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM Announcements WHERE ID = @ID
            SELECT 'Announcement removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Assessments
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Assessments
    @ID             INT,
    @ExamId         INT,
    @SubjectId      INT,
    @ClassId        INT,
    @MaxMarks       DECIMAL(6,2),
    @AssessmentDate DATE,
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO Assessments (ExamId, SubjectId, ClassId, MaxMarks, AssessmentDate)
            VALUES (@ExamId, @SubjectId, @ClassId, ISNULL(@MaxMarks, 100), @AssessmentDate)

            SELECT 'Assessment added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Assessments
            SET ExamId = @ExamId, SubjectId = @SubjectId, ClassId = @ClassId,
                MaxMarks = @MaxMarks, AssessmentDate = @AssessmentDate
            WHERE ID = @ID

            SELECT 'Assessment updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Marks WHERE AssessmentId = @ID)
            BEGIN
                SELECT 'Cannot delete: marks have already been entered for this assessment' AS Result
                RETURN
            END

            DELETE FROM Assessments WHERE ID = @ID
            SELECT 'Assessment removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Classes
    @ID         INT,
    @ClassName  NVARCHAR(50),
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Classes WHERE ClassName = @ClassName)
            BEGIN
                SELECT 'Class already exists' AS Result
                RETURN
            END

            INSERT INTO Classes (ClassName) VALUES (@ClassName)
            SELECT 'Class inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Classes SET ClassName = @ClassName WHERE ID = @ID
            SELECT 'Class updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Students WHERE ClassId = @ID)
               OR EXISTS (SELECT 1 FROM Sections WHERE ClassId = @ID)
            BEGIN
                SELECT 'Cannot delete a class that has students or sections attached' AS Result
                RETURN
            END

            DELETE FROM Classes WHERE ID = @ID
            SELECT 'Class deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Exams
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Exams
    @ID         INT,
    @TermId     INT,
    @ExamName   NVARCHAR(100),
    @ExamType   NVARCHAR(30),
    @StartDate  DATE,
    @EndDate    DATE,
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO Exams (TermId, ExamName, ExamType, StartDate, EndDate)
            VALUES (@TermId, @ExamName, ISNULL(@ExamType, 'Written'), @StartDate, @EndDate)

            SELECT 'Exam added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Exams
            SET TermId = @TermId, ExamName = @ExamName, ExamType = @ExamType, StartDate = @StartDate, EndDate = @EndDate
            WHERE ID = @ID

            SELECT 'Exam updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Assessments WHERE ExamId = @ID)
            BEGIN
                SELECT 'Cannot delete: exam has assessments recorded against it' AS Result
                RETURN
            END

            DELETE FROM Exams WHERE ID = @ID
            SELECT 'Exam removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- FeeDiscounts
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_FeeDiscounts
    @ID                 INT,
    @InvoiceId          INT,
    @DiscountType       NVARCHAR(50),
    @Amount             DECIMAL(12,2),
    @Reason             NVARCHAR(255),
    @ApprovedByStaffId  INT,
    @TpMaj              INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM StudentInvoices WHERE ID = @InvoiceId AND Status = 'Open')
            BEGIN
                SELECT 'Invoice is not open — cannot apply a discount' AS Result
                RETURN
            END

            INSERT INTO FeeDiscounts (InvoiceId, DiscountType, Amount, Reason, ApprovedByStaffId, CreatedAt)
            VALUES (@InvoiceId, @DiscountType, @Amount, @Reason, @ApprovedByStaffId, SYSUTCDATETIME())

            SELECT 'Discount applied' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE FeeDiscounts
            SET DiscountType = @DiscountType, Amount = @Amount, Reason = @Reason, ApprovedByStaffId = @ApprovedByStaffId
            WHERE ID = @ID

            SELECT 'Discount updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM FeeDiscounts WHERE ID = @ID
            SELECT 'Discount removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- FeePayments   (equivalent of Payments)
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_FeePayments
    @ID                 INT,
    @InvoiceId          INT,
    @Amount             DECIMAL(12,2),
    @PaymentMethod      NVARCHAR(30),
    @ReferenceNumber    NVARCHAR(100),
    @ReceivedByStaffId  INT,
    @TpMaj              INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM StudentInvoices WHERE ID = @InvoiceId AND Status = 'Open')
            BEGIN
                SELECT 'Invoice is not open — cannot record a payment' AS Result
                RETURN
            END

            INSERT INTO FeePayments (InvoiceId, Amount, PaymentMethod, ReferenceNumber, ReceivedByStaffId, PaidAt)
            VALUES (@InvoiceId, @Amount, @PaymentMethod, @ReferenceNumber, @ReceivedByStaffId, SYSUTCDATETIME())

            -- Auto-close the invoice once fully paid (charges - discounts - payments <= 0)
            IF (
                ISNULL((SELECT SUM(il.Amount) FROM InvoiceLines il WHERE il.InvoiceId = @InvoiceId), 0)
                - ISNULL((SELECT SUM(fd.Amount) FROM FeeDiscounts fd WHERE fd.InvoiceId = @InvoiceId), 0)
                - ISNULL((SELECT SUM(fp.Amount) FROM FeePayments fp WHERE fp.InvoiceId = @InvoiceId), 0)
               ) <= 0
            BEGIN
                UPDATE StudentInvoices SET Status = 'Closed' WHERE ID = @InvoiceId
            END

            SELECT 'Payment recorded' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE FeePayments
            SET Amount = @Amount, PaymentMethod = @PaymentMethod,
                ReferenceNumber = @ReferenceNumber, ReceivedByStaffId = @ReceivedByStaffId
            WHERE ID = @ID

            SELECT 'Payment updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DECLARE @InvId INT = (SELECT InvoiceId FROM FeePayments WHERE ID = @ID)

            DELETE FROM FeePayments WHERE ID = @ID

            -- Re-opening a closed invoice is a judgement call; left as an explicit reversal
            -- rather than automatic, since a reversed payment doesn't always mean "reopen".
            SELECT 'Payment removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- FeeStructures
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_FeeStructures
    @ID             INT,
    @ClassId        INT,
    @AcademicYearId INT,
    @TermId         INT,
    @FeeCategory    NVARCHAR(50),
    @Amount         DECIMAL(12,2),
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO FeeStructures (ClassId, AcademicYearId, TermId, FeeCategory, Amount)
            VALUES (@ClassId, @AcademicYearId, @TermId, @FeeCategory, @Amount)

            SELECT 'Fee structure added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE FeeStructures
            SET ClassId = @ClassId, AcademicYearId = @AcademicYearId, TermId = @TermId,
                FeeCategory = @FeeCategory, Amount = @Amount
            WHERE ID = @ID

            SELECT 'Fee structure updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM FeeStructures WHERE ID = @ID
            SELECT 'Fee structure removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetAcademicCalendarEvents
    @AcademicYearId INT = NULL,
    @DateFrom       DATE = NULL,
    @DateTo         DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ce.ID,
        ce.AcademicYearId,
        ay.YearName,
        ce.Title,
        ce.Description,
        ce.EventDate,
        ce.EventType
    FROM AcademicCalendarEvents ce
    INNER JOIN AcademicYears ay ON ay.ID = ce.AcademicYearId
    WHERE (@AcademicYearId IS NULL OR ce.AcademicYearId = @AcademicYearId)
      AND (@DateFrom IS NULL OR ce.EventDate >= @DateFrom)
      AND (@DateTo IS NULL OR ce.EventDate <= @DateTo)
    ORDER BY ce.EventDate;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetFeeDiscounts
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        fd.ID,
        fd.InvoiceId,
        fd.DiscountType,
        fd.Amount,
        fd.Reason,
        fd.ApprovedByStaffId,
        st.FirstName + ' ' + st.LastName AS ApprovedByName,
        fd.CreatedAt
    FROM FeeDiscounts fd
    LEFT JOIN Staff st ON st.ID = fd.ApprovedByStaffId
    WHERE fd.InvoiceId = @InvoiceId
    ORDER BY fd.CreatedAt DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetFeePayments
    @InvoiceId INT = NULL,
    @StudentId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        fp.ID,
        fp.InvoiceId,
        si.StudentId,
        s.FirstName + ' ' + s.LastName AS StudentName,
        fp.Amount,
        fp.PaymentMethod,
        fp.ReferenceNumber,
        fp.ReceivedByStaffId,
        st.FirstName + ' ' + st.LastName AS ReceivedByName,
        fp.PaidAt
    FROM FeePayments fp
    INNER JOIN StudentInvoices si ON si.ID = fp.InvoiceId
    INNER JOIN Students s ON s.ID = si.StudentId
    LEFT JOIN Staff st ON st.ID = fp.ReceivedByStaffId
    WHERE (@InvoiceId IS NULL OR fp.InvoiceId = @InvoiceId)
      AND (@StudentId IS NULL OR si.StudentId = @StudentId)
    ORDER BY fp.PaidAt DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetFeeStructures
    @ClassId        INT = NULL,
    @AcademicYearId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        fs.ID,
        fs.ClassId,
        c.ClassName,
        fs.AcademicYearId,
        ay.YearName,
        fs.TermId,
        t.TermName,
        fs.FeeCategory,
        fs.Amount
    FROM FeeStructures fs
    INNER JOIN Classes c ON c.ID = fs.ClassId
    INNER JOIN AcademicYears ay ON ay.ID = fs.AcademicYearId
    LEFT JOIN Terms t ON t.ID = fs.TermId
    WHERE (@ClassId IS NULL OR fs.ClassId = @ClassId)
      AND (@AcademicYearId IS NULL OR fs.AcademicYearId = @AcademicYearId)
    ORDER BY c.ClassName, fs.FeeCategory;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetGradingScale
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, GradeName, MinPercent, MaxPercent, GradePoint, Remark
    FROM GradingScale
    ORDER BY MinPercent DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetGuardians
    @SearchText NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        g.ID,
        g.FirstName,
        g.LastName,
        g.Phone,
        g.Email,
        g.Address,
        (SELECT COUNT(*) FROM StudentGuardians sg WHERE sg.GuardianId = g.ID) AS LinkedStudentCount
    FROM Guardians g
    WHERE (@SearchText IS NULL
           OR g.FirstName LIKE '%' + @SearchText + '%'
           OR g.LastName  LIKE '%' + @SearchText + '%'
           OR g.Phone     LIKE '%' + @SearchText + '%')
    ORDER BY g.LastName, g.FirstName;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetInvoiceLines
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, InvoiceId, FeeStructureId, Description, Amount
    FROM InvoiceLines
    WHERE InvoiceId = @InvoiceId
    ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetMarks
    @AssessmentId   INT = NULL,
    @StudentId      INT = NULL,
    @ExamId         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.ID,
        m.AssessmentId,
        a.SubjectId,
        sub.SubjectName,
        a.ExamId,
        ex.ExamName,
        a.MaxMarks,
        m.StudentId,
        s.StudentCode,
        s.FirstName + ' ' + s.LastName AS StudentName,
        m.MarksObtained,
        CASE WHEN a.MaxMarks > 0 THEN ROUND((m.MarksObtained / a.MaxMarks) * 100, 1) ELSE NULL END AS [Percent],
        gs.GradeName,
        gs.Remark AS GradeRemark,
        m.Remarks,
        m.EnteredByStaffId,
        st.FirstName + ' ' + st.LastName AS EnteredByName,
        m.EnteredAt
    FROM Marks m
    INNER JOIN Assessments a ON a.ID = m.AssessmentId
    INNER JOIN Subjects sub ON sub.ID = a.SubjectId
    INNER JOIN Exams ex ON ex.ID = a.ExamId
    INNER JOIN Students s ON s.ID = m.StudentId
    LEFT JOIN Staff st ON st.ID = m.EnteredByStaffId
    LEFT JOIN GradingScale gs
        ON a.MaxMarks > 0
       AND (m.MarksObtained / a.MaxMarks) * 100 BETWEEN gs.MinPercent AND gs.MaxPercent
    WHERE (@AssessmentId IS NULL OR m.AssessmentId = @AssessmentId)
      AND (@StudentId IS NULL OR m.StudentId = @StudentId)
      AND (@ExamId IS NULL OR a.ExamId = @ExamId)
    ORDER BY ex.ExamName, sub.SubjectName, s.LastName;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetMessageLog
    @Status         NVARCHAR(20) = NULL,
    @RecipientType  NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, RecipientType, RecipientId, Channel, MessageBody, SentAt, Status
    FROM MessageLog
    WHERE (@Status IS NULL OR Status = @Status)
      AND (@RecipientType IS NULL OR RecipientType = @RecipientType)
    ORDER BY ID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetSchoolProfile
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 ID, SchoolName, Address, Phone, Email, LogoUrl
    FROM SchoolProfile;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetSections
    @ClassId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sec.ID,
        sec.ClassId,
        c.ClassName,
        sec.SectionName
    FROM Sections sec
    INNER JOIN Classes c ON c.ID = sec.ClassId
    WHERE (@ClassId IS NULL OR sec.ClassId = @ClassId)
    ORDER BY c.ClassName, sec.SectionName;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetStaffAttendance
    @StaffId    INT = NULL,
    @DateFrom   DATE = NULL,
    @DateTo     DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sa.ID,
        sa.StaffId,
        st.FirstName + ' ' + st.LastName AS StaffName,
        r.Descript AS RoleName,
        sa.AttendanceDate,
        sa.Status,
        sa.CheckInTime,
        sa.CheckOutTime,
        sa.Remarks
    FROM StaffAttendance sa
    INNER JOIN Staff st ON st.ID = sa.StaffId
    INNER JOIN Roles r ON r.ID = st.RoleId
    WHERE (@StaffId IS NULL OR sa.StaffId = @StaffId)
      AND (@DateFrom IS NULL OR sa.AttendanceDate >= @DateFrom)
      AND (@DateTo IS NULL OR sa.AttendanceDate <= @DateTo)
    ORDER BY sa.AttendanceDate DESC, st.LastName;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetStudentAttendance
    @ClassId        INT = NULL,
    @SectionId      INT = NULL,
    @StudentId      INT = NULL,
    @AttendanceDate DATE = NULL,
    @DateFrom       DATE = NULL,
    @DateTo         DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sa.ID,
        sa.StudentId,
        s.StudentCode,
        s.FirstName + ' ' + s.LastName AS StudentName,
        sa.ClassId,
        c.ClassName,
        sa.SectionId,
        sec.SectionName,
        sa.AttendanceDate,
        sa.Status,
        sa.RecordedByStaffId,
        st.FirstName + ' ' + st.LastName AS RecordedByName,
        sa.Remarks
    FROM StudentAttendance sa
    INNER JOIN Students s ON s.ID = sa.StudentId
    INNER JOIN Classes c ON c.ID = sa.ClassId
    LEFT JOIN Sections sec ON sec.ID = sa.SectionId
    LEFT JOIN Staff st ON st.ID = sa.RecordedByStaffId
    WHERE (@ClassId IS NULL OR sa.ClassId = @ClassId)
      AND (@SectionId IS NULL OR sa.SectionId = @SectionId)
      AND (@StudentId IS NULL OR sa.StudentId = @StudentId)
      AND (@AttendanceDate IS NULL OR sa.AttendanceDate = @AttendanceDate)
      AND (@DateFrom IS NULL OR sa.AttendanceDate >= @DateFrom)
      AND (@DateTo IS NULL OR sa.AttendanceDate <= @DateTo)
    ORDER BY sa.AttendanceDate DESC, s.LastName;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetStudentDocuments
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, StudentId, DocumentType, FileName, FilePath, UploadedAt
    FROM StudentDocuments
    WHERE StudentId = @StudentId
    ORDER BY UploadedAt DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetStudentGuardians
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sg.ID,
        sg.StudentId,
        sg.GuardianId,
        g.FirstName,
        g.LastName,
        g.Phone,
        g.Email,
        sg.RelationshipType,
        sg.IsPrimaryContact
    FROM StudentGuardians sg
    INNER JOIN Guardians g ON g.ID = sg.GuardianId
    WHERE sg.StudentId = @StudentId
    ORDER BY sg.IsPrimaryContact DESC, g.LastName;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_GetStudentInvoices
    @StudentId INT = NULL,
    @TermId    INT = NULL,
    @Status    NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        si.ID,
        si.StudentId,
        s.StudentCode,
        s.FirstName + ' ' + s.LastName AS StudentName,
        c.ClassName,
        si.TermId,
        t.TermName,
        si.InvoiceDate,
        si.DueDate,
        si.Status,
        ISNULL((SELECT SUM(il.Amount) FROM InvoiceLines il WHERE il.InvoiceId = si.ID), 0)   AS TotalCharges,
        ISNULL((SELECT SUM(fd.Amount) FROM FeeDiscounts fd WHERE fd.InvoiceId = si.ID), 0)   AS TotalDiscounts,
        ISNULL((SELECT SUM(fp.Amount) FROM FeePayments fp WHERE fp.InvoiceId = si.ID), 0)    AS TotalPaid,
        ISNULL((SELECT SUM(il.Amount) FROM InvoiceLines il WHERE il.InvoiceId = si.ID), 0)
          - ISNULL((SELECT SUM(fd.Amount) FROM FeeDiscounts fd WHERE fd.InvoiceId = si.ID), 0)
          - ISNULL((SELECT SUM(fp.Amount) FROM FeePayments fp WHERE fp.InvoiceId = si.ID), 0) AS Balance
    FROM StudentInvoices si
    INNER JOIN Students s ON s.ID = si.StudentId
    INNER JOIN Classes c ON c.ID = s.ClassId
    INNER JOIN Terms t ON t.ID = si.TermId
    WHERE (@StudentId IS NULL OR si.StudentId = @StudentId)
      AND (@TermId IS NULL OR si.TermId = @TermId)
      AND (@Status IS NULL OR si.Status = @Status)
    ORDER BY si.InvoiceDate DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Guardians
    @ID         INT,
    @FirstName  NVARCHAR(100),
    @LastName   NVARCHAR(100),
    @Phone      NVARCHAR(30)  = NULL,
    @Email      NVARCHAR(150) = NULL,
    @Address    NVARCHAR(255) = NULL,
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            INSERT INTO Guardians (FirstName, LastName, Phone, Email, Address)
            VALUES (@FirstName, @LastName, @Phone, @Email, @Address)

            SELECT 'Guardian inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Guardians
            SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, Email = @Email, Address = @Address
            WHERE ID = @ID

            SELECT 'Guardian updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM StudentGuardians WHERE GuardianId = @ID)
            BEGIN
                SELECT 'Cannot delete a guardian linked to a student' AS Result
                RETURN
            END

            DELETE FROM Guardians WHERE ID = @ID
            SELECT 'Guardian deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- InvoiceLines   (equivalent of FolioCharges)
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_InvoiceLines
    @ID             INT,
    @InvoiceId      INT,
    @FeeStructureId INT,
    @Description    NVARCHAR(255),
    @Amount         DECIMAL(12,2),
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM StudentInvoices WHERE ID = @InvoiceId AND Status = 'Open')
            BEGIN
                SELECT 'Invoice is not open — cannot add a line' AS Result
                RETURN
            END

            INSERT INTO InvoiceLines (InvoiceId, FeeStructureId, Description, Amount)
            VALUES (@InvoiceId, @FeeStructureId, @Description, @Amount)

            SELECT 'Invoice line added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE InvoiceLines
            SET FeeStructureId = @FeeStructureId, Description = @Description, Amount = @Amount
            WHERE ID = @ID

            SELECT 'Invoice line updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM InvoiceLines WHERE ID = @ID
            SELECT 'Invoice line removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Login
    @UserName VARCHAR(50),
    @PassWord VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check login credentials and account status
    IF EXISTS
    (
        SELECT 1
        FROM dbo.Users
        WHERE Username = @UserName
          AND PasswordHash = @PassWord
          AND IsActive = 1
          AND Enabled = 1
    )
    BEGIN
        -- Login successful
        SELECT
            u.ID,
            u.Username,
            u.RoleId,
            u.FullName,
            u.Phone,
            u.Address,
            u.IsActive,
            u.Connected,
            u.Enabled,
            r.Descript AS RoleName,
            'Login successful' AS Response
        FROM dbo.Users AS u
        INNER JOIN dbo.Roles AS r
            ON u.RoleId = r.ID
        WHERE u.Username = @UserName
          AND u.PasswordHash = @PassWord;
    END
    ELSE
    BEGIN
        -- Login failed
        SELECT
            'Incorrect username or password' AS Response;
    END
END;
GO

-- ============================================================
-- Marks
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Marks
    @ID                 INT,
    @AssessmentId       INT,
    @StudentId          INT,
    @MarksObtained      DECIMAL(6,2),
    @Remarks            NVARCHAR(255),
    @EnteredByStaffId   INT,
    @TpMaj              INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            DECLARE @MaxMarks DECIMAL(6,2) = (SELECT MaxMarks FROM Assessments WHERE ID = @AssessmentId)

            IF @MarksObtained > @MaxMarks
            BEGIN
                SELECT 'Marks obtained cannot exceed the maximum for this assessment' AS Result
                RETURN
            END

            IF EXISTS (SELECT 1 FROM Marks WHERE AssessmentId = @AssessmentId AND StudentId = @StudentId)
            BEGIN
                UPDATE Marks
                SET MarksObtained = @MarksObtained, Remarks = @Remarks,
                    EnteredByStaffId = @EnteredByStaffId, EnteredAt = SYSUTCDATETIME()
                WHERE AssessmentId = @AssessmentId AND StudentId = @StudentId

                SELECT 'Marks already existed for this student — updated instead' AS Result
                RETURN
            END

            INSERT INTO Marks (AssessmentId, StudentId, MarksObtained, Remarks, EnteredByStaffId, EnteredAt)
            VALUES (@AssessmentId, @StudentId, @MarksObtained, @Remarks, @EnteredByStaffId, SYSUTCDATETIME())

            SELECT 'Marks recorded' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Marks
            SET AssessmentId = @AssessmentId, StudentId = @StudentId, MarksObtained = @MarksObtained,
                Remarks = @Remarks, EnteredByStaffId = @EnteredByStaffId, EnteredAt = SYSUTCDATETIME()
            WHERE ID = @ID

            SELECT 'Marks updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM Marks WHERE ID = @ID
            SELECT 'Marks removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Roles
    @ID         INT,
    @Descript   NVARCHAR(50),
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Roles WHERE Descript = @Descript)
            BEGIN
                SELECT 'Role already exists' AS Result
                RETURN
            END

            INSERT INTO Roles (Descript) VALUES (@Descript)
            SELECT 'Role inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Roles SET Descript = @Descript WHERE ID = @ID
            SELECT 'Role updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Staff WHERE RoleId = @ID) OR EXISTS (SELECT 1 FROM Users WHERE RoleId = @ID)
            BEGIN
                SELECT 'Cannot delete a role that is assigned to staff or users' AS Result
                RETURN
            END

            DELETE FROM Roles WHERE ID = @ID
            SELECT 'Role deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Rooms
    @ID         INT,
    @RoomName   NVARCHAR(50),
    @Capacity   INT = NULL,
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Rooms WHERE RoomName = @RoomName)
            BEGIN
                SELECT 'Room already exists' AS Result
                RETURN
            END

            INSERT INTO Rooms (RoomName, Capacity) VALUES (@RoomName, @Capacity)
            SELECT 'Room inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Rooms SET RoomName = @RoomName, Capacity = @Capacity WHERE ID = @ID
            SELECT 'Room updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Timetable WHERE RoomId = @ID)
            BEGIN
                SELECT 'Cannot delete a room that is used in the timetable' AS Result
                RETURN
            END

            DELETE FROM Rooms WHERE ID = @ID
            SELECT 'Room deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- SchoolProfile
--    Single-row table: same convention as an app-settings table —
--    Insert used only for the very first setup row, Update after that.
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_SchoolProfile
    @ID         INT,
    @SchoolName NVARCHAR(150),
    @Address    NVARCHAR(255),
    @Phone      NVARCHAR(30),
    @Email      NVARCHAR(150),
    @LogoUrl    NVARCHAR(255),
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM SchoolProfile)
            BEGIN
                SELECT 'School profile already exists — use update instead' AS Result
                RETURN
            END

            INSERT INTO SchoolProfile (SchoolName, Address, Phone, Email, LogoUrl)
            VALUES (@SchoolName, @Address, @Phone, @Email, @LogoUrl)

            SELECT 'School profile created' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE SchoolProfile
            SET SchoolName = @SchoolName, Address = @Address, Phone = @Phone, Email = @Email, LogoUrl = @LogoUrl
            WHERE ID = @ID

            SELECT 'School profile updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM SchoolProfile WHERE ID = @ID
            SELECT 'School profile removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Sections
    @ID           INT,
    @ClassId      INT,
    @SectionName  NVARCHAR(20),
    @TpMaj        INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Sections WHERE ClassId = @ClassId AND SectionName = @SectionName)
            BEGIN
                SELECT 'This section already exists for the class' AS Result
                RETURN
            END

            INSERT INTO Sections (ClassId, SectionName) VALUES (@ClassId, @SectionName)
            SELECT 'Section inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Sections SET ClassId = @ClassId, SectionName = @SectionName WHERE ID = @ID
            SELECT 'Section updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Students WHERE SectionId = @ID)
            BEGIN
                SELECT 'Cannot delete a section that has students attached' AS Result
                RETURN
            END

            DELETE FROM Sections WHERE ID = @ID
            SELECT 'Section deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Staff
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Staff
    @ID         INT,
    @FirstName  NVARCHAR(100),
    @LastName   NVARCHAR(100),
    @Phone      NVARCHAR(30),
    @Email      NVARCHAR(150),
    @RoleId     INT,
    @HireDate   DATE,
    @IsActive   BIT,
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO Staff (FirstName, LastName, Phone, Email, RoleId, HireDate, IsActive, CreatedAt)
            VALUES (@FirstName, @LastName, @Phone, @Email, @RoleId, @HireDate, @IsActive, SYSUTCDATETIME())

            SELECT 'Staff member added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Staff
            SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone,
                Email = @Email, RoleId = @RoleId, HireDate = @HireDate, IsActive = @IsActive
            WHERE ID = @ID

            SELECT 'Staff member updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM Users WHERE StaffId = @ID)
            BEGIN
                SELECT 'Cannot delete: staff member has a login account — deactivate instead' AS Result
                RETURN
            END

            DELETE FROM Staff WHERE ID = @ID
            SELECT 'Staff member removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- StaffAttendance
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_StaffAttendance
    @ID                 INT,
    @StaffId            INT,
    @AttendanceDate     DATE,
    @Status             NVARCHAR(20),
    @CheckInTime        TIME,
    @CheckOutTime       TIME,
    @Remarks            NVARCHAR(255),
    @TpMaj              INT
AS
--CREATE  TABLE Table_1(ID int not null)
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM StaffAttendance WHERE StaffId = @StaffId AND AttendanceDate = @AttendanceDate)
            BEGIN
                UPDATE StaffAttendance
                SET Status = @Status, CheckInTime = @CheckInTime, CheckOutTime = @CheckOutTime, Remarks = @Remarks
                WHERE StaffId = @StaffId AND AttendanceDate = @AttendanceDate

                SELECT 'Attendance already recorded for this date — updated instead' AS Result
                RETURN
            END

            INSERT INTO StaffAttendance (StaffId, AttendanceDate, Status, CheckInTime, CheckOutTime, Remarks)
            VALUES (@StaffId, @AttendanceDate, @Status, @CheckInTime, @CheckOutTime, @Remarks)

            SELECT 'Attendance recorded' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE StaffAttendance
            SET StaffId = @StaffId, AttendanceDate = @AttendanceDate, Status = @Status,
                CheckInTime = @CheckInTime, CheckOutTime = @CheckOutTime, Remarks = @Remarks
            WHERE ID = @ID

            SELECT 'Attendance updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM StaffAttendance WHERE ID = @ID
            SELECT 'Attendance record removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- StudentAttendance
--    Unique constraint (StudentId, AttendanceDate) means a second
--    "insert" for the same day is really an update — handled here
--    as an upsert so the UI doesn't need to know which case applies.
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_StudentAttendance
    @ID                 INT,
    @StudentId          INT,
    @ClassId            INT,
    @SectionId          INT,
    @AttendanceDate     DATE,
    @Status             NVARCHAR(20),
    @RecordedByStaffId  INT,
    @Remarks            NVARCHAR(255),
    @TpMaj              INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM StudentAttendance WHERE StudentId = @StudentId AND AttendanceDate = @AttendanceDate)
            BEGIN
                UPDATE StudentAttendance
                SET Status = @Status, ClassId = @ClassId, SectionId = @SectionId,
                    RecordedByStaffId = @RecordedByStaffId, Remarks = @Remarks
                WHERE StudentId = @StudentId AND AttendanceDate = @AttendanceDate

                SELECT 'Attendance already recorded for this date — updated instead' AS Result
                RETURN
            END

            INSERT INTO StudentAttendance
                (StudentId, ClassId, SectionId, AttendanceDate, Status, RecordedByStaffId, Remarks)
            VALUES
                (@StudentId, @ClassId, @SectionId, @AttendanceDate, @Status, @RecordedByStaffId, @Remarks)

            SELECT 'Attendance recorded' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE StudentAttendance
            SET StudentId = @StudentId, ClassId = @ClassId, SectionId = @SectionId,
                AttendanceDate = @AttendanceDate, Status = @Status,
                RecordedByStaffId = @RecordedByStaffId, Remarks = @Remarks
            WHERE ID = @ID

            SELECT 'Attendance updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM StudentAttendance WHERE ID = @ID
            SELECT 'Attendance record removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- No TpMaj=2 (Update) branch here on purpose: a document is a file record, not
-- editable data - re-uploading means delete the old row and insert a new one,
-- so only Insert (1) and Delete (3) are supported.

CREATE OR ALTER PROCEDURE dbo.Ps_StudentDocuments
    @ID             INT,
    @StudentId      INT,
    @DocumentType   NVARCHAR(50),
    @FileName       NVARCHAR(255),
    @FilePath       NVARCHAR(500),
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            INSERT INTO StudentDocuments (StudentId, DocumentType, FileName, FilePath)
            VALUES (@StudentId, @DocumentType, @FileName, @FilePath)

            SELECT 'Document uploaded' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM StudentDocuments WHERE ID = @ID
            SELECT 'Document removed' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_StudentGuardians
    @ID                INT,
    @StudentId         INT,
    @GuardianId        INT,
    @RelationshipType  NVARCHAR(30),
    @IsPrimaryContact  BIT = 0,
    @TpMaj             INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM StudentGuardians WHERE StudentId = @StudentId AND GuardianId = @GuardianId)
            BEGIN
                SELECT 'This guardian is already linked to this student' AS Result
                RETURN
            END

            -- Only one primary contact per student
            IF @IsPrimaryContact = 1
                UPDATE StudentGuardians SET IsPrimaryContact = 0 WHERE StudentId = @StudentId

            INSERT INTO StudentGuardians (StudentId, GuardianId, RelationshipType, IsPrimaryContact)
            VALUES (@StudentId, @GuardianId, @RelationshipType, @IsPrimaryContact)

            SELECT 'Guardian linked to student' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            IF @IsPrimaryContact = 1
                UPDATE StudentGuardians SET IsPrimaryContact = 0 WHERE StudentId = @StudentId AND ID <> @ID

            UPDATE StudentGuardians
            SET RelationshipType = @RelationshipType, IsPrimaryContact = @IsPrimaryContact
            WHERE ID = @ID

            SELECT 'Student-guardian link updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM StudentGuardians WHERE ID = @ID
            SELECT 'Student-guardian link removed' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- StudentInvoices   (equivalent of Folios)
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_StudentInvoices
    @ID             INT,
    @StudentId      INT,
    @TermId         INT,
    @InvoiceDate    DATE,
    @DueDate        DATE,
    @Status         NVARCHAR(20),
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            INSERT INTO StudentInvoices (StudentId, TermId, InvoiceDate, DueDate, Status, CreatedAt)
            VALUES (@StudentId, @TermId, ISNULL(@InvoiceDate, CAST(SYSUTCDATETIME() AS DATE)),
                    @DueDate, ISNULL(@Status, 'Open'), SYSUTCDATETIME())

            SELECT 'Invoice created' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            IF EXISTS (SELECT 1 FROM StudentInvoices WHERE ID = @ID AND Status = 'Cancelled')
            BEGIN
                SELECT 'Cannot edit a cancelled invoice' AS Result
                RETURN
            END

            UPDATE StudentInvoices
            SET StudentId = @StudentId, TermId = @TermId, InvoiceDate = @InvoiceDate,
                DueDate = @DueDate, Status = @Status
            WHERE ID = @ID

            SELECT 'Invoice updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM FeePayments WHERE InvoiceId = @ID)
            BEGIN
                SELECT 'Cannot delete: payments already recorded against this invoice — cancel it instead' AS Result
                RETURN
            END

            DELETE FROM InvoiceLines WHERE InvoiceId = @ID
            DELETE FROM FeeDiscounts WHERE InvoiceId = @ID
            DELETE FROM StudentInvoices WHERE ID = @ID

            SELECT 'Invoice removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Students
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Students
    @ID                 INT,
    @StudentCode        NVARCHAR(20),
    @FirstName          NVARCHAR(100),
    @LastName           NVARCHAR(100),
    @DateOfBirth        DATE,
    @Gender             NVARCHAR(10),
    @ClassId            INT,
    @SectionId          INT,
    @AcademicYearId     INT,
    @EnrollmentDate     DATE,
    @Status             NVARCHAR(20),
    @PhotoUrl           NVARCHAR(255),
    @TpMaj              INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Students WHERE StudentCode = @StudentCode)
            BEGIN
                SELECT 'Student code already in use' AS Result
                RETURN
            END

            INSERT INTO Students
                (StudentCode, FirstName, LastName, DateOfBirth, Gender, ClassId, SectionId,
                 AcademicYearId, EnrollmentDate, Status, PhotoUrl, CreatedAt)
            VALUES
                (@StudentCode, @FirstName, @LastName, @DateOfBirth, @Gender, @ClassId, @SectionId,
                 @AcademicYearId, @EnrollmentDate, ISNULL(@Status, 'Active'), @PhotoUrl, SYSUTCDATETIME())

            SELECT 'Student enrolled' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Students
            SET StudentCode = @StudentCode, FirstName = @FirstName, LastName = @LastName,
                DateOfBirth = @DateOfBirth, Gender = @Gender, ClassId = @ClassId, SectionId = @SectionId,
                AcademicYearId = @AcademicYearId, EnrollmentDate = @EnrollmentDate,
                Status = @Status, PhotoUrl = @PhotoUrl
            WHERE ID = @ID

            SELECT 'Student updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            -- Students have financial/academic history — soft-delete via Status rather than hard delete.
            IF EXISTS (SELECT 1 FROM StudentInvoices WHERE StudentId = @ID)
               OR EXISTS (SELECT 1 FROM Marks WHERE StudentId = @ID)
            BEGIN
                UPDATE Students SET Status = 'Withdrawn' WHERE ID = @ID
                SELECT 'Student has invoice/marks history — marked as Withdrawn instead of deleted' AS Result
                RETURN
            END

            DELETE FROM Students WHERE ID = @ID
            SELECT 'Student removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- NOTE: this one deliberately does NOT follow the generic TpMaj Insert/Update/Delete
-- pattern - same as Ps_ReservationCheckIn/CheckOut in the hotel project. A transfer
-- is a single business action (log the move + apply it), not a plain CRUD row edit,
-- so it stays a purpose-built proc rather than being folded into Ps_Students.

CREATE OR ALTER PROCEDURE dbo.Ps_StudentTransfers
    @StudentId          INT,
    @ToClassId          INT,
    @TransferDate        DATE,
    @Reason              NVARCHAR(255) = NULL,
    @RecordedByStaffId   INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @FromClassId INT = (SELECT ClassId FROM Students WHERE ID = @StudentId);

        IF @FromClassId IS NULL
        BEGIN
            SELECT 'Student not found' AS Result;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF @FromClassId = @ToClassId
        BEGIN
            SELECT 'Student is already in that class' AS Result;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        INSERT INTO StudentTransfers (StudentId, FromClassId, ToClassId, TransferDate, Reason, RecordedByStaffId)
        VALUES (@StudentId, @FromClassId, @ToClassId, @TransferDate, @Reason, @RecordedByStaffId);

        -- Section is cleared since sections belong to a specific class
        UPDATE Students
        SET ClassId = @ToClassId, SectionId = NULL
        WHERE ID = @StudentId;

        COMMIT TRANSACTION;
        SELECT 'Student transferred' AS Result;

    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        SELECT ERROR_MESSAGE() AS Result;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Subjects
    @ID           INT,
    @SubjectName  NVARCHAR(100),
    @SubjectCode  NVARCHAR(20) = NULL,
    @TpMaj        INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Subjects WHERE SubjectName = @SubjectName)
            BEGIN
                SELECT 'Subject already exists' AS Result
                RETURN
            END

            INSERT INTO Subjects (SubjectName, SubjectCode) VALUES (@SubjectName, @SubjectCode)
            SELECT 'Subject inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            UPDATE Subjects SET SubjectName = @SubjectName, SubjectCode = @SubjectCode WHERE ID = @ID
            SELECT 'Subject updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM TeacherSubjects WHERE SubjectId = @ID)
               OR EXISTS (SELECT 1 FROM TeachingAssignments WHERE SubjectId = @ID)
               OR EXISTS (SELECT 1 FROM Timetable WHERE SubjectId = @ID)
               OR EXISTS (SELECT 1 FROM Assessments WHERE SubjectId = @ID)
            BEGIN
                SELECT 'Cannot delete a subject that is in use elsewhere' AS Result
                RETURN
            END

            DELETE FROM Subjects WHERE ID = @ID
            SELECT 'Subject deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.Ps_Terms
    @ID             INT,
    @AcademicYearId INT,
    @TermName       NVARCHAR(30),
    @StartDate      DATE,
    @EndDate        DATE,
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY

        IF @TpMaj = 1
        BEGIN
            IF @EndDate <= @StartDate
            BEGIN
                SELECT 'End date must be after start date' AS Result
                RETURN
            END

            INSERT INTO Terms (AcademicYearId, TermName, StartDate, EndDate)
            VALUES (@AcademicYearId, @TermName, @StartDate, @EndDate)

            SELECT 'Term inserted' AS Result
        END

        ELSE IF @TpMaj = 2
        BEGIN
            IF @EndDate <= @StartDate
            BEGIN
                SELECT 'End date must be after start date' AS Result
                RETURN
            END

            UPDATE Terms
            SET AcademicYearId = @AcademicYearId, TermName = @TermName, StartDate = @StartDate, EndDate = @EndDate
            WHERE ID = @ID

            SELECT 'Term updated' AS Result
        END

        ELSE IF @TpMaj = 3
        BEGIN
            IF EXISTS (SELECT 1 FROM StudentInvoices WHERE TermId = @ID)
               OR EXISTS (SELECT 1 FROM Exams WHERE TermId = @ID)
               OR EXISTS (SELECT 1 FROM Timetable WHERE TermId = @ID)
            BEGIN
                SELECT 'Cannot delete a term that has invoices, exams, or timetable entries attached' AS Result
                RETURN
            END

            DELETE FROM Terms WHERE ID = @ID
            SELECT 'Term deleted' AS Result
        END

    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Timetable
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Timetable
    @ID         INT,
    @ClassId    INT,
    @SectionId  INT,
    @SubjectId  INT,
    @StaffId    INT,
    @RoomId     INT,
    @TermId     INT,
    @DayOfWeek  TINYINT,
    @StartTime  TIME,
    @EndTime    TIME,
    @TpMaj      INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            -- Guard against double-booking the same teacher in an overlapping slot on the same day
            IF EXISTS (
                SELECT 1 FROM Timetable
                WHERE StaffId = @StaffId AND TermId = @TermId AND DayOfWeek = @DayOfWeek
                  AND @StartTime < EndTime AND @EndTime > StartTime
            )
            BEGIN
                SELECT 'Teacher already has a class scheduled in this time slot' AS Result
                RETURN
            END

            INSERT INTO Timetable (ClassId, SectionId, SubjectId, StaffId, RoomId, TermId, DayOfWeek, StartTime, EndTime)
            VALUES (@ClassId, @SectionId, @SubjectId, @StaffId, @RoomId, @TermId, @DayOfWeek, @StartTime, @EndTime)

            SELECT 'Timetable entry added' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            IF EXISTS (
                SELECT 1 FROM Timetable
                WHERE StaffId = @StaffId AND TermId = @TermId AND DayOfWeek = @DayOfWeek
                  AND @StartTime < EndTime AND @EndTime > StartTime
                  AND ID <> @ID
            )
            BEGIN
                SELECT 'Teacher already has a class scheduled in this time slot' AS Result
                RETURN
            END

            IF EXISTS (
                SELECT 1 FROM Timetable
                WHERE StaffId = @StaffId AND TermId = @TermId AND DayOfWeek = @DayOfWeek
                  AND @StartTime < EndTime AND @EndTime > StartTime
            )
            BEGIN
                SELECT 'Teacher already has a class scheduled in this time slot' AS Result
                RETURN
            END

            UPDATE Timetable
            SET ClassId = @ClassId, SectionId = @SectionId, SubjectId = @SubjectId, StaffId = @StaffId,
                RoomId = @RoomId, TermId = @TermId, DayOfWeek = @DayOfWeek, StartTime = @StartTime, EndTime = @EndTime
            WHERE ID = @ID

            SELECT 'Timetable entry updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM Timetable WHERE ID = @ID
            SELECT 'Timetable entry removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

-- ============================================================
-- Users
--    Note: PasswordHash is generated/verified in the application
--    layer (same as HotelManagement) — this proc only stores it.
-- ============================================================

CREATE OR ALTER PROCEDURE dbo.Ps_Users
    @ID             INT,
    @Username       NVARCHAR(100),
    @PasswordHash   NVARCHAR(255),
    @StaffId        INT,
    @RoleId         INT,
    @IsActive       BIT,
    @TpMaj          INT
AS
BEGIN
    BEGIN TRY
        IF @TpMaj = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM Users WHERE Username = @Username)
            BEGIN
                SELECT 'Username already taken' AS Result
                RETURN
            END

            INSERT INTO Users (Username, PasswordHash, StaffId, RoleId, IsActive, CreatedAt)
            VALUES (@Username, @PasswordHash, @StaffId, @RoleId, @IsActive, SYSUTCDATETIME())

            SELECT 'User account created' AS Result
        END
        ELSE IF @TpMaj = 2
        BEGIN
            -- PasswordHash left as-is if caller passes the existing hash unchanged;
            -- for a dedicated "change password" action, add a separate proc.
            UPDATE Users
            SET Username = @Username, PasswordHash = @PasswordHash, StaffId = @StaffId,
                RoleId = @RoleId, IsActive = @IsActive
            WHERE ID = @ID

            SELECT 'User account updated' AS Result
        END
        ELSE IF @TpMaj = 3
        BEGIN
            DELETE FROM Users WHERE ID = @ID
            SELECT 'User account removed' AS Result
        END
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Result
    END CATCH
END
GO

