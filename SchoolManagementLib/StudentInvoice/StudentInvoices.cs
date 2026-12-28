using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StudentInvoice
{
    public class StudentInvoices
    {
        public int ID { get; set; }
        public int StudentId { get; set; }
        public int TermId { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.Today;
        public DateTime? DueDate { get; set; }
        public string Status { get; set; } = "Open";
        public int TpMaj { get; set; }

        // Populated by Ps_GetStudentInvoices for display only — ignored on write.
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string TermName { get; set; }
        public decimal TotalCharges { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Balance { get; set; }
    }
}
