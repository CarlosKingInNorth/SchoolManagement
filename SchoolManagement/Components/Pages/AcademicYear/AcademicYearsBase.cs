using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib;
using SchoolManagementLib.AcademicYear;

namespace SchoolManagement.Components.Pages.AcademicYear
{
    public class AcademicYearsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IAcademicYears oAcademicYearsService { set; get; }

        public List<AcademicYears> oAcademicYearsList { set; get; }
        public AcademicYears oOneAcademicYears { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Academic Year Details";
            if (tPAction == 2) { modalTitle = "Edit Academic Year"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Academic Year"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Academic Year";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneAcademicYears = new AcademicYears
                {
                    ID = 0,
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddYears(1),
                    IsActive = false
                };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(AcademicYears item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneAcademicYears = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(AcademicYears model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.YearName + "?"))
                    return;
            }

            try
            {
                oOneAcademicYears.TpMaj = iTypeAction;
                var res = await oAcademicYearsService.GetUpdateResult(model);
                oAcademicYearsList = await oAcademicYearsService.GetAllAcademicYears();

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
            oAcademicYearsList = await oAcademicYearsService.GetAllAcademicYears();
        }
    }
}