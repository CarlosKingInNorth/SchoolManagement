using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Mark
{
    public class Marks
    {
        public int ID { get; set; }
        public int AssessmentId { get; set; }
        public int StudentId { get; set; }
        public decimal MarksObtained { get; set; }
        public string Remarks { get; set; }
        public int? EnteredByStaffId { get; set; }
        public int TpMaj { get; set; }

        // Populated by Ps_GetMarks for display only — ignored on write.
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public decimal MaxMarks { get; set; }
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public decimal? Percent { get; set; }
        public string GradeName { get; set; }
        public string GradeRemark { get; set; }
        public string EnteredByName { get; set; }
        public DateTime EnteredAt { get; set; }
    }
}
