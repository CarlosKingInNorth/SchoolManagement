using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Staffs
{
    public interface IStaff
    {
        Task<List<Staff>> GetAllStaff();
        Task<Resultat> GetUpdateResult(Staff item);
    }
}
