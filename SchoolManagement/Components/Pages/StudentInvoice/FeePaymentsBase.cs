using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Staffs;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagement.Components.Pages.StudentInvoice
{
    public class FeePaymentsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IFeePayments oFeePaymentsService { set; get; }

        [Inject] protected IStudentInvoices oStudentInvoicesService { set; get; }
        public List<StudentInvoices> oOpenInvoicesList { set; get; } = new();

        [Inject] protected IStaff oStaffService { set; get; }
        public List<Staff> oStaffList { set; get; }

        public List<FeePayments> oFeePaymentsList { set; get; }
        public FeePayments oOneFeePayments { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetInvoiceLabel(int invoiceId)
        {
            var match = oOpenInvoicesList?.FirstOrDefault(i => i.ID == invoiceId);
            return match != null
                ? $"{match.StudentName} — {match.TermName} (Balance {match.Balance:N2})"
                : "";
        }

        public string GetStaffName(int? staffId)
        {
            if (staffId == null) return "-";
            var match = oStaffList?.FirstOrDefault(s => s.ID == staffId);
            return match != null ? match.FirstName + " " + match.LastName : "-";
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Payment Details";
            if (tPAction == 2) { modalTitle = "Edit Payment"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Payment"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "Record Payment";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneFeePayments = new FeePayments { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(FeePayments item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneFeePayments = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(FeePayments model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this payment?"))
                    return;
            }

            try
            {
                oOneFeePayments.TpMaj = iTypeAction;
                var res = await oFeePaymentsService.GetUpdateResult(model);
                oFeePaymentsList = await oFeePaymentsService.GetAllFeePayments();

                // Ps_FeePayments may have just closed the invoice — refresh the
                // Open-invoices dropdown so a fully-paid invoice drops out of it.
                var allInvoices = await oStudentInvoicesService.GetAllStudentInvoices();
                oOpenInvoicesList = allInvoices.Where(i => i.Status == "Open").ToList();

                var message = res?.Result ?? "No response received from the server";
                await JSRuntime.InvokeVoidAsync("alert", message);
                if (message.Trim().Length < 30) ClosePopUp();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        protected override async Task OnInitializedAsync()
        {
            oFeePaymentsList = await oFeePaymentsService.GetAllFeePayments();

            var allInvoices = await oStudentInvoicesService.GetAllStudentInvoices();
            oOpenInvoicesList = allInvoices.Where(i => i.Status == "Open").ToList();

            oStaffList = await oStaffService.GetAllStaff();
        }
    }
}
