using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Pages.Admin.TravelPrivileges
{
    public partial class SubmissionSearch
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Parameter]
        public string EmployeeId { get; set; } = string.Empty;

        public void SearchEmployee()
        {
            NavigationManager.NavigateTo($"Admin/TravelPrivileges/{EmployeeId}");
        }

    }
}
