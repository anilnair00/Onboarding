using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Admin;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IHttpService _httpService;

        public AdminService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public Task<bool> ApproveDependentsAsync(IEnumerable<Dependent> dependents)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Dependent>> GetDependentsAsync(string employeeId)
        {
            string url = $"api/admin/search/{employeeId}";
            var dependents = await _httpService.GetFromJsonAsync<List<Dependent>>(url);
            return dependents;
        }

        public async Task<Attachment> GetAttachmentAsync(Guid id)
        {
            string url = $"api/admin/attachment/{id}";
            return await _httpService.GetFromJsonAsync<Attachment>(url);
        }
    }
}
