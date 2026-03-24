using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Tasks.PensionPlanTCC.Unions
{
    public partial class MGMT_ATS
    {
        [Inject]
        public IStringLocalizer<SectionResources> Localizer { get; set; }
    }
}
