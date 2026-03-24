using AirCanada.eHR.Platform.Security.Entities;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Services.Checklist
{
    public interface ITaskProgressService
    {
        Task<bool> StartOnboardingAsync(EmployeeProfile employeeProfile);

        Task<bool> MarkTaskCompletedAsync(EmployeeProfile employeeProfile, int taskId);

        Task<bool> MarkTaskIncompleteAsync(EmployeeProfile employeeProfile, int taskId);
    }
}
