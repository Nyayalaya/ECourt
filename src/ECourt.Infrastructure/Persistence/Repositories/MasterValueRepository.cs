using ECourt.Domain.Entities;
using ECourt.Domain.Repositories;
using ECourt.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace ECourt.Infrastructure.Persistence.Repositories
{
    public class MasterValueRepository : IMasterValueRepository
    {
        private readonly ApplicationDbContext _context;

        public MasterValueRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MasterValue> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.MasterValues
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<MasterValue>> GetByAttributeDefinitionIdAsync(
            Guid attributeDefinitionId,
            CancellationToken cancellationToken = default)
        {
            return await _context.MasterValues
                .Where(m => m.AttributeDefinitionId == attributeDefinitionId)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(MasterValue value, CancellationToken cancellationToken = default)
        {
            await _context.MasterValues.AddAsync(value, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(MasterValue value, CancellationToken cancellationToken = default)
        {
            _context.MasterValues.Update(value);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var value = await GetByIdAsync(id, cancellationToken);
            if (value != null)
            {
                value.MarkAsDeleted();
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
