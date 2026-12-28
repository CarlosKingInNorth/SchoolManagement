using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Role;
using SchoolManagementLib.Staffs;

namespace SchoolManagement.Components.Pages.Staffs
{
    public class StaffBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IStaff oStaffService { set; get; }

        [Inject] protected IRoles oRolesService { set; get; }
        public List<Roles> oRolesList { set; get; }

        public List<Staff> oStaffList { set; get; }
        public Staff oOneStaff { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        public string GetRoleName(int roleId)
        {
            var match = oRolesList?.FirstOrDefault(r => r.ID == roleId);
            return match != null ? match.Descript : "";
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Staff Details";
            if (tPAction == 2) { modalTitle = "Edit Staff"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Staff"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Staff Member";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneStaff = new Staff { ID = 0, IsActive = true, HireDate = DateTime.Today };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Staff item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneStaff = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Staff model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.FirstName + " " + model.LastName + "?"))
                    return;
            }

            try
            {
                oOneStaff.TpMaj = iTypeAction;
                var res = await oStaffService.GetUpdateResult(model);
                oStaffList = await oStaffService.GetAllStaff();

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
            oStaffList = await oStaffService.GetAllStaff();
            oRolesList = await oRolesService.GetAllRoles();
        }
    }
}
