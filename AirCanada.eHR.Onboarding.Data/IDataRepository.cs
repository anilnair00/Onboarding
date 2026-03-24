using AirCanada.eHR.Onboarding.Interfaces.Data;
using Microsoft.EntityFrameworkCore;

namespace AirCanada.eHR.Onboarding.Data
{
    public interface IDataRepository<T> : IUnitOfWork where T : class
    {
        DbSet<T> Entities { get; }

        void Add(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}
