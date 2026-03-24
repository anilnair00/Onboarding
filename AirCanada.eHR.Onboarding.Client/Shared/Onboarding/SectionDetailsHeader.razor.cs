using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding
{
    public partial class SectionDetailsHeader
    {
        [Parameter]
        public string Title { get; set; }
    }
}
