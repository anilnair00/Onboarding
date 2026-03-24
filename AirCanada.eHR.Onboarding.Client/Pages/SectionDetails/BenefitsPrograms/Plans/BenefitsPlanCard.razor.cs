using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Plans
{
    public partial class BenefitsPlanCard
    {
        [Parameter]
        public RenderFragment Header { get; set; }

        [Parameter]
        public string Icon { get; set; }

        [Parameter]
        public string FooterLabel { get; set; }
    }
}
