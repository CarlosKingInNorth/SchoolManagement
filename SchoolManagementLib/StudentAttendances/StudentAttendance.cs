using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentAttendances
{
    public class StudentAttendance
    {
        public int ID { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public int? SectionId { get; set; }
        public DateTime AttendanceDate { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Present";
        public int? RecordedByStaffId { get; set; }
        public string Remarks { get; set; }
        public int TpMaj { get; set; }

        // Populated by Ps_GetStudentAttendance for display only — ignored on write.
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string RecordedByName { get; set; }
    }
}
