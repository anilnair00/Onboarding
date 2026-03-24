using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Entities;
using System.Globalization;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PersonalInformation.Tasks
{
    public partial class Covid19Vaccination : ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.Covid19Vaccination;

        protected string CovidToolUrlParams => $"lang={CultureInfo.CurrentCulture.Name}-ca";
    }
}
