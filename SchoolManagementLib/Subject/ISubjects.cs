using SchoolManagementLib;

namespace SchoolManagementLib.Subject
{
    public interface ISubjects
    {
        Task<List<Subjects>> GetAllSubjects();
        Task<Resultat> GetUpdateResult(Subjects item);
    }
}