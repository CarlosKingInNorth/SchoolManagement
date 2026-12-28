using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagement.ModelData;
using SchoolManagementLib.SchoolProfiles;

namespace SchoolManagement.Components.Pages.SchoolProfiles
{
    public class SchoolProfileBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected Blazored.SessionStorage.ISessionStorageService osessionStorage { get; set; }
        [Inject] protected ISchoolProfile oProfileService { set; get; }

        public LoggedUserSession oUserSession; // TODO: rename to your school-side session model if named differently

        public SchoolProfile oProfile { set; get; }
        public bool editMode { set; get; } = false;

        protected override async Task OnInitializedAsync()
        {
            oProfile = await oProfileService.GetProfile();
            //await JSRuntime.InvokeVoidAsync("alert", oProfile.Count);


            // No row yet - prep an empty one so the form has something to bind to
            if (oProfile == null)
            {
                oProfile = new SchoolProfile { ID = 0 };
                editMode = true; // force edit mode on very first setup
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    oUserSession = await osessionStorage.GetItemAsync<LoggedUserSession>("SavedUserSession");
                    StateHasChanged();
                }
                catch (Exception ex)
                {
                    await JSRuntime.InvokeVoidAsync("console.error", "Failed to load session: " + ex.Message);
                }
            }
        }

        protected void EnterEditMode() => editMode = true;

        protected void CancelEdit()
        {
            editMode = false;
        }

        protected async Task SaveProfile()
        {
            oProfile.TpMaj = oProfile.ID == 0 ? 1 : 2;

            try
            {
                var res = await oProfileService.GetUpdateResult(oProfile);
                await JSRuntime.InvokeVoidAsync("alert", res?.Result ?? "No response received from the server");

                oProfile = await oProfileService.GetProfile();
                editMode = false;
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
        }
    }
}