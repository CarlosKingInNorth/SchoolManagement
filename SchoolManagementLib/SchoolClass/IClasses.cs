using SchoolManagementLib;

namespace SchoolManagementLib.SchoolClass
{
    public interface IClasses
    {
        Task<List<Classes>> GetAllClasses();
        Task<Resultat> GetUpdateResult(Classes item);
    }
}