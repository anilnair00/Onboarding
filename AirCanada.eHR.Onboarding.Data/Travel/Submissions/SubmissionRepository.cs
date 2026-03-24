using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data.Travel.Submissions
{
    public class SubmissionRepository : ISubmissionRepository
    {
        private readonly IDataRepository<SubmissionDbEntity> _genericRepository;

        private readonly IMapper _mapper;

        public SubmissionRepository(IDataRepository<SubmissionDbEntity> genericRepository, IMapper mapper)
        {
            _genericRepository = genericRepository ?? throw new ArgumentNullException(nameof(genericRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public IUnitOfWork UnitOfWork => _genericRepository;

        public async Task<IEnumerable<SubmissionSummary>> SearchAsync(string employeeId)
        {
            var requests = await _genericRepository.Entities.Where(ep => string.IsNullOrEmpty(employeeId) || ep.EmployeeId.Contains(employeeId))
                .ProjectToAsync<SubmissionDbEntity, SubmissionSummary>(_mapper);

            return requests;
        }

        public async Task<SubmissionDetails> GetSubmissionAsync(Guid id)
        {
            var requests = await _genericRepository.Entities.Where(ep => ep.Id == id)
                .ProjectToAsync<SubmissionDbEntity, SubmissionDetails>(_mapper);

            return requests.SingleOrDefault();
        }

        public Task<Guid> CreateSubmissionAsync(string employeeId, ICollection<Guid> dependents)
        {
            var request = new SubmissionDbEntity
            {
                EmployeeId = employeeId,
                SubmittedOn = DateTime.UtcNow,
                Status = SubmissionStatuses.Pending.Code,
                Dependents = dependents.Select(d => new SubmissionDependentDbEntity { DependentId = d }).ToList(),
            };

            _genericRepository.Add(request);

            _genericRepository.SaveChangesAsync();
            
            return Task.FromResult(request.Id);
        }

        public async Task<bool> ApproveSubmissionAsync(Guid id, string approverEmployeeId)
        {
            var request = await _genericRepository.Entities.FirstOrDefaultAsync(s => s.Id == id);

            request.Status = SubmissionStatuses.Completed.Code;
            request.ApprovedOn = DateTime.UtcNow;
            request.ApprovedBy = approverEmployeeId;

            _genericRepository.Update(request);

            return await _genericRepository.SaveChangesAsync();
        }
    }
}
