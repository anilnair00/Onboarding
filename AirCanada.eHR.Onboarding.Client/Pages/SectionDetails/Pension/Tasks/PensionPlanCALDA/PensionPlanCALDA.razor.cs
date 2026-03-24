using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Resources;
using AirCanada.eHR.Onboarding.Client.Properties;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Pension.Tasks.PensionPlanCALDA
{
    public partial class PensionPlanCALDA : ChecklistTaskBase
    {
        [Inject]
        public IConfiguration Configuration { get; set; }

        protected override SectionTask SectionTask => SectionTasks.PensionPlanCALDA;

        protected string StepsToComplete =>
            SectionResources.Pension_CALDA_list1.Replace("{PensionBulletinCALDAPage}", Configuration[$"{Constants.PensionBulletinCALDAPage}{Localization.CurrentLocale}"]);
    }
}
