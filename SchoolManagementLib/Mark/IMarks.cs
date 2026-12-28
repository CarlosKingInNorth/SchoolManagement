using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Mark
{
    public interface IMarks
    {
        Task<List<Marks>> GetMarks(int? assessmentId = null, int? studentId = null, int? examId = null);
        Task<Resultat> GetUpdateResult(Marks item);
    }
}
