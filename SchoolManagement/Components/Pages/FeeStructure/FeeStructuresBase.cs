using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.AcademicYear;
using SchoolManagementLib.FeeStructure;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Term;

namespace SchoolManagement.Components.Pages.FeeStructure
{
    public class FeeStructuresBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IFeeStructures oFeeStructuresService { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        [Inject] protected IAcademicYears oAcademicYearsService { set; get; }
        public List<AcademicYears> oAcademicYearsList { set; get; }

        [Inject] protected ITerms oTermsService { set; get; }
        public List<Terms> oTermsList { set; get; }

        public List<FeeStructures> oFeeStructuresList { set; get; }
        public FeeStructures oOneFeeStructures { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetClassName(int classId)
        {
            var match = oClassesList?.FirstOrDefault(c => c.ID == classId);
            return match != null ? match.ClassName : "";
        }

        public string GetAcademicYearName(int academicYearId)
        {
            var match = oAcademicYearsList?.FirstOrDefault(a => a.ID == academicYearId);
            return match != null ? match.YearName : "";
        }

        public string GetTermName(int? termId)
        {
            if (termId == null) return "All terms";
            var match = oTermsList?.FirstOrDefault(t => t.ID == termId);
            return match != null ? match.TermName : "";
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Fee Structure Details";
            if (tPAction == 2) { modalTitle = "Edit Fee Structure"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Fee Structure"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Fee Structure";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneFeeStructures = new FeeStructures { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(FeeStructures item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneFeeStructures = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(FeeStructures model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this fee structure entry?"))
                    return;
            }

            try
            {
                oOneFeeStructures.TpMaj = iTypeAction;
                var res = await oFeeStructuresService.GetUpdateResult(model);
                oFeeStructuresList = await oFeeStructuresService.GetAllFeeStructures();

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
            oFeeStructuresList = await oFeeStructuresService.GetAllFeeStructures();
            oClassesList = await oClassesService.GetAllClasses();
            oAcademicYearsList = await oAcademicYearsService.GetAllAcademicYears();
            oTermsList = await oTermsService.GetAllTerms();
        }
    }
}
