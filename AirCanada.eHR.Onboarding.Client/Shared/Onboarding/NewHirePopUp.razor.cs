using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding
{
    public partial class NewHirePopUp
    {
        [Parameter]
        public bool ShowConfirmation { get; set; }

        [Inject]
        public IEmployeeProfileService EmployeeProfileService { get; set; }

        public async Task UpdateNewHireAsync(bool isNeeded)
        {
            ShowConfirmation = false;
            await EmployeeProfileService.UpdateNewHireAsync(isNeeded);
            StateHasChanged();
        }
    }
}
