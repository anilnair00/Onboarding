using PageUrls = AirCanada.eHR.Core.UI.Helpers.CommonUIConstants.PageUrls;
using AirCanada.eHR.Core.UI.Interfaces.Proxy.Network;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using AirCanada.eHR.Onboarding.Client.Properties;

namespace AirCanada.eHR.Onboarding.Client.Shared
{
    public partial class KbArticle
    {
        [Parameter]
        public string Document { get; set; }

        [Parameter]
        public KbDocumentType DocumentType { get; set; }

        [Inject]
        public IConfiguration Configuration { get; set; }

        [Inject]
        public INetworkService NetworkService { get; set; }

        private string _Url;

        private bool _preventDefault = false;

        protected override async Task OnInitializedAsync()
        {
            var networkUrl = Configuration[$"Generic:{PageUrls.NetworkStatus}"];
            var isIntranet = await NetworkService.CheckNetworkIsIntranetAsync(networkUrl);
            var connexConfig = $"{Constants.HrConnexRootPage}{(isIntranet ? "Intranet" : "Extranet")}";

            var connex = Configuration[connexConfig];
            var airCode = Configuration[Document];

            _Url = $"{connex}/selfservice/servlet/kb/document?DOC={DocumentType.Code}/{airCode}.xml&transformerId=policiesTransformer";

            await base.OnInitializedAsync();
        }
    }
}
