using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Guardian
{
    public interface IGuardians
    {
        Task<List<Guardians>> GetAllGuardians();
        Task<Resultat> GetUpdateResult(Guardians item);
    }
}
