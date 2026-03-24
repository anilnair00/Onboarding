using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Admin
{
    public interface IAdminService
    {
        Task<List<Dependent>> GetDependentsAsync(string employeeId);

        Task<bool> ApproveDependentsAsync(IEnumerable<Dependent> dependents);

        Task<Attachment> GetAttachmentAsync(Guid id);
    }
}
