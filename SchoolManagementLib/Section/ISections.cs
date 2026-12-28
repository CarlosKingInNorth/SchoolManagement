using SchoolManagementLib;

namespace SchoolManagementLib.Section
{
    public interface ISections
    {
        Task<List<Sections>> GetAllSections();
        Task<Resultat> GetUpdateResult(Sections item);
    }
}