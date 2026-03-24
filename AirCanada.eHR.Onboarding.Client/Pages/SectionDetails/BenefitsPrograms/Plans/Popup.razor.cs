using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Plans
{
    public partial class Popup
    {
        [Parameter]
        public SectionTask Plan { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }
    }
}
