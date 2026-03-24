using AirCanada.eHR.Onboarding.Client.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using System;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension
{
    public partial class AnyQuestions
    {
        [Parameter]
        public string MessageText { get; set; }

        [Inject]
        public IOptions<LondonProjectMilestones> LondonProjectMilestones { get; set; }

        private MarkupString Text => new MarkupString(string.Format(MessageText, ManulifePhoneNumber));

        private string ManulifePhoneNumber => DateTime.Parse("2024-02-10") >= DateTime.UtcNow
                ? SectionResources.Manulife_phone_number
                : SectionResources.Manulife_phone_number_lp;
    }
}
