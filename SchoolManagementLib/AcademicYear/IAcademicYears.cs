using SchoolManagementLib;

namespace SchoolManagementLib.AcademicYear
{
    public interface IAcademicYears
    {
        Task<List<AcademicYears>> GetAllAcademicYears();
        Task<Resultat> GetUpdateResult(AcademicYears item);
    }
}