using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Resources;
using AirCanada.eHR.Onboarding.Client.Properties;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Tasks.PensionPlanCAE
{
    public partial class PensionPlanCAE : ChecklistTaskBase
    {
        [Inject]
        public IConfiguration Configuration { get; set; }
        protected override SectionTask SectionTask => SectionTasks.PensionPlanCAE;

        protected string StepsToComplete =>
          SectionResources.Pension_CAE_list1.Replace("{PensionBulletinCAEPage}", Configuration[$"{Constants.PensionBulletinCAEPage}{Localization.CurrentLocale}"]);
    }
}
