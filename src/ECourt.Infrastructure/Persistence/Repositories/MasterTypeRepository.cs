using ECourt.Domain.Entities;
using ECourt.Domain.Repositories;
using ECourt.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;
namespace ECourt.Infrastructure.Persistence.Repositories
{
    public class MasterTypeRepository : IMasterTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public MasterTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MasterType> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.MasterTypes
                .Include(m => m.AttributeDefinitions)
                    .ThenInclude(a => a.MasterValues)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        public async Task<MasterType> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _context.MasterTypes
                .Include(m => m.AttributeDefinitions)
                    .ThenInclude(a => a.MasterValues)
                .FirstOrDefaultAsync(m => m.Code.Value == code.ToUpperInvariant(), cancellationToken);
        }

        public async Task<IEnumerable<MasterType>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.MasterTypes
                .OrderBy(m => m.DisplayOrder)
                .ThenBy(m => m.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _context.MasterTypes
                .AnyAsync(m => m.Code.Value == code.ToUpperInvariant(), cancellationToken);
        }

        public async Task AddAsync(MasterType masterType, CancellationToken cancellationToken = default)
        {
            await _context.MasterTypes.AddAsync(masterType, cancellationToken);
            //await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(MasterType masterType, CancellationToken cancellationToken = default)
        {
            _context.MasterTypes.Update(masterType);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var masterType = await GetByIdAsync(id, cancellationToken);
            if (masterType != null)
            {
                masterType.MarkAsDeleted();
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
