using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Assessment
{
    public class Assessments
    {
        public int ID { get; set; }
        public int ExamId { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public decimal MaxMarks { get; set; } = 100;
        public DateTime? AssessmentDate { get; set; }
        public int TpMaj { get; set; }
    }
}
