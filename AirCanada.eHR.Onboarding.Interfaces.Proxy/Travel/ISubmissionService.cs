using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel
{
    public interface ISubmissionService
    {
        Task<IEnumerable<SubmissionSummary>> SearchAsync(string employeeId);

        Task<SubmissionDetails> GetSubmissionAsync(Guid id);

        Task<bool> ApproveSubmissionAsync(Guid id);
    }
}
