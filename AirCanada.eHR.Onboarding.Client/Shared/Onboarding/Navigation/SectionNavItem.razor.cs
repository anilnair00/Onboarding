using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using Microsoft.AspNetCore.Components;
using System;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding.Navigation
{
    public partial class SectionNavItem: IDisposable
    {
        [Parameter]
        public ChecklistSection Section { get; set; }

        [Parameter]
        public bool IsLocked { get; set; }

        [Parameter]
        public bool IsSelected { get; set; }

        [Inject]
        public AppState AppState { get; set; }

        public bool IsSectionStarted => Section.Tasks.Where(x => x.IsToComplete).Any(x => x.IsCompleted);

        public bool IsSectionCompleted => Section.Tasks.Where(x => x.IsToComplete).All(x => x.IsCompleted);

        protected override void OnInitialized()
        {
            AppState.OnChange += StateHasChanged;
        }
        public void Dispose()
        {
            AppState.OnChange -= StateHasChanged;
        }
    }
}
