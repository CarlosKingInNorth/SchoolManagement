using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Student
{
    public interface IStudents
    {
        Task<List<Students>> GetAllStudents();
        Task<Resultat> GetUpdateResult(Students item);
    }
}
