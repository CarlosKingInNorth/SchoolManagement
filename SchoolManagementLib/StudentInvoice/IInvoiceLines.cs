using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public interface IInvoiceLines
    {
        Task<List<InvoiceLines>> GetInvoiceLines(int invoiceId);
        Task<Resultat> GetUpdateResult(InvoiceLines item);
    }
}
