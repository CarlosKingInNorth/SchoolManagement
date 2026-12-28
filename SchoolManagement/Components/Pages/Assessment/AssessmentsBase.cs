using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Assessment;
using SchoolManagementLib.Exam;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Subject;

namespace SchoolManagement.Components.Pages.Assessment
{
    public class AssessmentsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IAssessments oAssessmentsService { set; get; }

        [Inject] protected IExams oExamsService { set; get; }
        public List<Exams> oExamsList { set; get; }

        [Inject] protected ISubjects oSubjectsService { set; get; }
        public List<Subjects> oSubjectsList { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        public List<Assessments> oAssessmentsList { set; get; }
        public Assessments oOneAssessments { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetExamName(int examId) => oExamsList?.FirstOrDefault(e => e.ID == examId)?.ExamName ?? "";
        public string GetSubjectName(int subjectId) => oSubjectsList?.FirstOrDefault(s => s.ID == subjectId)?.SubjectName ?? "";
        public string GetClassName(int classId) => oClassesList?.FirstOrDefault(c => c.ID == classId)?.ClassName ?? "";

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Assessment Details";
            if (tPAction == 2) { modalTitle = "Edit Assessment"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Assessment"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Assessment";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneAssessments = new Assessments { ID = 0, MaxMarks = 100 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Assessments item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneAssessments = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Assessments model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this assessment?"))
                    return;
            }

            try
            {
                oOneAssessments.TpMaj = iTypeAction;
                var res = await oAssessmentsService.GetUpdateResult(model);
                oAssessmentsList = await oAssessmentsService.GetAllAssessments();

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
            oAssessmentsList = await oAssessmentsService.GetAllAssessments();
            oExamsList = await oExamsService.GetAllExams();
            oSubjectsList = await oSubjectsService.GetAllSubjects();
            oClassesList = await oClassesService.GetAllClasses();
        }
    }
}
