using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using System.Collections.Generic;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Checklist
{
    public class SectionService: ISectionService
    {
        private readonly IHttpService _httpService;

        public SectionService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<List<ChecklistSection>> GetAllSectionsAsync()
        {
            string url = $"api/sections";
            var sections = await _httpService.GetFromJsonAsync<List<ChecklistSection>>(url);
            return sections;
        }
    }
}
