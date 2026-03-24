using AirCanada.eHR.Onboarding.Entities.Personal;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface IEmployeeProfileRepository
    {
        IUnitOfWork UnitOfWork { get; }

        Task<OnboardingProfile> GetProfileAsync(string employeeId);

        Task<bool> AddProfileAsync(OnboardingProfile profile);

        Task<bool> UpdateProfileAsync(OnboardingProfile profile);
    }
}
