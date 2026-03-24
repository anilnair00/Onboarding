using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Travel
{
    public class SubmissionService : ISubmissionService
    {
        private readonly IHttpService _httpService;

        public SubmissionService(IHttpService httpService)
        {
            _httpService = httpService ?? throw new ArgumentNullException(nameof(httpService));
        }

        public async Task<IEnumerable<SubmissionSummary>> SearchAsync(string employeeId)
        {
            string url = $"api/admin/search?employeeId={employeeId}";
            var result = await _httpService.GetFromJsonAsync<IEnumerable<SubmissionSummary>>(url);

            return result;
        }

        public async Task<SubmissionDetails> GetSubmissionAsync(Guid id)
        {
            string url = $"api/admin/{id}";
            var result = await _httpService.GetFromJsonAsync<SubmissionDetails>(url);

            return result;
        }

        public async Task<bool> ApproveSubmissionAsync(Guid id)
        {
            string url = $"api/admin/approve/{id}";

            var result = await _httpService.PostAsync<Guid, bool>(url, id);
            return result;
        }
    }
}
