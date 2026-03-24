using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Services.Travel
{
    public interface IDependentService
    {
        Task<bool> AddDependentAsync(string employeeId, Dependent dependent);

        Task<bool> UpdateDependentAsync(string employeeId, Dependent dependent);

        Task<bool> DeleteDependentAsync(string employeeId, Guid dependentId);

        Task<IEnumerable<Dependent>> GetAllDependentsAsync(string employeeId);
    }
}
