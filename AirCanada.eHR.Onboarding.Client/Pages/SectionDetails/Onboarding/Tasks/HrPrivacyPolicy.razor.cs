using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Onboarding.Tasks
{
    public partial class HrPrivacyPolicy : ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.HrPrivacyPolicyBranch18Only;
    }
}
