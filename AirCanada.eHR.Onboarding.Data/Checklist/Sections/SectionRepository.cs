using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using AutoMapper;
using System;
using AirCanada.eHR.Platform.Security.Entities;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Sections
{
    public class SectionRepository : ISectionRepository
    {
        private readonly IDataRepository<SectionDbEntity> _genericRepository;
        private readonly IMapper _mapper;

        public SectionRepository(IDataRepository<SectionDbEntity> genericRepository, IMapper mapper)
        {
            _genericRepository = genericRepository ?? throw new ArgumentNullException(nameof(genericRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<ChecklistSection>> GetAllSectionsAsync(EmployeeProfile employeeProfile)
        {
            var sections = await _genericRepository.Entities.Where(s => s.Tasks.Any(t => t.IsActive))
                .ProjectToAsync<SectionDbEntity, ChecklistSection>(_mapper, employeeProfile);

            return sections.Where(s => s.Tasks.Any());
        }
    }
}
