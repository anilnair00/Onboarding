using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Properties;
using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PayInformation.Tasks
{
    public partial class ViewPayStatements : ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.ViewPayStatements;

        private string PayDates => $"{Constants.PayDatesPage}{Localization.CurrentLocale}";
    }
}
