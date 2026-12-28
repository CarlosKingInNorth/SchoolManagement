namespace SchoolManagementLib.Term
{
    public class Terms
    {
        public int ID { get; set; }
        public int AcademicYearId { get; set; }
        public string TermName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TpMaj { get; set; }
    }
}