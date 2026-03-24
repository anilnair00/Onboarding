using AirCanada.eHR.Onboarding.Client.Pages.Admin.Resources;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.Admin.TravelPrivileges
{
    public partial class Submissions
    {
        [Inject]
        public ISubmissionService SubmissionService { get; set; }

        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        [Parameter]
        public string EmployeeId { get; set; }

        private IEnumerable<SubmissionSummary> Items { get; set; }

        private int[] _pageSizeOptions = new int[] { 10, 20, 30 };

        protected override async Task OnInitializedAsync()
        {
            await SearchEmployeeDependentsAsync();
        }
        protected override async Task OnParametersSetAsync()
        {
            await SearchEmployeeDependentsAsync();
        }

        public async Task SearchEmployeeDependentsAsync()
        {
            Items = await SubmissionService.SearchAsync(EmployeeId);

            StateHasChanged();
        }
    }
}
