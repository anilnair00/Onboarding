using AirCanada.eHR.Onboarding.Interfaces.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data.Checklist.TaskProgress
{
    public class TaskProgressRepository : ITaskProgressRepository
    {
        private readonly IDataRepository<TaskProgressDbEntity> _genericRepository;

        public TaskProgressRepository(OnboardingContext context, IDataRepository<TaskProgressDbEntity> genericRepository)
        {
            _genericRepository = genericRepository ?? throw new System.ArgumentNullException(nameof(genericRepository));
        }

        public IUnitOfWork UnitOfWork => _genericRepository;

        public async Task MarkTaskStartedAsync(string employeeId, int taskId)
        {
            var progress = await _genericRepository.Entities.Where(t => t.EmployeeId == employeeId && t.TaskId == taskId).FirstOrDefaultAsync();

            if (progress == null)
            {
                progress = new TaskProgressDbEntity
                {
                    EmployeeId = employeeId,
                    TaskId = taskId,
                    StartedOn = System.DateTime.UtcNow,
                };

                _genericRepository.Add(progress);
            }
        }

        public async Task MarkTaskCompletedAsync(string employeeId, int taskId)
        {
            var progress = await _genericRepository.Entities.Where(t => t.EmployeeId == employeeId && t.TaskId == taskId).FirstOrDefaultAsync();

            if (progress == null)
            {
                progress = new TaskProgressDbEntity
                {
                    EmployeeId = employeeId,
                    TaskId = taskId,
                    StartedOn = System.DateTime.UtcNow,
                    CompletedOn = System.DateTime.UtcNow,
                };

                _genericRepository.Add(progress);
            }
            else
            {
                progress.CompletedOn = System.DateTime.UtcNow;

                _genericRepository.Update(progress);
            }
        }

        public async Task MarkTaskIncompleteAsync(string employeeId, int taskId)
        {
            var progress = await _genericRepository.Entities.Where(t => t.EmployeeId == employeeId && t.TaskId == taskId).FirstOrDefaultAsync();

            if (progress != null && progress.CompletedOn != null)
            {
                progress.CompletedOn = null;
                _genericRepository.Update(progress);
            }
        }
    }
}
