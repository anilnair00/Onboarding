using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface IDependentRepository
    {
        IUnitOfWork UnitOfWork { get; }

        Task<IEnumerable<Dependent>> GetAllDependentsAsync(string employeeId);

        Task<bool> SaveDependentAsync(string employeeId, Dependent dependent);

        Task<bool> DeleteDependentAsync(string employeeId, Guid dependentId);
    }
}
