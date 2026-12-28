using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Timetables
{
    public interface ITimetable
    {
        Task<List<Timetable>> GetAllTimetable();
        Task<Resultat> GetUpdateResult(Timetable item);
    }
}
