using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface IUnitOfWork
    {
        Task<bool> SaveChangesAsync();
    }
}
