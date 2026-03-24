using AirCanada.eHR.Platform.Security.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data
{
    public static class QueryableExtensions
    {
        public static async Task<IEnumerable<TDest>> ProjectToAsync<TSource, TDest>(this IQueryable<TSource> source, IMapper mapper)
        {
            return await mapper.ProjectTo<TDest>(source).ToListAsync();
        }

        public static async Task<IEnumerable<TDest>> ProjectToAsync<TSource, TDest>(this IQueryable<TSource> source, IMapper mapper, EmployeeProfile employeeProfile)
        {
            var parameters = new
            {
                employeeId = employeeProfile.EmployeeId,
                country = employeeProfile.Country,
                provinceState = employeeProfile.ProvinceState,
                union = employeeProfile.Union,
                branch = employeeProfile.Branch,
                salaryBand = employeeProfile.SalaryBand,
                companyCode = employeeProfile.CompanyCode,
                pensionPlan = (string?)null,
                employmentStatus = employeeProfile.EmploymentStatus,
                status = employeeProfile.Status,
                benefitStatus = employeeProfile.BenefitStatus
            };
            return await mapper.ProjectTo<TDest>(source, parameters).ToListAsync();
        }
    }
}
