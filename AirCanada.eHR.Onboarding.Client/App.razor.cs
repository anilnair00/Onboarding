using AirCanada.eHR.Onboarding.Client.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace AirCanada.eHR.Onboarding.Client
{
    public partial class App
    {
        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        public App()
        {
            
        }
    }
}
