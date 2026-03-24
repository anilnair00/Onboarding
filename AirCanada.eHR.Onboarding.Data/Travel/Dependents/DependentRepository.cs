using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data.Travel.Dependents
{
    public class DependentRepository : IDependentRepository
    {
        private readonly IDataRepository<DependentDbEntity> _genericRepository;
        private readonly IMapper _mapper;

        public IUnitOfWork UnitOfWork => _genericRepository;

        public DependentRepository(IDataRepository<DependentDbEntity> genericRepository,  IMapper mapper)
        {
            _genericRepository = genericRepository ?? throw new ArgumentNullException(nameof(genericRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<Dependent>> GetAllDependentsAsync(string employeeId)
        {
            var dependents = await _genericRepository.Entities.Where(d => d.EmployeeId == employeeId)
                .ProjectToAsync<DependentDbEntity, Dependent>(_mapper);

            return dependents;
        }

        public async Task<bool> SaveDependentAsync(string employeeId, Dependent dependent)
        {
            var existing = dependent.Id != Guid.Empty ? await _genericRepository.Entities.Where(d => d.EmployeeId == employeeId && d.Id == dependent.Id).FirstOrDefaultAsync() : new DependentDbEntity();
            if (existing == null) return false;

            existing.EmployeeId = employeeId;
            existing.FirstName = dependent.FirstName;
            existing.MiddleName = dependent.MiddleName;
            existing.LastName = dependent.LastName;
            existing.DateOfBirth = dependent.DateOfBirth;
            existing.Relation = dependent.Relation;
            existing.Gender = dependent.Gender;
            existing.AttachmentId = dependent.Attachment?.Id;

            if (dependent.Id == Guid.Empty)
            {
                _genericRepository.Add(existing);
            }
            else
            {
                _genericRepository.Update(existing);
            }

            return true;
        }

        public async Task<bool> DeleteDependentAsync(string employeeId, Guid dependentId)
        {
            var existing = await _genericRepository.Entities.Where(d => d.EmployeeId == employeeId && d.Id == dependentId).FirstOrDefaultAsync();
            if (existing == null) return false;

            if (existing != null)
            {
                _genericRepository.Delete(existing);
            }

            return true;
        }
    }
}
