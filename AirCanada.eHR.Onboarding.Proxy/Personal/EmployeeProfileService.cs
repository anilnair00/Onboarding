using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using System;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Personal
{
    public class EmployeeProfileService: IEmployeeProfileService
    {
        private readonly IHttpService _httpService;

        public EmployeeProfileService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<OnboardingProfile> GetEmployeeProfileAsync()
        {
            string url = $"api/employeeprofile";
            var profile = await _httpService.GetFromJsonAsync<OnboardingProfile>(url);
            return profile;
        }

        public async Task<CommonProfile> GetCommonEmployeeProfileAsync()
        {
            string url = $"api/employeeprofile/Common";
            var profile = await _httpService.GetFromJsonAsync<CommonProfile>(url);

            return profile;
        }

        public Task UpdateMaritalStatusAsync(string maritalStatus)
        {
            string url = $"api/employeeprofile/marital-status";
            return _httpService.PostAsync(url, maritalStatus);
        }

        public Task UpdateMaritalStatusEffectiveDateAsync(DateTime? date)
        {
            string url = $"api/employeeprofile/marital-status-effective-date";
            return _httpService.PostAsync(url, date);
        }

        public Task<Attachment> SaveMaritalStatusDocumentAsync(Attachment attachment)
        {
            string url = $"api/employeeprofile/marital-status-document";
            return _httpService.PostAsync<Attachment, Attachment>(url, attachment);
        }

        public Task UpdateUniformRequiredAsync(bool isUniformRequired)
        {
            string url = $"api/employeeprofile/uniform-required";
            return _httpService.PostNoReturnAsync(url, isUniformRequired);
        }
        public Task UpdateNewHireAsync(bool isNewHire)
        {
            string url = $"api/employeeprofile/new-hire";
            return _httpService.PostNoReturnAsync(url, isNewHire);
        }
    }
}
