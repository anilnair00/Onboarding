using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System;

using SectionEnum = AirCanada.eHR.Onboarding.Entities.Section;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding.Navigation
{
    public partial class NavigationButtons : IDisposable
    {
        [Parameter]
        public SectionEnum Section { get; set; }

        [Inject]
        public AppState AppState { get; set; }

        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        protected override void OnInitialized()
        {
            AppState.OnChange += StateHasChanged;
            base.OnInitialized();
        }

        private void NavigateTo(SectionEnum section)
        {
            AppState.ChangeCurrentSection(section);
        }

        public void Dispose()
        {
            AppState.OnChange -= StateHasChanged;
        }

    }
}
