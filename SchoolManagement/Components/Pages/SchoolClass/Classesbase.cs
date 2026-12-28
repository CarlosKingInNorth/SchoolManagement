using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib;
using SchoolManagementLib.SchoolClass;

namespace SchoolManagement.Components.Pages.SchoolClass
{
    public class ClassesBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IClasses oClassesService { set; get; }

        public List<Classes> oClassesList { set; get; }
        public Classes oOneClasses { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Class Details";
            if (tPAction == 2) { modalTitle = "Edit Class"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Class"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Class";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneClasses = new Classes { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Classes item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneClasses = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Classes model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.ClassName + "?"))
                    return;
            }

            try
            {
                oOneClasses.TpMaj = iTypeAction;
                var res = await oClassesService.GetUpdateResult(model);
                oClassesList = await oClassesService.GetAllClasses();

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
            oClassesList = await oClassesService.GetAllClasses();
        }
    }
}