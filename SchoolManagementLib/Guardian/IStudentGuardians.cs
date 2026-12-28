using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Guardian
{
    public interface IStudentGuardians
    {
        Task<List<StudentGuardians>> GetStudentGuardians(int studentId);
        Task<Resultat> GetUpdateResult(StudentGuardians item);
    }
}
