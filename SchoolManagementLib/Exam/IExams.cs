using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Exam
{
    public interface IExams
    {
        Task<List<Exams>> GetAllExams();
        Task<Resultat> GetUpdateResult(Exams item);
    }
}
