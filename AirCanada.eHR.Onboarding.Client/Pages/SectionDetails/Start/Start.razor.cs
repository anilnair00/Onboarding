using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Start
{
    public partial class Start: IDisposable
    {
        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        [Inject]
        public AppState AppState { get; set; }
    
        private void OnStart()
        {
            AppState.ChangeCurrentSection(Sections.Onboarding);
        }

        protected override void OnInitialized()
        {      
            AppState.OnChange += StateHasChanged;
            base.OnInitialized();
        }

        public void Dispose()
        {
            AppState.OnChange -= StateHasChanged;
        }
    }
}
