using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Assessment
{
    public interface IAssessments
    {
        Task<List<Assessments>> GetAllAssessments();
        Task<Resultat> GetUpdateResult(Assessments item);
    }
}
