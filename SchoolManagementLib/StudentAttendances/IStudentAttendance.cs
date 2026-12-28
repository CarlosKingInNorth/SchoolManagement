using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentAttendances
{
    public interface IStudentAttendance
    {
        Task<List<StudentAttendance>> GetStudentAttendance(
            int? classId = null, int? sectionId = null, int? studentId = null,
            DateTime? attendanceDate = null, DateTime? dateFrom = null, DateTime? dateTo = null);
        Task<Resultat> GetUpdateResult(StudentAttendance item);
    }
}
