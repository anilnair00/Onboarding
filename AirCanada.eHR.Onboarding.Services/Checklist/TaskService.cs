using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Checklist
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository ?? throw new System.ArgumentNullException(nameof(repository));
        }

        public Task<List<ChecklistTask>> GetAllTasks(EmployeeProfile employeeProfile)
        {
            return _repository.GetAllTasksAsync(employeeProfile);
        }
    }
}
