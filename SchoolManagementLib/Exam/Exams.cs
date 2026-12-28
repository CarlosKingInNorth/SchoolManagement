using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Exam
{
    public class Exams
    {
        public int ID { get; set; }
        public int TermId { get; set; }
        public string ExamName { get; set; }
        public string ExamType { get; set; } = "Written";
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;
        public int TpMaj { get; set; }
    }
}
