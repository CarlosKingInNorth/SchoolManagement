using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public interface IFeePayments
    {
        Task<List<FeePayments>> GetAllFeePayments();
        Task<Resultat> GetUpdateResult(FeePayments item);
    }
}
