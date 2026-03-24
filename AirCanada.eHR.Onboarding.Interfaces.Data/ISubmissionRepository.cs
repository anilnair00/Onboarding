using AirCanada.eHR.Onboarding.Entities.Travel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface ISubmissionRepository
    {
        public IUnitOfWork UnitOfWork { get; }

        Task<IEnumerable<SubmissionSummary>> SearchAsync(string employeeId);

        Task<SubmissionDetails> GetSubmissionAsync(Guid id);

        Task<Guid> CreateSubmissionAsync(string employeeId, ICollection<Guid> dependents);

        Task<bool> ApproveSubmissionAsync(Guid id, string approverEmployeeId);
    }
}
