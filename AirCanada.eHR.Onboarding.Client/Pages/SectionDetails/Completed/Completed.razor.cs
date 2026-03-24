using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.Completed
{
    public partial class Completed
    {
        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        [Inject]
        public AppState AppState { get; set; }
    }
}
