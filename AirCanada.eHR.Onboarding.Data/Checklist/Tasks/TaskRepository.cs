using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Platform.Security.Entities;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Tasks
{
    public class TaskRepository : ITaskRepository
    {
        private readonly IDataRepository<TaskDbEntity> _genericRepository;
        private readonly IMapper _mapper;

        public TaskRepository(IDataRepository<TaskDbEntity> genericRepository, IMapper mapper)
        {
            _genericRepository = genericRepository ?? throw new System.ArgumentNullException(nameof(genericRepository));
            _mapper = mapper ?? throw new System.ArgumentNullException(nameof(mapper));
        }

        public async Task<List<ChecklistTask>> GetAllTasksAsync(EmployeeProfile employeeProfile)
        {
            var tasks = (await _genericRepository.Entities.Where(t => t.IsActive)
                .Where(t => t.Whitelist.Any(wl =>
                    (wl.Country == null || wl.Country == employeeProfile.Country)
                    && (wl.StateProvince == null || wl.StateProvince == employeeProfile.ProvinceState)
                    && (wl.Union == null || wl.Union == employeeProfile.Union)
                    && (wl.Branch == null || wl.Branch == employeeProfile.Branch)
                    && (wl.Band == null || wl.Band == employeeProfile.SalaryBand)
                    && (wl.Company == null || wl.Company == employeeProfile.CompanyCode)
                    && (wl.EmploymentStatus == null || wl.EmploymentStatus == employeeProfile.EmploymentStatus)
                    && (wl.Status == null || wl.Status == employeeProfile.Status)
                    && (wl.BenefitStatus == null || wl.BenefitStatus == employeeProfile.BenefitStatus)
                ))
                .Where(t => t.Blacklist.All(bl =>
                    (bl.Country == null || bl.Country != employeeProfile.Country)
                    && (bl.StateProvince == null || bl.StateProvince != employeeProfile.ProvinceState)
                    && (bl.Union == null || bl.Union != employeeProfile.Union)
                    && (bl.Branch == null || bl.Branch != employeeProfile.Branch)
                    && (bl.Band == null || bl.Band != employeeProfile.SalaryBand)
                    && (bl.Company == null || bl.Company != employeeProfile.CompanyCode)
                    && (bl.EmploymentStatus == null || bl.EmploymentStatus != employeeProfile.EmploymentStatus)
                    && (bl.Status == null || bl.Status != employeeProfile.Status)
                    && (bl.BenefitStatus == null || bl.BenefitStatus != employeeProfile.BenefitStatus)
                ))
                .ProjectToAsync<TaskDbEntity, ChecklistTask>(_mapper, employeeProfile))
                .OrderBy(t => t.SectionOrder).ThenBy(t => t.SortOrder)
                .ToList();

            return tasks;
        }
    }
}
