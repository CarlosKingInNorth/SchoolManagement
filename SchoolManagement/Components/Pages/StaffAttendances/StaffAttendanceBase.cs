using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.StaffAttendances;
using SchoolManagementLib.Staffs;

namespace SchoolManagement.Components.Pages.StaffAttendances
{
    public class StaffAttendanceBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IStaffAttendance oStaffAttendanceService { set; get; }

        [Inject] protected IStaff oStaffService { set; get; }
        public List<Staff> oAllStaffList { set; get; }

        // ---------------- Roster marker ----------------
        public DateTime rosterDate { set; get; } = DateTime.Today;
        public List<StaffAttendance> oRosterList { set; get; } = new();
        public bool rosterLoaded = false;

        protected async Task LoadRoster()
        {
            var activeStaff = oAllStaffList.Where(s => s.IsActive)
                .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();

            var existing = await oStaffAttendanceService.GetStaffAttendance(dateFrom: rosterDate, dateTo: rosterDate);

            oRosterList = activeStaff.Select(s =>
            {
                var match = existing.FirstOrDefault(a => a.StaffId == s.ID);
                return match ?? new StaffAttendance
                {
                    StaffId = s.ID,
                    AttendanceDate = rosterDate,
                    Status = "Present"
                };
            }).ToList();

            foreach (var row in oRosterList)
            {
                var s = activeStaff.FirstOrDefault(x => x.ID == row.StaffId);
                if (s != null) row.StaffName = s.FirstName + " " + s.LastName;
            }

            rosterLoaded = true;
        }

        protected async Task SaveRoster()
        {
            var errors = new List<string>();
            int ok = 0;

            foreach (var row in oRosterList)
            {
                row.AttendanceDate = rosterDate;
                row.TpMaj = 1;

                var res = await oStaffAttendanceService.GetUpdateResult(row);

                if (res == null || string.IsNullOrWhiteSpace(res.Result))
                {
                    errors.Add($"{row.StaffName}: no response from server");
                }
                else if (res.Result.Contains("error", StringComparison.OrdinalIgnoreCase)
                      || res.Result.StartsWith("Error "))
                {
                    errors.Add($"{row.StaffName}: {res.Result}");
                }
                else
                {
                    ok++;
                }
            }


            if (errors.Count == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Attendance saved for {ok} staff.");
            }
            else
            {
                var msg = $"Saved {ok} of {oRosterList.Count}.\nErrors:\n" + string.Join("\n", errors);
                await JSRuntime.InvokeVoidAsync("alert", msg);
            }

            await LoadHistory();
        }
        protected void ClockIn(StaffAttendance row)
        {
            row.CheckInTime = TimeOnly.FromDateTime(DateTime.Now); // or TimeOnly.FromDateTime(DateTime.Now) if you switch types
            StateHasChanged();
        }

        protected void ClockOut(StaffAttendance row)
        {
            row.CheckOutTime = TimeOnly.FromDateTime(DateTime.Now);
            StateHasChanged();
        }

        // ---------------- History / corrections table ----------------
        public DateTime historyFrom { set; get; } = DateTime.Today.AddDays(-7);
        public DateTime historyTo { set; get; } = DateTime.Today;
        public List<StaffAttendance> oHistoryList { set; get; }

        protected async Task LoadHistory()
        {
            oHistoryList = await oStaffAttendanceService.GetStaffAttendance(dateFrom: historyFrom, dateTo: historyTo);
        }

        public StaffAttendance oOneStaffAttendance { set; get; }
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

        protected void EditData(StaffAttendance item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneStaffAttendance = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(StaffAttendance model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete this attendance record?"))
                    return;
            }

            try
            {
                oOneStaffAttendance.TpMaj = iTypeAction;
                var res = await oStaffAttendanceService.GetUpdateResult(model);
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
            oAllStaffList = await oStaffService.GetAllStaff();
            await LoadHistory();
        }
    }
}
