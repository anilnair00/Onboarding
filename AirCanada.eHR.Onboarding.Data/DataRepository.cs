using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data
{
    public class DataRepository<T> : IDataRepository<T> where T : class
    {
        private readonly OnboardingContext _context;

        public DbSet<T> Entities => _context.Set<T>();

        public IDbContextTransaction? _transaction;

        public DataRepository(OnboardingContext context)
        {
            _context = context ?? throw new System.ArgumentNullException(nameof(context));
            _transaction = null;
        }

        public void Add(T entity)
        {
            Entities.Add(entity);
        }

        public void Delete(T entity)
        {
            Entities.Remove(entity);
        }

        public void Update(T entity)
        {
            Entities.Update(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
