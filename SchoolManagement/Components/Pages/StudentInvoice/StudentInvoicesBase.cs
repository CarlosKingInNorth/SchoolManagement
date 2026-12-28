using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.FeeStructure;
using SchoolManagementLib.Student;
using SchoolManagementLib.StudentInvoice;
using SchoolManagementLib.Term;

namespace SchoolManagement.Components.Pages.StudentInvoice
{
    public class StudentInvoicesBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IStudentInvoices oStudentInvoicesService { set; get; }

        [Inject] protected IStudents oStudentsService { set; get; }
        public List<Students> oStudentsList { set; get; }

        [Inject] protected ITerms oTermsService { set; get; }
        public List<Terms> oTermsList { set; get; }

        [Inject] protected IFeeStructures oFeeStructuresService { set; get; }
        public List<FeeStructures> oFeeStructuresList { set; get; }

        [Inject] protected IInvoiceLines oInvoiceLinesService { set; get; }
        public List<InvoiceLines> oInvoiceLinesList { set; get; }
        public InvoiceLines oOneInvoiceLines { set; get; }

        [Inject] protected IFeeDiscounts oFeeDiscountsService { set; get; }
        public List<FeeDiscounts> oFeeDiscountsList { set; get; }
        public FeeDiscounts oOneFeeDiscounts { set; get; }

        public List<StudentInvoices> oStudentInvoicesList { set; get; }
        public StudentInvoices oOneStudentInvoices { set; get; }

        // Main invoice modal
        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        // Nested sub-modals (only meaningful once an invoice already exists)
        protected bool linePopup = false;
        public int lineTypeAction { set; get; }
        public string lineModalTitle { set; get; }

        protected bool discountPopup = false;
        public int discountTypeAction { set; get; }
        public string discountModalTitle { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Invoice Details";
            if (tPAction == 2) { modalTitle = "Edit Invoice"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Invoice"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Invoice";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneStudentInvoices = new StudentInvoices { ID = 0, InvoiceDate = DateTime.Today, Status = "Open" };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected async void EditData(StudentInvoices item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneStudentInvoices = item;
            ShowPopUp(iTypeAction);

            if (TpAction == 0)
            {
                oInvoiceLinesList = await oInvoiceLinesService.GetInvoiceLines(item.ID);
                oFeeDiscountsList = await oFeeDiscountsService.GetFeeDiscounts(item.ID);
                StateHasChanged();
            }
        }

        protected async Task SaveDocVal(StudentInvoices model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this invoice?"))
                    return;
            }

            try
            {
                oOneStudentInvoices.TpMaj = iTypeAction;
                var res = await oStudentInvoicesService.GetUpdateResult(model);
                oStudentInvoicesList = await oStudentInvoicesService.GetAllStudentInvoices();

                var message = res?.Result ?? "No response received from the server";
                await JSRuntime.InvokeVoidAsync("alert", message);
                if (message.Trim().Length < 30) ClosePopUp();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        // ---------------- Invoice Lines sub-modal ----------------

        protected void ShowLinePopUp(int tPAction)
        {
            lineTypeAction = tPAction;
            lineModalTitle = tPAction == 1 ? "Add Charge" : tPAction == 2 ? "Edit Charge" : "Remove Charge";
            if (tPAction == 1)
            {
                oOneInvoiceLines = new InvoiceLines { ID = 0, InvoiceId = oOneStudentInvoices.ID };
            }
            linePopup = true;
        }

        protected void EditLine(InvoiceLines item, int TpAction)
        {
            oOneInvoiceLines = item;
            ShowLinePopUp(TpAction);
        }

        protected void CloseLinePopUp() => linePopup = false;

        protected async Task SaveLine(InvoiceLines model)
        {
            if (lineTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Remove this charge?"))
                    return;
            }

            try
            {
                oOneInvoiceLines.TpMaj = lineTypeAction;
                var res = await oInvoiceLinesService.GetUpdateResult(model);
                oInvoiceLinesList = await oInvoiceLinesService.GetInvoiceLines(oOneStudentInvoices.ID);
                oStudentInvoicesList = await oStudentInvoicesService.GetAllStudentInvoices();

                var message = res?.Result ?? "No response received from the server";
                await JSRuntime.InvokeVoidAsync("alert", message);
                if (message.Trim().Length < 30) CloseLinePopUp();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        // ---------------- Fee Discounts sub-modal ----------------

        protected void ShowDiscountPopUp(int tPAction)
        {
            discountTypeAction = tPAction;
            discountModalTitle = tPAction == 1 ? "Apply Discount" : tPAction == 2 ? "Edit Discount" : "Remove Discount";
            if (tPAction == 1)
            {
                oOneFeeDiscounts = new FeeDiscounts { ID = 0, InvoiceId = oOneStudentInvoices.ID };
            }
            discountPopup = true;
        }

        protected void EditDiscount(FeeDiscounts item, int TpAction)
        {
            oOneFeeDiscounts = item;
            ShowDiscountPopUp(TpAction);
        }

        protected void CloseDiscountPopUp() => discountPopup = false;

        protected async Task SaveDiscount(FeeDiscounts model)
        {
            if (discountTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Remove this discount?"))
                    return;
            }

            try
            {
                oOneFeeDiscounts.TpMaj = discountTypeAction;
                var res = await oFeeDiscountsService.GetUpdateResult(model);
                oFeeDiscountsList = await oFeeDiscountsService.GetFeeDiscounts(oOneStudentInvoices.ID);
                oStudentInvoicesList = await oStudentInvoicesService.GetAllStudentInvoices();

                var message = res?.Result ?? "No response received from the server";
                await JSRuntime.InvokeVoidAsync("alert", message);
                if (message.Trim().Length < 30) CloseDiscountPopUp();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        protected override async Task OnInitializedAsync()
        {
            oStudentInvoicesList = await oStudentInvoicesService.GetAllStudentInvoices();
            oStudentsList = await oStudentsService.GetAllStudents();
            oTermsList = await oTermsService.GetAllTerms();
            oFeeStructuresList = await oFeeStructuresService.GetAllFeeStructures();
        }
    }
}
