using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Plans
{
    public partial class GroupDisabilityIncomeProtection_CALDA_ACPA
    {
        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }
    }
}
