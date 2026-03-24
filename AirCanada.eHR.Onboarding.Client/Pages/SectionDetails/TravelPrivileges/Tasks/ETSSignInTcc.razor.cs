using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Properties;
using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.TravelPrivileges.Tasks
{
    public partial class ETSSignInTcc : ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.ETSSignInTCC;

        private string ETSUserGuide => $"{Constants.ETSUserGuidePage}{Localization.CurrentLocale}";
    }
}
