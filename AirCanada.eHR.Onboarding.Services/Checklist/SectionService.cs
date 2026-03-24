using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Checklist
{
    public class SectionService : ISectionService
    {
        private readonly ISectionRepository _repository;

        public SectionService(ISectionRepository repository)
        {
            _repository = repository ?? throw new System.ArgumentNullException(nameof(repository));
        }

        public async Task<IEnumerable<ChecklistSection>> GetAllSectionsAsync(EmployeeProfile employeeProfile)
        {
            var sections = await _repository.GetAllSectionsAsync(employeeProfile);
            return sections;
        }
    }
}
