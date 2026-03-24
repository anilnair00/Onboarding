using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using System;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Services.Personal
{
    public interface IEmployeeProfileService
    {
        Task<OnboardingProfile> GetEmployeeProfileAsync(string employeeId);

        Task<bool> UpdateMaritalStatusAsync(string employeeId, string maritalStatus);

        Task<bool> UpdateMaritalStatusEffectiveDateAsync(string employeeId, DateTime? date);

        Task<bool> SaveMaritalStatusDocumentAsync(string employeeId, Attachment attachment);

        Task<bool> UpdateCardRequestedAsync(string employeeId, bool isCardRequested);

        Task<bool> UpdateUniformRequiredAsync(string employeeId, bool isUniformRequired);
        Task<bool> UpdateNewHireAsync(string employeeId, bool isNewhire);
    }
}
