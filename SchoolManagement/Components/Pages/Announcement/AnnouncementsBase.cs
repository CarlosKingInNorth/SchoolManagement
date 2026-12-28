using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementApi.Implem.Announcement;
using SchoolManagementLib.Announcement;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.Staffs;

namespace SchoolManagement.Components.Pages.Announcement
{
    public class AnnouncementsBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IAnnouncements oAnnouncementsService { set; get; }

        [Inject] protected IClasses oClassesService { set; get; }
        public List<Classes> oClassesList { set; get; }

        [Inject] protected IStaff oStaffService { set; get; }
        public List<Staff> oStaffList { set; get; }

        public List<Announcements> oAnnouncementsList { set; get; }
        public Announcements oOneAnnouncements { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetClassName(int? classId)
        {
            if (classId == null) return "-";
            return oClassesList?.FirstOrDefault(c => c.ID == classId)?.ClassName ?? "-";
        }

        public string GetAuthorName(int? staffId)
        {
            if (staffId == null) return "-";
            var m = oStaffList?.FirstOrDefault(s => s.ID == staffId);
            return m != null ? m.FirstName + " " + m.LastName : "-";
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Announcement Details";
            if (tPAction == 2) { modalTitle = "Edit Announcement"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Announcement"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Announcement";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save Draft";
                iTypeAction = tPAction;
                oOneAnnouncements = new Announcements { ID = 0, AudienceType = "AllParents" };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Announcements item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneAnnouncements = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Announcements model, bool publishNow = false)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.Title + "?"))
                    return;
            }

            if (publishNow)
                oOneAnnouncements.PublishedAt = DateTime.UtcNow;

            try
            {
                oOneAnnouncements.TpMaj = iTypeAction == 1 ? 1 : iTypeAction; // new draft or new publish both insert
                var res = await oAnnouncementsService.GetUpdateResult(model);
                oAnnouncementsList = await oAnnouncementsService.GetAllAnnouncements();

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
            oAnnouncementsList = await oAnnouncementsService.GetAllAnnouncements();
            oClassesList = await oClassesService.GetAllClasses();
            oStaffList = await oStaffService.GetAllStaff();
        }
    }
}
