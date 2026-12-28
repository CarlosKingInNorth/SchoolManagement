using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public interface IFeeDiscounts
    {
        Task<List<FeeDiscounts>> GetFeeDiscounts(int invoiceId);
        Task<Resultat> GetUpdateResult(FeeDiscounts item);
    }
}
