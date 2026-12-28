using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Assessment;
using SchoolManagementLib.Exam;
using SchoolManagementLib.Mark;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Student;
using SchoolManagementLib.Subject;

namespace SchoolManagement.Components.Pages.Mark
{
    public class MarksBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IMarks oMarksService { set; get; }

        [Inject] protected IAssessments oAssessmentsService { set; get; }
        public List<Assessments> oAssessmentsList { set; get; }

        [Inject] protected IExams oExamsService { set; get; }
        public List<Exams> oExamsList { set; get; }

        [Inject] protected ISubjects oSubjectsService { set; get; }
        public List<Subjects> oSubjectsList { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        [Inject] protected IStudents oStudentsService { set; get; }
        public List<Students> oAllStudentsList { set; get; }

        // ---------------- Roster marker ----------------
        public int rosterAssessmentId { set; get; }
        public List<Marks> oRosterList { set; get; } = new();
        public bool rosterLoaded = false;
        public decimal rosterMaxMarks = 100;

        public string GetAssessmentLabel(Assessments a)
        {
            var exam = oExamsList?.FirstOrDefault(e => e.ID == a.ExamId)?.ExamName ?? "";
            var subject = oSubjectsList?.FirstOrDefault(s => s.ID == a.SubjectId)?.SubjectName ?? "";
            var cls = oClassesList?.FirstOrDefault(c => c.ID == a.ClassId)?.ClassName ?? "";
            return $"{exam} — {subject} ({cls})";
        }

        protected async Task LoadRoster()
        {
            if (rosterAssessmentId == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Choose an assessment first.");
                return;
            }

            var assessment = oAssessmentsList.First(a => a.ID == rosterAssessmentId);
            rosterMaxMarks = assessment.MaxMarks;

            var classStudents = oAllStudentsList
                .Where(s => s.ClassId == assessment.ClassId && s.Status == "Active")
                .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
                .ToList();

            var existing = await oMarksService.GetMarks(assessmentId: rosterAssessmentId);

            oRosterList = classStudents.Select(s =>
            {
                var match = existing.FirstOrDefault(m => m.StudentId == s.ID);
                return match ?? new Marks
                {
                    AssessmentId = rosterAssessmentId,
                    StudentId = s.ID,
                    MarksObtained = 0
                };
            }).ToList();

            foreach (var row in oRosterList)
            {
                var s = classStudents.FirstOrDefault(x => x.ID == row.StudentId);
                if (s != null)
                {
                    row.StudentName = s.FirstName + " " + s.LastName;
                    row.StudentCode = s.StudentCode;
                }
            }

            rosterLoaded = true;
        }

        protected async Task SaveRoster()
        {
            var overMax = oRosterList.Where(r => r.MarksObtained > rosterMaxMarks).ToList();
            if (overMax.Any())
            {
                await JSRuntime.InvokeVoidAsync("alert",
                    $"{overMax.Count} row(s) exceed the maximum of {rosterMaxMarks} — fix those before saving.");
                return;
            }

            try
            {
                foreach (var row in oRosterList)
                {
                    row.AssessmentId = rosterAssessmentId;
                    row.TpMaj = 1; // insert branch is an upsert — safe to resubmit
                    await oMarksService.GetUpdateResult(row);
                }

                await JSRuntime.InvokeVoidAsync("alert", $"Marks saved for {oRosterList.Count} students.");
                await LoadHistory();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        // ---------------- History / corrections table ----------------
        public int historyExamId { set; get; }
        public List<Marks> oHistoryList { set; get; }

        protected async Task LoadHistory()
        {
            oHistoryList = await oMarksService.GetMarks(examId: historyExamId == 0 ? (int?)null : historyExamId);
        }

        public Marks oOneMarks { set; get; }
        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Mark Details";
            if (tPAction == 2) { modalTitle = "Edit Mark"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Mark"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Marks item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneMarks = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Marks model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this mark?"))
                    return;
            }

            try
            {
                oOneMarks.TpMaj = iTypeAction;
                var res = await oMarksService.GetUpdateResult(model);
                await LoadHistory();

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
            oAllStudentsList = await oStudentsService.GetAllStudents();
            await LoadHistory();
        }
    }
}
