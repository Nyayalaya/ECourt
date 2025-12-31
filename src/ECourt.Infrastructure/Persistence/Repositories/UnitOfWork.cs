using ECourt.Application.Common;
using ECourt.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace ECourt.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task<Guid> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (!_dbContext.ChangeTracker.HasChanges())
                return Guid.Empty; // Nothing to save

            await _dbContext.SaveChangesAsync(cancellationToken);

            // Return a unique identifier for the transaction
            return Guid.NewGuid();
        }
    }
}
