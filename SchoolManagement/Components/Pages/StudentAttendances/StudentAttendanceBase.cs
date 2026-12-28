using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Section;
using SchoolManagementLib.Student;
using SchoolManagementLib.StudentAttendances;

namespace SchoolManagement.Components.Pages.StudentAttendances
{
    public class StudentAttendanceBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IStudentAttendance oStudentAttendanceService { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        [Inject] protected ISections oSectionsService { set; get; }
        public List<Sections> oSectionsList { set; get; }
        public List<Sections> oFilteredSectionsList { set; get; } = new();

        [Inject] protected IStudents oStudentsService { set; get; }
        public List<Students> oAllStudentsList { set; get; }

        // ---------------- Roster marker ----------------
        public int rosterClassId { set; get; }
        public int? rosterSectionId { set; get; }
        public DateTime rosterDate { set; get; } = DateTime.Today;
        public List<StudentAttendance> oRosterList { set; get; } = new();
        public bool rosterLoaded = false;

        protected void OnRosterClassChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var classId))
            {
                rosterClassId = classId;
                rosterSectionId = null;
                oFilteredSectionsList = oSectionsList?.Where(s => s.ClassId == classId).ToList() ?? new();
            }
        }

        protected async Task LoadRoster()
        {
            if (rosterClassId == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Choose a class first.");
                return;
            }

            var classStudents = oAllStudentsList
                .Where(s => s.ClassId == rosterClassId
                            && (rosterSectionId == null || s.SectionId == rosterSectionId)
                            && s.Status == "Active")
                .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
                .ToList();

            // Pull any records already saved for this class/section/date so the
            // roster opens pre-filled rather than defaulting everyone to blank.
            var existing = await oStudentAttendanceService.GetStudentAttendance(
                classId: rosterClassId, sectionId: rosterSectionId, attendanceDate: rosterDate);

            oRosterList = classStudents.Select(s =>
            {
                var match = existing.FirstOrDefault(a => a.StudentId == s.ID);
                return match ?? new StudentAttendance
                {
                    StudentId = s.ID,
                    ClassId = rosterClassId,
                    SectionId = rosterSectionId,
                    AttendanceDate = rosterDate,
                    Status = "Present"
                };
            }).ToList();

            // Keep the student's display name attached to each roster row —
            // GetAllStudents doesn't populate it via Ps_GetStudentAttendance
            // for brand-new (never-saved) rows.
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
            try
            {
                foreach (var row in oRosterList)
                {
                    row.ClassId = rosterClassId;
                    row.SectionId = rosterSectionId;
                    row.AttendanceDate = rosterDate;
                    row.TpMaj = 1; // insert branch is an upsert — safe to resubmit
                    await oStudentAttendanceService.GetUpdateResult(row);
                }

                await JSRuntime.InvokeVoidAsync("alert", $"Attendance saved for {oRosterList.Count} students.");
                await LoadHistory();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        // ---------------- History / corrections table ----------------
        public DateTime historyFrom { set; get; } = DateTime.Today.AddDays(-7);
        public DateTime historyTo { set; get; } = DateTime.Today;
        public List<StudentAttendance> oHistoryList { set; get; }

        protected async Task LoadHistory()
        {
            oHistoryList = await oStudentAttendanceService.GetStudentAttendance(
                dateFrom: historyFrom, dateTo: historyTo);
        }

        public StudentAttendance oOneStudentAttendance { set; get; }
        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Attendance Details";
            if (tPAction == 2) { modalTitle = "Edit Attendance"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Attendance"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(StudentAttendance item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneStudentAttendance = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(StudentAttendance model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this attendance record?"))
                    return;
            }

            try
            {
                oOneStudentAttendance.TpMaj = iTypeAction;
                var res = await oStudentAttendanceService.GetUpdateResult(model);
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
            oClassesList = await oClassesService.GetAllClasses();
            oSectionsList = await oSectionsService.GetAllSections();
            oAllStudentsList = await oStudentsService.GetAllStudents();
            await LoadHistory();
        }
    }
}
