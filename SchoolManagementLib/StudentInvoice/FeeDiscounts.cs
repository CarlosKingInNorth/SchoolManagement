using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public class FeeDiscounts
    {
        public int ID { get; set; }
        public int InvoiceId { get; set; }
        public string DiscountType { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public int? ApprovedByStaffId { get; set; }
        public int TpMaj { get; set; }

        // Populated by Ps_GetFeeDiscounts for display only — ignored on write.
        public string ApprovedByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
