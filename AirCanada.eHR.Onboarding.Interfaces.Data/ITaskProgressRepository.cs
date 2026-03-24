using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface ITaskProgressRepository
    {
        Task MarkTaskStartedAsync(string employeeId, int taskId);

        Task MarkTaskCompletedAsync(string employeeId, int taskId);

        Task MarkTaskIncompleteAsync(string employeeId, int taskId);

        IUnitOfWork UnitOfWork { get;  }
    }
}
