using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Uniform
{
    public partial class Uniform : SectionDetailBase
    {
        [Inject]
        public IEmployeeProfileService EmployeeProfileService { get; set; }

        private string _IsUniformNeeded { get; set; } = "False";
        protected override Section Section => Sections.Uniform;

        protected override async Task OnInitializedAsync()
        {
            var profile = await EmployeeProfileService.GetEmployeeProfileAsync();
            _IsUniformNeeded = profile.IsUniformRequired ? "True" : "False";
            await base.OnInitializedAsync();
        }

        public async Task OnUniformNeededChangeAsync(string isNeeded)
        {
            bool isNeededValue = ValidateValue(isNeeded);
            await EmployeeProfileService.UpdateUniformRequiredAsync(isNeededValue);
            _IsUniformNeeded = isNeeded;
            StateHasChanged();
        }

        private static bool ValidateValue(string value)
        {
            if (value != null && value.Equals("True"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
