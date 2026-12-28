using SchoolManagementLib;

namespace SchoolManagementLib.Role
{
    public interface IRoles
    {
        Task<List<Roles>> GetAllRoles();
        Task<Resultat> GetUpdateResult(Roles item);
    }
}