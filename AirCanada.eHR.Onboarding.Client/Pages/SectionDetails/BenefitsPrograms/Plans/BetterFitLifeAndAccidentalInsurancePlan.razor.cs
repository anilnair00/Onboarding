using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Plans
{
    public partial class BetterFitLifeAndAccidentalInsurancePlan
    {
        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }
    }
}
