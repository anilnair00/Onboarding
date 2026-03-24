using System.Collections.Generic;
using System.Threading.Tasks;
using AirCanada.eHR.Onboarding.Entities.Personal;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Profile
{
    public interface IProfileService
    {
        Task<CommonProfile> GetProfileAsync();
        Task<bool> CheckProfileStatus(CommonProfile commonProfile);
        Task<byte[]> GetProfileImageAsync(string employeeId);
        Task<ProfileDescription> GetProfileDescriptionAsync(string employeeId);
        Task<List<Skill>> GetEmployeeKeySkillsAsync(string employeeId);
        Task<List<Skill>> GetEmployeeOtherSkillsAsync(string employeeId);
        Task AddProfileDescriptionAsync(CommonProfile commonProfile);
        Task UpdateProfileDescriptionAsync(CommonProfile commonProfile);
        Task AddEmployeeKeySkillsAsync(string employeeId, List<int> skillIds);
        Task DeleteEmployeeKeySkillsAsync(string employeeId, List<int> skillIds);
        Task AddEmployeeOtherSkillsAsync(string employeeId, List<int> skillIds);
        Task DeleteEmployeeOtherSkillsAsync(string employeeId, List<int> skillIds);
    }
}
