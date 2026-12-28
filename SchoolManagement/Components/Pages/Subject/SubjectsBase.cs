using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Subject;

namespace SchoolManagement.Components.Pages.Subject
{
    public class SubjectsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected ISubjects oSubjectsService { set; get; }

        public List<Subjects> oSubjectsList { set; get; }
        public Subjects oOneSubjects { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Subject Details";
            if (tPAction == 2) { modalTitle = "Edit Subject"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Subject"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Subject";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneSubjects = new Subjects { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Subjects item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneSubjects = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Subjects model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.SubjectName + "?"))
                    return;
            }

            try
            {
                oOneSubjects.TpMaj = iTypeAction;
                var res = await oSubjectsService.GetUpdateResult(model);
                oSubjectsList = await oSubjectsService.GetAllSubjects();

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
            oSubjectsList = await oSubjectsService.GetAllSubjects();
        }
    }
}
