using AirCanada.eHR.Onboarding.Client.Helpers;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms
{
    public partial class WarningLondonProject
    {
        [Inject]
        public IOptions<LondonProjectMilestones> LondonProjectMilestones { get; set; }
    }
}
