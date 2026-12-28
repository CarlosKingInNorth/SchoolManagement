using SchoolManagementLib;

namespace SchoolManagementLib.Term
{
    public interface ITerms
    {
        Task<List<Terms>> GetAllTerms();
        Task<Resultat> GetUpdateResult(Terms item);
    }
}