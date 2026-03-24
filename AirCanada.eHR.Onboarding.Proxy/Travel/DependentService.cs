using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Travel
{
    public class DependentService: IDependentService
    {
        private readonly IHttpService _httpService;

        public DependentService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<List<Dependent>> AddDependentAsync(Dependent dependent)
        {
            string url = $"api/dependents";
            var allDependents = await _httpService.PostAsync<Dependent, List<Dependent>>(url, dependent);
            return allDependents;
        }

        public async Task<List<Dependent>> UpdateDependentAsync(Dependent dependent)
        {
            string url = $"api/dependents/{dependent.Id}";
            var allDependents = await _httpService.PutAsync<Dependent, List<Dependent>>(url, dependent);
            return allDependents;
        }

        public async Task DeleteDependentAsync(Guid dependentId)
        {
            string url = $"api/dependents/{dependentId}";
            await _httpService.DeleteAsync(url);
        }

        public async Task<bool> SubmitDependentsAsync()
        {
            string url = $"api/dependents/submit";
            var success = await _httpService.PostAsync(url, true);
            return success;
        }

        public async Task<List<Dependent>> GetAllDependentsAsync()
        {
            string url = $"api/dependents/all";
            var dependents = await _httpService.GetFromJsonAsync<List<Dependent>>(url);
            return dependents;
        }
    }
}
