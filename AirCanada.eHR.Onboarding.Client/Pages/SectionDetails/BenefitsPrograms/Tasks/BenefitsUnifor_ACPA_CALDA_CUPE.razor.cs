using AirCanada.eHR.Onboarding.Client.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Resources;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using System;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Tasks
{
    public partial class BenefitsUnifor_ACPA_CALDA_CUPE : ChecklistTaskBase
    {
        [Inject]
        public IOptions<LondonProjectMilestones> LondonProjectMilestones { get; set; }

        protected override SectionTask SectionTask => SectionTasks.BenefitsUniforAcpaCaldaCupe;

        public string SectionTitle => DateTime.Parse("2024-02-10") > DateTime.UtcNow
            ? SectionResources.BenefitsPrograms_Unifor_ACPA_CALDA_CUPE_title
            : SectionResources.BenefitsProgram_title;
    }
}
