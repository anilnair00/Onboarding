using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist
{
    public interface ITaskProgressService
    {
        Task<List<ChecklistTask>> StartOnboardingAsync();

        Task<List<ChecklistTask>> MarkTaskCompletedAsync(int taskId);

        Task<List<ChecklistTask>> MarkTaskIncompleteAsync(int taskId);
    }
}
