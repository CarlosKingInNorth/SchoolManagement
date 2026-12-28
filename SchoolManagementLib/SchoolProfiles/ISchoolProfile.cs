using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.SchoolProfiles
{
    public interface ISchoolProfile
    {
        Task<SchoolProfile> GetProfile();
        Task<Resultat> GetUpdateResult(SchoolProfile item);
    }
}
