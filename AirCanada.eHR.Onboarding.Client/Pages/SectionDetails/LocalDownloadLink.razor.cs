using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Files;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails
{
    public partial class LocalDownloadLink : NavLink
    {
        [Parameter]
        public string Page { get; set; }
        public string FullFileKey => $"{Page + Localization.CurrentLocale}";

        [Inject]
        public IDocumentService DocumentService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }


        private async Task DownloadDocument()
        {
            var fileContent = await DocumentService.DownloadDocumentAsync(FullFileKey);

            await JSRuntime.InvokeVoidAsync("openAsFile", fileContent, true);
        }

    }
}
