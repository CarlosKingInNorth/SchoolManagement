using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib;
using SchoolManagementLib.Role;

namespace SchoolManagement.Components.Pages.Role
{
    public class RolesBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IRoles oRolesService { set; get; }

        public List<Roles> oRolesList { set; get; }
        public Roles oOneRoles { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Role Details";
            if (tPAction == 2) { modalTitle = "Edit Role"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Role"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Role";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneRoles = new Roles { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Roles item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneRoles = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Roles model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.Descript + "?"))
                    return;
            }

            try
            {
                oOneRoles.TpMaj = iTypeAction;
                var res = await oRolesService.GetUpdateResult(model);
                oRolesList = await oRolesService.GetAllRoles();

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
            oRolesList = await oRolesService.GetAllRoles();
        }
    }
}