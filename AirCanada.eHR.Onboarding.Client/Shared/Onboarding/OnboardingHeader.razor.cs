using System;
using System.Threading.Tasks;
using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding
{
    public class DataItem
    {
        public string Tasks { get; set; }
        public double Completed { get; set; }
    }

    public partial class OnboardingHeader : ComponentBase, IDisposable
    {
        public CommonProfile CommonProfile { get; set; }

        [Parameter]
        public bool IsSmallMode { get; set; } = false;

        [Inject]
        public AppState AppState { get; set; }

        [Inject]
        public IEmployeeProfileService EmployeeProfileService { get; set; }

        private string EmployeeName => CommonProfile?.EmployeeName;

        private TaskProgressStatus Progress => AppState.TaskProgressStatus;

        private int PercentProgress => TotalTasks == 0 ? 0 : Convert.ToInt32((CompletedTasks * 1.0 / TotalTasks) * 100);

        private int CompletedTasks => Progress.Completed;

        private int TotalTasks => Progress.Total;

        DataItem[] donutProgress => new DataItem[2] {
            new DataItem { Completed = CompletedTasks,},
            new DataItem { Completed = TotalTasks - CompletedTasks },
        };

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            AppState.OnChange += StateHasChanged;
            CommonProfile = await EmployeeProfileService.GetCommonEmployeeProfileAsync();
        }

        public void Dispose()
        {
            AppState.OnChange -= StateHasChanged;
        }
    }
}
