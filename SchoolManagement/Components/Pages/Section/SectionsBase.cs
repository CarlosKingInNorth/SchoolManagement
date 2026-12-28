using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib;
using SchoolManagementLib.Section;
using SchoolManagementLib.SchoolClass;

namespace SchoolManagement.Components.Pages.Section
{
    public class SectionsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected ISections oSectionsService { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        public List<Sections> oSectionsList { set; get; }
        public Sections oOneSections { set; get; }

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

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Section Details";
            if (tPAction == 2) { modalTitle = "Edit Section"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Section"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Section";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneSections = new Sections { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Sections item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneSections = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Sections model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.SectionName + "?"))
                    return;
            }

            try
            {
                oOneSections.TpMaj = iTypeAction;
                var res = await oSectionsService.GetUpdateResult(model);
                oSectionsList = await oSectionsService.GetAllSections();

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
            oSectionsList = await oSectionsService.GetAllSections();
            oClassesList = await oClassesService.GetAllClasses();
        }
    }
}