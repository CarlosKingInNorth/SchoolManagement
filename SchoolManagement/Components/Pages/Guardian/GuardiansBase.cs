using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SchoolManagementLib.Guardian;

namespace SchoolManagement.Components.Pages.Guardian
{
    public class GuardiansBase : ComponentBase
    {
        [Inject] protected IJSRuntime JSRuntime { get; set; }
        [Inject] protected IGuardians oGuardiansService { set; get; }

        public List<Guardians> oGuardiansList { set; get; }
        public Guardians oOneGuardians { set; get; }

        protected bool popup = false;
        public string StyleButton { set; get; }
        public string ButtonCaption { set; get; }
        public string modalTitle { set; get; }
        public int iTypeAction { set; get; }

        protected void ShowPopUp(int tPAction)
        {
            if (tPAction == 0) modalTitle = "Guardian Details";
            if (tPAction == 2) { modalTitle = "Edit Guardian"; StyleButton = "btn btn-sm btn-primary "; ButtonCaption = "Save"; }
            else if (tPAction == 3) { modalTitle = "Delete Guardian"; StyleButton = "btn btn-sm btn-danger "; ButtonCaption = "Delete"; }
            if (tPAction == 1)
            {
                modalTitle = "New Guardian";
                StyleButton = "btn btn-sm btn-primary ";
                ButtonCaption = "Save";
                iTypeAction = tPAction;
                oOneGuardians = new Guardians { ID = 0 };
            }
            popup = true;
        }

        protected void ClosePopUp() => popup = false;

        protected void EditData(Guardians item, int TpAction)
        {
            iTypeAction = TpAction;
            oOneGuardians = item;
            ShowPopUp(iTypeAction);
        }

        protected async Task SaveDocVal(Guardians model)
        {
            if (iTypeAction == 3)
            {
                if (!await JSRuntime.InvokeAsync<bool>("confirm", "Do you really want to Delete " + model.FirstName + " " + model.LastName + "?"))
                    return;
            }

            try
            {
                oOneGuardians.TpMaj = iTypeAction;
                var res = await oGuardiansService.GetUpdateResult(model);
                oGuardiansList = await oGuardiansService.GetAllGuardians();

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
            oGuardiansList = await oGuardiansService.GetAllGuardians();
        }
    }
}
