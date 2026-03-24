using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Profile;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Profile
{
    public class ProfileService : IProfileService
    {
        private readonly IHttpService _httpService;

        public ProfileService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<bool> IsFirstTime(string employeeId)
        {
            string url = $"api/commonprofile/getprofile/{employeeId}";
            var isFirstTime = await _httpService.GetFromJsonAsync<bool>(url);
            return isFirstTime;
        }

        public async Task<bool> CheckProfileStatus(CommonProfile commonProfile)
        {
            string url = $"api/navigation/checkprofilestatus";
            var isProfileCompleted = await _httpService.PostAsync<CommonProfile,bool>(url, commonProfile);
            return isProfileCompleted;
        }

        public async Task<CommonProfile> GetProfileAsync()
        {
            string url = $"api/commonprofile/getprofile";
            var employeeProfile = await _httpService.GetFromJsonAsync<CommonProfile>(url);
            return employeeProfile;
        }       

        public async Task<byte[]> GetProfileImageAsync(string employeeEmailId)
        {
            string url = $"api/commonprofile/GetProfileImage/{employeeEmailId}";
            return await _httpService.GetFromJsonAsync<byte[]>(url);
        }

        public async Task AddProfileDescriptionAsync(CommonProfile commonProfile)
        {
            string url = $"api/commonprofile/AddProfileDescription";
            await _httpService.PostAsync<CommonProfile,Task>(url, commonProfile);
        }

        public async Task UpdateProfileDescriptionAsync(CommonProfile commonProfile)
        {
            string url = $"api/commonprofile/UpdateProfileDescription";
            await _httpService.PutAsync<CommonProfile>(url, commonProfile);
        }

        public async Task AddEmployeeKeySkillsAsync(string employeeId, List<int> skillIds)
        {
            string url = $"api/commonprofile/AddKeySkills/{employeeId}";
            await _httpService.PostAsync<List<int>,Task>(url, skillIds);
        }

        public async Task DeleteEmployeeKeySkillsAsync(string employeeId, List<int> skillIds)
        {
            string url = $"api/commonprofile/DeleteKeySkills/{employeeId}";
            await _httpService.PostAsync<List<int>, Task>(url, skillIds);
        }

        public async Task AddEmployeeOtherSkillsAsync(string employeeId, List<int> skillIds)
        {
            string url = $"api/commonprofile/AddOtherSkills/{employeeId}";
            await _httpService.PostAsync<List<int>, Task>(url, skillIds);
        }

        public async Task DeleteEmployeeOtherSkillsAsync(string employeeId, List<int> skillIds)
        {
            string url = $"api/commonprofile/DeleteOtherSkills/{employeeId}";
            await _httpService.PostAsync<List<int>, Task>(url, skillIds);
        }

        public async Task<ProfileDescription> GetProfileDescriptionAsync(string employeeId)
        {
            string url = $"api/commonprofile/GetProfileDescription/{employeeId}";
            return await _httpService.GetFromJsonAsync<ProfileDescription>(url);
        }

        public async Task<List<Skill>> GetEmployeeKeySkillsAsync(string employeeId)
        {
            string url = $"api/commonprofile/GetEmployeeKeySkills/{employeeId}";
            return await _httpService.GetFromJsonAsync<List<Skill>>(url);
        }

        public async Task<List<Skill>> GetEmployeeOtherSkillsAsync(string employeeId)
        {
            string url = $"api/commonprofile/GetEmployeeOtherSkills/{employeeId}";
            return await _httpService.GetFromJsonAsync<List<Skill>>(url);
        }
    }
}
