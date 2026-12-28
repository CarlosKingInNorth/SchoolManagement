using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public class InvoiceLines
    {
        public int ID { get; set; }
        public int InvoiceId { get; set; }
        public int? FeeStructureId { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public int TpMaj { get; set; }
    }
}
