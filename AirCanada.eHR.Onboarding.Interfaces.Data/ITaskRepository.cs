using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface ITaskRepository
    {
        Task<List<ChecklistTask>> GetAllTasksAsync(EmployeeProfile employeeProfile);
    }
}
