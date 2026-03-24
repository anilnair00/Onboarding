using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Checklist
{
    public class TaskProgressService : ITaskProgressService
    {
        private readonly ITaskProgressRepository _repository;
        private readonly ITaskRepository _taskRepository;
        private readonly IEmployeeProfileRepository _employeeProfileRepository;


        public TaskProgressService(ITaskProgressRepository repository, ITaskRepository taskRepository, IEmployeeProfileRepository employeeProfileRepository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
            _employeeProfileRepository = employeeProfileRepository ?? throw new ArgumentNullException(nameof(employeeProfileRepository));
        }

        public async Task<bool> MarkTaskCompletedAsync(EmployeeProfile employeeProfile, int taskId)
        {
            var allTasks = await _taskRepository.GetAllTasksAsync(employeeProfile);
            allTasks = allTasks.OrderBy(t => t.SectionOrder).ThenBy(t => t.SortOrder).ToList();

            var sortOrder = 0;
            allTasks.ForEach(t => t.SortOrder = sortOrder++);

            var currentTask = allTasks.FirstOrDefault(t => t.Id == taskId);
            var previousTasks = allTasks.Where(t => t.SectionOrder < currentTask.SectionOrder);

            var nextTask = allTasks.FirstOrDefault(t => t.SortOrder > currentTask.SortOrder && t.IsToComplete);

            if (previousTasks.All(t => !t.IsRequired || t.IsCompleted))
            {
                await _repository.MarkTaskCompletedAsync(employeeProfile.EmployeeId, taskId);

                if (nextTask != null)
                {
                    await _repository.MarkTaskStartedAsync(employeeProfile.EmployeeId, nextTask.Id);
                }

                return await _repository.UnitOfWork.SaveChangesAsync();
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> MarkTaskIncompleteAsync(EmployeeProfile employeeProfile, int taskId)
        {
            await _repository.MarkTaskIncompleteAsync(employeeProfile.EmployeeId, taskId);
            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> StartOnboardingAsync(EmployeeProfile employeeProfile)
        {
            var employeeId = employeeProfile.EmployeeId;

            var profile = await _employeeProfileRepository.GetProfileAsync(employeeId);

            if (profile == null)
            {
                await _employeeProfileRepository.AddProfileAsync(new OnboardingProfile
                {
                    EmployeeId = employeeId,
                });

                await _employeeProfileRepository.UnitOfWork.SaveChangesAsync();
            }

            var allTasks = await _taskRepository.GetAllTasksAsync(employeeProfile);

            if (!allTasks.Any())
            {
                return false;
            }

            var firstTask = allTasks.OrderBy(t => t.SectionOrder).ThenBy(t => t.SortOrder).First();
            
            if (firstTask.IsStarted) return true;

            await _repository.MarkTaskStartedAsync(employeeId, firstTask.Id);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }
    }
}
