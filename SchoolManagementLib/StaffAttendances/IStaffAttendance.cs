using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StaffAttendances
{
    public interface IStaffAttendance
    {
        Task<List<StaffAttendance>> GetStaffAttendance(
            int? staffId = null, DateTime? dateFrom = null, DateTime? dateTo = null);
        Task<Resultat> GetUpdateResult(StaffAttendance item);
    }
}
