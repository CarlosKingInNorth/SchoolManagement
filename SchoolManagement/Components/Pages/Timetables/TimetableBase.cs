using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Role;
using SchoolManagementLib.Room;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Section;
using SchoolManagementLib.Staffs;
using SchoolManagementLib.Subject;
using SchoolManagementLib.Term;
using SchoolManagementLib.Timetables;

namespace SchoolManagement.Components.Pages.Timetables
{
    public class TimetableBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected ITimetable oTimetableService { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        [Inject] protected ISections oSectionsService { set; get; }
        public List<Sections> oSectionsList { set; get; }
        public List<Sections> oFilteredSectionsList { set; get; } = new();

        [Inject] protected ISubjects oSubjectsService { set; get; }
        public List<Subjects> oSubjectsList { set; get; }

        [Inject] protected IStaff oStaffService { set; get; }
        public List<Staff> oStaffList { set; get; }

        [Inject] protected IRooms oRoomsService { set; get; }
        public List<Rooms> oRoomsList { set; get; }

        [Inject] protected ITerms oTermsService { set; get; }
        public List<Terms> oTermsList { set; get; }

        public List<Timetable> oTimetableList { set; get; }
        public Timetable oOneTimetable { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public static readonly Dictionary<byte, string> DayNames = new()
        {
            { 1, "Monday" }, { 2, "Tuesday" }, { 3, "Wednesday" }, { 4, "Thursday" },
            { 5, "Friday" }, { 6, "Saturday" }, { 7, "Sunday" }
        };

        // ---------------- School-day skeleton config ----------------
        // The school day is built as: Morning periods -> Break -> Mid periods -> Lunch -> Afternoon periods.
        // Change any of these to retune the whole grid without touching the layout logic below.
        private static readonly TimeOnly DefaultDayStart = new TimeOnly(8, 0);
        private const int PeriodLengthMinutes = 40;   // every teaching period is this long
        private const int MorningPeriodsCount = 4;    // periods before the break
        private const int BreakMinutes = 20;          // break length
        private const int MidPeriodsCount = 3;        // periods between break and lunch
        private const int LunchMinutes = 40;          // lunch length
        private const int AfternoonPeriodsCount = 5;   // periods after lunch

        private class DaySlot
        {
            public TimeOnly Start;
            public TimeOnly End;
            public bool IsBreak;
            public string Label;
        }

        // Builds the fixed, ordered list of slots for one school day (periods + break + lunch),
        // all deterministic — never influenced by whatever is actually saved in the database.
        private static List<DaySlot> BuildDaySkeleton()
        {
            var slots = new List<DaySlot>();
            var cursor = DefaultDayStart;

            void AddPeriods(int count)
            {
                for (int i = 0; i < count; i++)
                {
                    var end = cursor.AddMinutes(PeriodLengthMinutes);
                    slots.Add(new DaySlot { Start = cursor, End = end, IsBreak = false });
                    cursor = end;
                }
            }

            void AddBreak(int minutes, string label)
            {
                var end = cursor.AddMinutes(minutes);
                slots.Add(new DaySlot { Start = cursor, End = end, IsBreak = true, Label = label });
                cursor = end;
            }

            AddPeriods(MorningPeriodsCount);
            AddBreak(BreakMinutes, "Break");
            AddPeriods(MidPeriodsCount);
            AddBreak(LunchMinutes, "Lunch");
            AddPeriods(AfternoonPeriodsCount);

            return slots;
        }

        public string GetClassName(int classId) => oClassesList?.FirstOrDefault(c => c.ID == classId)?.ClassName ?? "";
        public string GetSectionName(int? sectionId) => sectionId == null ? "-" : oSectionsList?.FirstOrDefault(s => s.ID == sectionId)?.SectionName ?? "-";
        public string GetSubjectName(int subjectId) => oSubjectsList?.FirstOrDefault(s => s.ID == subjectId)?.SubjectName ?? "";
        public string GetSubjectCode(int subjectId)
        {
            var name = GetSubjectName(subjectId);
            if (string.IsNullOrWhiteSpace(name)) return "";
            return name.Length <= 4 ? name.ToUpper() : name.Substring(0, 3).ToUpper();
        }
        public string GetStaffName(int staffId)
        {
            var m = oStaffList?.FirstOrDefault(s => s.ID == staffId);
            //return m != null ? m.FirstName + " " + m.LastName : "";
            return m != null ? m.LastName : "";
        }
        public string GetRoomName(int? roomId) => roomId == null ? "-" : oRoomsList?.FirstOrDefault(r => r.ID == roomId)?.RoomName ?? "-";
        public string GetTermName(int termId) => oTermsList?.FirstOrDefault(t => t.ID == termId)?.TermName ?? "";
        public string GetDayName(byte day) => DayNames.TryGetValue(day, out var name) ? name : "";

        // ---------------- Grid view ----------------
        public string activeTab = "grid"; // "grid" | "manage"
        public int filterClassId { get; set; }
        public int? filterSectionId { get; set; }
        public int filterTermId { get; set; }
        public List<Sections> filterSectionOptions { get; set; } = new();
        public bool printAllMode = false;

        public class TimetableGridData
        {
            public string Title { get; set; } = "";
            public List<TimeOnly> Boundaries { get; set; } = new();
            public List<bool> IsBreakColumn { get; set; } = new();   // parallel to Boundaries (Count - 1 entries)
            public List<string> ColumnLabel { get; set; } = new();   // "Break" / "Lunch" for break columns
            public List<byte> Days { get; set; } = new();
            public List<Timetable> Entries { get; set; } = new();
            public string GridTemplateColumns { get; set; } = "";
        }

        public class GridCell
        {
            public int Row { get; set; }
            public int ColStart { get; set; } // 0-based
            public int ColSpan { get; set; } = 1;
            public bool IsPlaceholder { get; set; }
            public bool IsBreak { get; set; }
            public string BreakLabel { get; set; }
            public byte Day { get; set; }
            public TimeOnly? SlotStart { get; set; }
            public TimeOnly? SlotEnd { get; set; }
            public List<Timetable> Entries { get; set; } = new();
        }

        protected void SetActiveTab(string tab) => activeTab = tab;

        protected void OnFilterClassChanged(ChangeEventArgs e)
        {
            filterClassId = int.TryParse(e.Value?.ToString(), out var id) ? id : 0;
            filterSectionId = null;
            filterSectionOptions = filterClassId > 0
                ? (oSectionsList?.Where(s => s.ClassId == filterClassId).ToList() ?? new())
                : new();
        }

        public List<Timetable> GetFilteredEntries()
        {
            var q = oTimetableList?.AsEnumerable() ?? Enumerable.Empty<Timetable>();
            if (filterClassId > 0) q = q.Where(t => t.ClassId == filterClassId);
            if (filterSectionId.HasValue) q = q.Where(t => t.SectionId == filterSectionId.Value || t.SectionId == null);
            if (filterTermId > 0) q = q.Where(t => t.TermId == filterTermId);
            return q.ToList();
        }

        // The grid columns always come from the fixed day skeleton (periods + break + lunch),
        // never from whatever times happen to be saved on entries — that's what previously
        // caused mismatched 20-minute columns whenever a saved entry didn't line up exactly.
        public TimetableGridData BuildGrid(List<Timetable> entries, string title)
        {
            var skeleton = BuildDaySkeleton();

            var boundaries = new List<TimeOnly>();
            var isBreakCol = new List<bool>();
            var colLabel = new List<string>();

            foreach (var slot in skeleton)
            {
                boundaries.Add(slot.Start);
                isBreakCol.Add(slot.IsBreak);
                colLabel.Add(slot.Label);
            }
            boundaries.Add(skeleton[^1].End);

            var days = new List<byte> { 1, 2, 3, 4, 5 };
            foreach (var d in entries.Select(t => t.DayOfWeek).Distinct())
                if (!days.Contains(d)) days.Add(d);
            days = days.OrderBy(d => d).ToList();

            int colCount = Math.Max(boundaries.Count - 1, 1);

            return new TimetableGridData
            {
                Title = title,
                Boundaries = boundaries,
                IsBreakColumn = isBreakCol,
                ColumnLabel = colLabel,
                Days = days,
                Entries = entries,
                GridTemplateColumns = $"70px repeat({colCount}, minmax(64px, 1fr)) 60px"
            };
        }

        // The interactive on-screen grid always shows ONE grid: the currently filtered class/section/term.
        // It never changes shape when the print buttons are clicked — printing is fully decoupled below.
        public TimetableGridData GetScreenGrid()
        {
            var filtered = GetFilteredEntries();
            var title = filterClassId > 0 ? GetClassName(filterClassId) : "All Classes";
            return BuildGrid(filtered, title);
        }

        // The print area computes its own grid(s) independently: either the same single filtered
        // grid, or one sheet per class when "Print All Classes" was clicked.
        public List<TimetableGridData> GetPrintGrids()
        {
            if (printAllMode)
            {
                var list = new List<TimetableGridData>();
                foreach (var c in oClassesList ?? new())
                {
                    var entries = (oTimetableList ?? new())
                        .Where(t => t.ClassId == c.ID && (filterTermId == 0 || t.TermId == filterTermId))
                        .ToList();
                    if (entries.Count == 0) continue;
                    list.Add(BuildGrid(entries, c.ClassName));
                }
                return list;
            }

            return new List<TimetableGridData> { GetScreenGrid() };
        }

        public (int colStart, int colSpan) GetGridPosition(Timetable item, List<TimeOnly> boundaries)
        {
            if (!item.StartTime.HasValue || !item.EndTime.HasValue) return (0, 1);

            int startIdx = boundaries.IndexOf(item.StartTime.Value);
            if (startIdx < 0)
            {
                // Legacy / manually-typed entry that doesn't land exactly on a skeleton slot —
                // snap it into the slot whose start time is the closest one at or before it,
                // instead of inventing a brand new (mismatched-width) column for it.
                startIdx = 0;
                for (int i = 0; i < boundaries.Count - 1; i++)
                    if (boundaries[i] <= item.StartTime.Value) startIdx = i;
            }

            int endIdx = boundaries.IndexOf(item.EndTime.Value);
            if (endIdx <= startIdx) endIdx = startIdx + 1;

            return (startIdx, endIdx - startIdx);
        }

        public int GetDayRowIndex(byte day, List<byte> days) => days.IndexOf(day) + 2; // row 1 = time header

        // Builds every cell of the grid: real entries (grouped for stacked/split sections),
        // an empty clickable placeholder for every open teaching slot, and a static labeled
        // (non-clickable) cell for break/lunch columns. Used by both the interactive tab and print.
        public List<GridCell> BuildCells(TimetableGridData grid)
        {
            var cells = new List<GridCell>();
            int colCount = grid.Boundaries.Count - 1;

            foreach (var day in grid.Days)
            {
                var occupied = new bool[Math.Max(colCount, 1)];
                var dayEntries = grid.Entries
                    .Where(t => t.DayOfWeek == day && t.StartTime.HasValue && t.EndTime.HasValue)
                    .ToList();

                var groups = dayEntries
                    .Select(t => new { Entry = t, Pos = GetGridPosition(t, grid.Boundaries) })
                    .GroupBy(x => x.Pos)
                    .ToList();

                foreach (var g in groups)
                {
                    var pos = g.Key;
                    for (int c = pos.colStart; c < pos.colStart + pos.colSpan && c < colCount; c++)
                        occupied[c] = true;

                    cells.Add(new GridCell
                    {
                        Row = GetDayRowIndex(day, grid.Days),
                        ColStart = pos.colStart,
                        ColSpan = pos.colSpan,
                        IsPlaceholder = false,
                        IsBreak = false,
                        Day = day,
                        Entries = g.Select(x => x.Entry).ToList()
                    });
                }

                for (int c = 0; c < colCount; c++)
                {
                    if (occupied[c]) continue;

                    bool isBreak = c < grid.IsBreakColumn.Count && grid.IsBreakColumn[c];

                    cells.Add(new GridCell
                    {
                        Row = GetDayRowIndex(day, grid.Days),
                        ColStart = c,
                        ColSpan = 1,
                        IsPlaceholder = !isBreak,   // break/lunch cells are never "add a subject" targets
                        IsBreak = isBreak,
                        BreakLabel = isBreak ? grid.ColumnLabel[c] : null,
                        Day = day,
                        SlotStart = grid.Boundaries[c],
                        SlotEnd = grid.Boundaries[c + 1]
                    });
                }
            }

            return cells;
        }

        // For print, we draw actual entries AND break/lunch labels — just not empty teaching placeholders.
        public List<GridCell> BuildPrintCells(TimetableGridData grid) =>
            BuildCells(grid).Where(c => !c.IsPlaceholder).ToList();

        protected void OpenAddForSlot(byte day, TimeOnly? start, TimeOnly? end)
        {
            iTypeAction = 1;
            modalTitle = "New Timetable Entry";
            StyleButton = "btn btn-sm btn-primary ";
            ButtonCaption = "Save";

            int classId = filterClassId > 0 ? filterClassId : (oClassesList?.FirstOrDefault()?.ID ?? 0);

            oOneTimetable = new Timetable
            {
                ID = 0,
                ClassId = classId,
                SectionId = filterSectionId,
                TermId = filterTermId > 0 ? filterTermId : (oTermsList?.FirstOrDefault()?.ID ?? 0),
                DayOfWeek = day,
                StartTime = start,
                EndTime = end
            };

            oFilteredSectionsList = classId > 0
                ? (oSectionsList?.Where(s => s.ClassId == classId).ToList() ?? new())
                : new();

            popup = true;
        }

        // "+ Period" — starts exactly where the last existing column on the grid ends,
        // and runs for one full period length (40 min) from there.
        protected void OpenAddPeriodForDay(byte day, TimetableGridData grid)
        {
            var last = grid.Boundaries.Count > 0 ? grid.Boundaries[^1] : DefaultDayStart;
            OpenAddForSlot(day, last, last.AddMinutes(PeriodLengthMinutes));
        }

        // Printing is now fully decoupled from the active tab: the print area always
        // has the correct content rendered, whether "Grid View" or "Manage Entries" is showing.
        protected async Task PrintCurrent()
        {
            printAllMode = false;
            StateHasChanged();
            await Task.Delay(50); // let the render land in the DOM before triggering print
            await JSRuntime.InvokeVoidAsync("print");
        }

        protected async Task PrintAllClasses()
        {
            printAllMode = true;
            StateHasChanged();
            await Task.Delay(50);
            await JSRuntime.InvokeVoidAsync("print");
            printAllMode = false;
            StateHasChanged();
        }

        // ---------------- Manage tab ----------------
        protected void OnClassChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var classId))
            {
                oOneTimetable.ClassId = classId;
                oOneTimetable.SectionId = null;
                oFilteredSectionsList = oSectionsList?.Where(s => s.ClassId == classId).ToList() ?? new();
            }
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Timetable Entry Details";
            if (tPAction == 2) { modalTitle = "Edit Timetable Entry"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Timetable Entry"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Timetable Entry";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneTimetable = new Timetable { ID = 0, DayOfWeek = 1, StartTime = new TimeOnly(8, 0, 0), EndTime = new TimeOnly(8, 40, 0) };
                oFilteredSectionsList = new();
            }
            else
            {
                oFilteredSectionsList = oSectionsList?.Where(s => s.ClassId == oOneTimetable.ClassId).ToList() ?? new();
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Timetable item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneTimetable = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Timetable model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this timetable entry?"))
                    return;
            }

            try
            {
                oOneTimetable.TpMaj = iTypeAction;
                var res = await oTimetableService.GetUpdateResult(model);
                oTimetableList = await oTimetableService.GetAllTimetable();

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
            oTimetableList = await oTimetableService.GetAllTimetable();
            oClassesList = await oClassesService.GetAllClasses();
            oSectionsList = await oSectionsService.GetAllSections();
            oSubjectsList = await oSubjectsService.GetAllSubjects();
            oStaffList = await oStaffService.GetAllStaff();
            oRoomsList = await oRoomsService.GetAllRooms();
            oTermsList = await oTermsService.GetAllTerms();
        }
    }
}