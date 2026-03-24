using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Resources;
using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Tasks
{
    public partial class BenefitProgramDesc : ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.BetterFitPrograms;

        public string SectionTitle => SectionResources.BenefitsProgram_title;
    }
}
