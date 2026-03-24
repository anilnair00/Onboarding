using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Services.Checklist
{
    public interface ISectionService
    {
        Task<IEnumerable<ChecklistSection>> GetAllSectionsAsync(EmployeeProfile employeeProfile);
    }
}
