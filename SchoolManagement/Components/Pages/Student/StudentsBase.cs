using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.AcademicYear;
using SchoolManagementLib.Guardian;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Section;
using SchoolManagementLib.Student;

namespace SchoolManagement.Components.Pages.Student
{
    public class StudentsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IStudents oStudentsService { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        [Inject] protected ISections oSectionsService { set; get; }
        public List<Sections> oSectionsList { set; get; }
        public List<Sections> oFilteredSectionsList { set; get; } = new();

        [Inject] protected IAcademicYears oAcademicYearsService { set; get; }
        public List<AcademicYears> oAcademicYearsList { set; get; }

        [Inject] protected IGuardians oGuardiansService { set; get; }
        public List<Guardians> oGuardiansList { set; get; }

        [Inject] protected IStudentGuardians oStudentGuardiansService { set; get; }
        public List<StudentGuardians> oStudentGuardiansList { set; get; }
        public StudentGuardians oOneStudentGuardians { set; get; }

        public List<Students> oStudentsList { set; get; }
        public Students oOneStudents { set; get; }

        // Main student modal
        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        // Guardian sub-modal (nested — opened from inside a student's Details view)
        protected bool guardianPopup = false;
        public int guardianTypeAction { set; get; }
        public string guardianModalTitle { set; get; }

        public string GetClassName(int classId)
        {
            var match = oClassesList?.FirstOrDefault(c => c.ID == classId);
            return match != null ? match.ClassName : "";
        }

        public string GetSectionName(int? sectionId)
        {
            if (sectionId == null) return "-";
            var match = oSectionsList?.FirstOrDefault(s => s.ID == sectionId);
            return match != null ? match.SectionName : "-";
        }

        public string GetAcademicYearName(int academicYearId)
        {
            var match = oAcademicYearsList?.FirstOrDefault(a => a.ID == academicYearId);
            return match != null ? match.YearName : "";
        }

        protected void OnClassChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var classId))
            {
                oOneStudents.ClassId = classId;
                oOneStudents.SectionId = null;
                oFilteredSectionsList = oSectionsList?.Where(s => s.ClassId == classId).ToList() ?? new();
            }
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Student Details";
            if (tPAction == 2) { modalTitle = "Edit Student"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Student"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Student";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneStudents = new Students { ID = 0, EnrollmentDate = DateTime.Today, Status = "Active" };
                oFilteredSectionsList = new();
            }
            else
            {
                oFilteredSectionsList = oSectionsList?.Where(s => s.ClassId == oOneStudents.ClassId).ToList() ?? new();
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected async void EditData(Students item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneStudents = item;
            ShowPopUp(iTypeAction);

            if (TpAction == 0)
            {
                oStudentGuardiansList = await oStudentGuardiansService.GetStudentGuardians(item.ID);
                StateHasChanged();
            }
        }

        protected async Task SaveDocVal(Students model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.FirstName + " " + model.LastName + "?"))
                    return;
            }

            try
            {
                oOneStudents.TpMaj = iTypeAction;
                var res = await oStudentsService.GetUpdateResult(model);
                oStudentsList = await oStudentsService.GetAllStudents();

                var message = res?.Result ?? "No response received from the server";
                await JSRuntime.InvokeVoidAsync("alert", message);
                if (message.Trim().Length < 30) ClosePopUp();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        // ---------------- Guardian sub-modal ----------------

        protected void ShowGuardianPopUp(int tPAction)
        {
            guardianTypeAction = tPAction;
            guardianModalTitle = tPAction == 1 ? "Link Guardian" : tPAction == 2 ? "Edit Link" : "Remove Link";
            if (tPAction == 1)
            {
                oOneStudentGuardians = new StudentGuardians { ID = 0, StudentId = oOneStudents.ID };
            }
            guardianPopup = true;
        }

        protected void EditGuardianLink(StudentGuardians item, int TpAction)
        {
            oOneStudentGuardians = item;
            ShowGuardianPopUp(TpAction);
        }

        protected void CloseGuardianPopUp() => guardianPopup = false;

        protected async Task SaveGuardianLink(StudentGuardians model)
        {
            if (guardianTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Remove this guardian link?"))
                    return;
            }

            try
            {
                oOneStudentGuardians.TpMaj = guardianTypeAction;
                var res = await oStudentGuardiansService.GetUpdateResult(model);
                oStudentGuardiansList = await oStudentGuardiansService.GetStudentGuardians(oOneStudents.ID);

                var message = res?.Result ?? "No response received from the server";
                await JSRuntime.InvokeVoidAsync("alert", message);
                if (message.Trim().Length < 30) CloseGuardianPopUp();
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }

        protected override async Task OnInitializedAsync()
        {
            oStudentsList = await oStudentsService.GetAllStudents();
            oClassesList = await oClassesService.GetAllClasses();
            oSectionsList = await oSectionsService.GetAllSections();
            oAcademicYearsList = await oAcademicYearsService.GetAllAcademicYears();
            oGuardiansList = await oGuardiansService.GetAllGuardians();
        }
    }
}
