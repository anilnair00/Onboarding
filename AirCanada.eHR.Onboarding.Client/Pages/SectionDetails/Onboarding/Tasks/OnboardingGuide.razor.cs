using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Properties;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Onboarding.Tasks
{
    public partial class OnboardingGuide: ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.OnboardingGuide;

        [Inject]
        public IConfiguration Configuration { get; set; }

        public string WelcomeVideoUrl => Configuration[$"{Constants.OnboardingWelcomeVideo}{Localization.CurrentLocale}"];
    }
}
