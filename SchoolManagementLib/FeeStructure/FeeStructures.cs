using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.FeeStructure
{
    public class FeeStructures
    {
        public int ID { get; set; }
        public int ClassId { get; set; }
        public int AcademicYearId { get; set; }
        public int? TermId { get; set; }
        public string FeeCategory { get; set; }
        public decimal Amount { get; set; }
        public int TpMaj { get; set; }
    }
}
