using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel
{
    public interface IDependentService
    {
        Task<List<Dependent>> AddDependentAsync(Dependent dependent);

        Task<List<Dependent>> UpdateDependentAsync(Dependent dependent);

        Task DeleteDependentAsync(Guid dependentId);

        Task<bool> SubmitDependentsAsync();

        Task<List<Dependent>> GetAllDependentsAsync();
    }
}
