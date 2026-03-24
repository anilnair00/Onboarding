using AirCanada.eHR.Onboarding.Entities.Checklist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist
{
    public interface ITaskService
    {
        Task<List<ChecklistTask>> GetAllTasksAsync();
    }
}
