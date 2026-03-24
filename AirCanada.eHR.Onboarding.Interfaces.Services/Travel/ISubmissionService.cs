using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Services.Travel
{
    public interface ISubmissionService
    {
        Task<IEnumerable<SubmissionSummary>> SearchAsync(string employeeId);

        Task<SubmissionDetails> GetSubmissionAsync(Guid id);

        Task<bool> CreateSubmissionAsync(string employeeId, ICollection<Guid> dependents, bool sendNotification);

        Task<bool> ApproveSubmissionAsync(Guid id, string approverEmployeeId);
    }
}
