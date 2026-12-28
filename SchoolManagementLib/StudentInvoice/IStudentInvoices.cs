using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public interface IStudentInvoices
    {
        Task<List<StudentInvoices>> GetAllStudentInvoices();
        Task<Resultat> GetUpdateResult(StudentInvoices item);
    }
}
