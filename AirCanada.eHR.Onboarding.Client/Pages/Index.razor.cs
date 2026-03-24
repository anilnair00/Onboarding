using AirCanada.eHR.Onboarding.Client.Services;
using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Pages
{
    public partial class Index : ComponentBase
    {
        [Inject]
        public AppState AppState { get; set; }

        protected override void OnInitialized()
        {
            var firstSection = AppState.GetFirstIncompleteSection();
            AppState.ChangeCurrentSection(firstSection);
        }
    }
}
