using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Shared
{
    public partial class TaskToComplete
    {
        [Parameter]
        public RenderFragment Checkbox { get; set; }

        [Parameter]
        public bool IsRequired { get; set; }

        [Parameter]
        public string Title { get; set; }
    }
}
