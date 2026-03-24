using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails
{
    public class SectionDetailBase: ComponentBase
    {
        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        [Inject]
        public AppState AppState { get; set; }

        protected virtual Section Section { get; }

        protected ChecklistSection ChecklistSection => AppState.ChecklistSections.Single(s => s.Section == Section);
    }
}
