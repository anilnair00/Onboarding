using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.Services.Personal;
using System;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Personal
{
    public class EmployeeProfileService : IEmployeeProfileService
    {
        private readonly IEmployeeProfileRepository _repository;

        public EmployeeProfileService(IEmployeeProfileRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public Task<OnboardingProfile> GetEmployeeProfileAsync(string employeeId)
        {
            return _repository.GetProfileAsync(employeeId);
        }

        public async Task<bool> UpdateMaritalStatusAsync(string employeeId, string maritalStatus)
        {
            if (!MaritalStatuses.IsValidCode(maritalStatus)) return false;

            var profile = await _repository.GetProfileAsync(employeeId);
            profile.MaritalStatus = maritalStatus;

            await _repository.UpdateProfileAsync(profile);
            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateMaritalStatusEffectiveDateAsync(string employeeId, DateTime? date)
        {
            var profile = await _repository.GetProfileAsync(employeeId);
            profile.MaritalStatusEffectiveDate = date;

            await _repository.UpdateProfileAsync(profile);
            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> SaveMaritalStatusDocumentAsync(string employeeId, Attachment attachment)
        {
            var profile = await _repository.GetProfileAsync(employeeId);
            profile.MaritalStatusDocument = attachment;

            await _repository.UpdateProfileAsync(profile);
            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateCardRequestedAsync(string employeeId, bool isCardRequested)
        {
            var profile = await _repository.GetProfileAsync(employeeId);
            profile.IsCardRequested = isCardRequested;
            await _repository.UpdateProfileAsync(profile);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateUniformRequiredAsync(string employeeId, bool isUniformRequired)
        {
            var profile = await _repository.GetProfileAsync(employeeId);
            profile.IsUniformRequired = isUniformRequired;
            await _repository.UpdateProfileAsync(profile);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }
        public async Task<bool> UpdateNewHireAsync(string employeeId, bool isNewhire)
        {
            var profile = await _repository.GetProfileAsync(employeeId);
            profile.IsNewHire = isNewhire;
            await _repository.UpdateProfileAsync(profile);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }
    }
}
