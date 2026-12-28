using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib;
using SchoolManagementLib.Term;
using SchoolManagementLib.AcademicYear;

namespace SchoolManagement.Components.Pages.Term
{
    public class TermsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected ITerms oTermsService { set; get; }

        [Inject] protected IAcademicYears oAcademicYearsService { set; get; }
        public List<AcademicYears> oAcademicYearsList { set; get; }

        public List<Terms> oTermsList { set; get; }
        public Terms oOneTerms { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetAcademicYearName(int academicYearId)
        {
            var match = oAcademicYearsList?.FirstOrDefault(a => a.ID == academicYearId);
            return match != null ? match.YearName : "";
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Term Details";
            if (tPAction == 2) { modalTitle = "Edit Term"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Term"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Term";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneTerms = new Terms
                {
                    ID = 0,
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddMonths(3)
                };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Terms item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneTerms = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Terms model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.TermName + "?"))
                    return;
            }

            try
            {
                oOneTerms.TpMaj = iTypeAction;
                var res = await oTermsService.GetUpdateResult(model);
                oTermsList = await oTermsService.GetAllTerms();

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
            oTermsList = await oTermsService.GetAllTerms();
            oAcademicYearsList = await oAcademicYearsService.GetAllAcademicYears();
        }
    }
}