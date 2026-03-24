using AirCanada.eHR.Onboarding.Data.Checklist.Attachments;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile
{
    public class EmployeeProfileRepository : IEmployeeProfileRepository
    {
        private readonly IDataRepository<EmployeeProfileDbEntity> _genericRepository;
        private readonly IMapper _mapper;

        public EmployeeProfileRepository(IDataRepository<EmployeeProfileDbEntity> genericRepository, IMapper mapper)
        {
            _genericRepository = genericRepository ?? throw new System.ArgumentNullException(nameof(genericRepository));
            _mapper = mapper ?? throw new System.ArgumentNullException(nameof(mapper));
        }

        public IUnitOfWork UnitOfWork => _genericRepository;

        public async Task<OnboardingProfile> GetProfileAsync(string employeeId)
        {
            var profile = (await _genericRepository.Entities
                .Where(ep => ep.EmployeeId == employeeId)
                .ProjectToAsync<EmployeeProfileDbEntity, OnboardingProfile>(_mapper))
                .FirstOrDefault();

            return profile;
        }

        public Task<bool> AddProfileAsync(OnboardingProfile profile)
        {
            var dbEntity = new EmployeeProfileDbEntity
            {
                EmployeeId = profile.EmployeeId,
                MaritalStatus = profile.MaritalStatus,
                IsCardRequested = profile.IsCardRequested,
                IsUniformRequired = profile.IsUniformRequired,
                IsNewHire = profile.IsNewHire,
            };

            _genericRepository.Add(dbEntity);

            return Task.FromResult(true);
        }

        public async Task<bool> UpdateProfileAsync(OnboardingProfile profile)
        {
            var dbEntity = await _genericRepository.Entities
                .Where(ep => ep.EmployeeId == profile.EmployeeId)
                .FirstOrDefaultAsync();

            if (dbEntity == null) return false;

            dbEntity.MaritalStatus = profile.MaritalStatus;
            dbEntity.MaritalStatusEffectiveDate = profile.MaritalStatusEffectiveDate;
            dbEntity.IsCardRequested = profile.IsCardRequested;
            dbEntity.IsUniformRequired = profile.IsUniformRequired;
            dbEntity.MaritalStatusDocumentId = profile.MaritalStatusDocument?.Id;
            dbEntity.IsNewHire = profile.IsNewHire;

            _genericRepository.Update(dbEntity);
            return true;
        }
    }
}
