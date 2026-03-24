using Microsoft.AspNetCore.Components;

namespace AirCanada.eHR.Onboarding.Client.Shared
{
    public partial class TaskToCompleteNonHeader
    {
        [Parameter]
        public RenderFragment Checkbox { get; set; }

        [Parameter]
        public bool IsRequired { get; set; }

        [Parameter]
        public string Title { get; set; }
    }
}
