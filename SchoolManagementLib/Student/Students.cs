using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Student
{
    public class Students
    {
        public int ID { get; set; }
        public string StudentCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public int ClassId { get; set; }
        public int? SectionId { get; set; }
        public int AcademicYearId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Active";
        public string? PhotoUrl { get; set; }
        public int TpMaj { get; set; }
    }

}
