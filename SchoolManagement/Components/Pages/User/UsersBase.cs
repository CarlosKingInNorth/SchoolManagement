using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Role;
using SchoolManagementLib.Staffs;
using SchoolManagementLib.User;
using System.Security.Cryptography;
using System.Text;

namespace SchoolManagement.Components.Pages.User
{
    public class UsersBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IUsers oUsersService { set; get; }

        [Inject] protected IRoles oRolesService { set; get; }
        public List<Roles> oRolesList { set; get; }

        [Inject] protected IStaff oStaffService { set; get; }
        public List<Staff> oStaffList { set; get; }

        public List<Users> oUsersList { set; get; }
        public Users oOneUsers { set; get; }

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

        public string GetStaffName(int? staffId)
        {
            if (staffId == null) return "-";
            var match = oStaffList?.FirstOrDefault(s => s.ID == staffId);
            return match != null ? match.FirstName + " " + match.LastName : "-";
        }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "User Details";
            if (tPAction == 2) { modalTitle = "Edit User"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete User"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New User Account";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneUsers = new Users { ID = 0, IsActive = true };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Users item, int TpAction)
        {
            iTypeAction = TpAction;

            if (TpAction == 1)
            {
                // "Add New" — let ShowPopUp build the blank record
                ShowPopUp(iTypeAction);
                return;
            }

            oOneUsers = item;
            oOneUsers.NewPassword = ""; // never pre-fill a password field
            ShowPopUp(iTypeAction);
        }

        // Placeholder hashing — see the file-level note about swapping
        // this for BCrypt/Argon2 or PasswordHasher<T> in production.
        private static string HashPassword(string plainText)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));
            return Convert.ToBase64String(bytes);
        }

        protected async Task SaveDocVal(Users model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.Username + "?"))
                    return;
            }

            try
            {
                oOneUsers.TpMaj = iTypeAction;

                // Only touch PasswordHash if a new password was actually typed —
                // otherwise the existing hash (already on oOneUsers) is sent back as-is.
                if (!string.IsNullOrWhiteSpace(model.NewPassword))
                    oOneUsers.PasswordHash = HashPassword(model.NewPassword);

                var res = await oUsersService.GetUpdateResult(model);
                oUsersList = await oUsersService.GetAllUsers();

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
            oUsersList = await oUsersService.GetAllUsers();
            oRolesList = await oRolesService.GetAllRoles();
            oStaffList = await oStaffService.GetAllStaff();
        }
    }
}
