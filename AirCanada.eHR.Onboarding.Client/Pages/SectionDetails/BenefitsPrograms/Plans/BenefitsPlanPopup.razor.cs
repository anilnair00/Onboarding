using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Plans
{
    public partial class BenefitsPlanPopup
    {
        [Inject]
        public AppState AppState { get; set; }

        [Parameter]
        public SectionTask Plan { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }
    }
}
