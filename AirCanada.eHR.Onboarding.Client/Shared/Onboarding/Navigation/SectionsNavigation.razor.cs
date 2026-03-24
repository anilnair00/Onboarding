using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using Microsoft.AspNetCore.Components;
using System;

using SectionEnum = AirCanada.eHR.Onboarding.Entities.Section;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding.Navigation
{
    public partial class SectionsNavigation: ComponentBase, IDisposable
    {
        [Inject]
        public AppState AppState { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Parameter]
        public EventCallback NavigateToSectionDetail { get; set; }

        [Parameter]
        public bool IsMinimized { get; set; }

        private SectionEnum SelectedSection => AppState.CurrentSection;

        public void Dispose()
        {
            AppState.OnChange -= StateHasChanged;
            AppState.OnSectionChange -= OnSectionChanged;
        }

        protected override void OnInitialized()
        {
            AppState.OnChange += StateHasChanged;
            AppState.OnSectionChange += OnSectionChanged;

            if (AppState.IsInitialized && AppState.CurrentSection != null)
            {
                OnSectionChanged();
            }

            base.OnInitialized();
        }

        private  void Navigate(ChecklistSection section)
        {
            AppState.ChangeCurrentSection(section.Section);
        }

        private void OnSectionChanged()
        {
            NavigationManager.NavigateTo(AppState.CurrentSection.Code);
            NavigateToSectionDetail.InvokeAsync(this);
        }
    }
}
