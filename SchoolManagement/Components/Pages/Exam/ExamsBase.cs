using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Exam;
using SchoolManagementLib.Term;

namespace SchoolManagement.Components.Pages.Exam
{
    public class ExamsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IExams oExamsService { set; get; }

        [Inject] protected ITerms oTermsService { set; get; }
        public List<Terms> oTermsList { set; get; }

        public List<Exams> oExamsList { set; get; }
        public Exams oOneExams { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetTermName(int termId) => oTermsList?.FirstOrDefault(t => t.ID == termId)?.TermName ?? "";

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Exam Details";
            if (tPAction == 2) { modalTitle = "Edit Exam"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Exam"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Exam";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneExams = new Exams { ID = 0, ExamType = "Written", StartDate = DateTime.Today, EndDate = DateTime.Today };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Exams item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneExams = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Exams model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.ExamName + "?"))
                    return;
            }

            try
            {
                oOneExams.TpMaj = iTypeAction;
                var res = await oExamsService.GetUpdateResult(model);
                oExamsList = await oExamsService.GetAllExams();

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
            oExamsList = await oExamsService.GetAllExams();
            oTermsList = await oTermsService.GetAllTerms();
        }
    }
}
