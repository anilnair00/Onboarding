using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using System;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal
{
    public interface IEmployeeProfileService
    {
        Task<OnboardingProfile> GetEmployeeProfileAsync();
        Task<CommonProfile> GetCommonEmployeeProfileAsync();

        Task UpdateMaritalStatusAsync(string maritalStatus);

        Task UpdateMaritalStatusEffectiveDateAsync(DateTime? date);

        Task<Attachment> SaveMaritalStatusDocumentAsync(Attachment attachment);

        Task UpdateUniformRequiredAsync(bool isUniformRequired);
        Task UpdateNewHireAsync(bool isNewHire);
    }
}
