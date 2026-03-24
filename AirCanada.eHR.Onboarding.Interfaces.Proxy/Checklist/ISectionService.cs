using AirCanada.eHR.Onboarding.Entities.Checklist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist
{
    public interface ISectionService
    {
        Task<List<ChecklistSection>> GetAllSectionsAsync();
    }
}
