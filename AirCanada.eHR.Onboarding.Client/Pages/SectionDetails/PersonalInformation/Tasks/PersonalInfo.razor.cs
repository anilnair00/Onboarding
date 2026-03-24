using System.Globalization;
using System.Threading.Tasks;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PersonalInformation.Resources;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Personal;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PersonalInformation.Tasks
{
    public partial class PersonalInfo : ChecklistTaskBase
    {
        [Parameter]
        public CommonProfile CommonProfile { get; set; }

        [Inject]
        public IStringLocalizer<SectionResources> SectionLocalizer { get; set; }

        [Parameter]
        public EventCallback EditRequested { get; set; }

        protected override SectionTask SectionTask => SectionTasks.PersonalInfo;

        protected string LanguageQueryParam => $"lang={CultureInfo.CurrentCulture.Name}";

        private async Task OnEditClick()
        {
            await EditRequested.InvokeAsync(this);
        }
    }
}
