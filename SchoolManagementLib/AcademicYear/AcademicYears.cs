namespace SchoolManagementLib.AcademicYear
{
    public class AcademicYears
    {
        public int ID { get; set; }
        public string YearName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public int TpMaj { get; set; }
    }
}