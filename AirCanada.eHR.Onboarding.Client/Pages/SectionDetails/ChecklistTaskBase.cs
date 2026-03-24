using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails
{
    public class ChecklistTaskBase: ComponentBase, IDisposable
    {
        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        [Inject]
        public AppState AppState { get; set; }

        protected Section Section => SectionTask.Section;

        protected string ChecklistTaskName => SectionTask.Name;

        protected virtual SectionTask SectionTask { get; }

        protected ChecklistTask ChecklistTask => AppState.ChecklistTasks.Single(t => t.Task == SectionTask);

        protected override void OnInitialized()
        {
            AppState.OnSectionChange += LoadSection;
            base.OnInitialized();
        }

        private void LoadSection()
        {
            StateHasChanged();
        }

        protected bool IsComplete
        {
            get => ChecklistTask.IsCompleted;
            set => AppState.MarkAsCompletedAsync(ChecklistTask, value).Wait();
        }

        protected async Task SetCompleteAsync()
        {
            await AppState.MarkAsCompletedAsync(ChecklistTask, !ChecklistTask.IsCompleted);
        }

        public virtual void Dispose() => AppState.OnChange -= LoadSection;
    }
}
