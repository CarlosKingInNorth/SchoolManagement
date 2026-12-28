using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public class FeePayments
    {
        public int ID { get; set; }
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public int? ReceivedByStaffId { get; set; }
        public int TpMaj { get; set; }

        // Populated by Ps_GetFeePayments for display only — ignored on write.
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string ReceivedByName { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
