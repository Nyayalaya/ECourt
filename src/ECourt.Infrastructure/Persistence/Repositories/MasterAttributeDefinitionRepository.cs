using ECourt.Domain.Entities;
using ECourt.Domain.Repositories;
using ECourt.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Persistence.Repositories
{
    public class MasterAttributeDefinitionRepository : IMasterAttributeDefinitionRepository
    {
        private readonly ApplicationDbContext _context;

        public MasterAttributeDefinitionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MasterAttributeDefinition> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.MasterAttributeDefinitions
                .Include(a => a.MasterValues)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<MasterAttributeDefinition>> GetByMasterTypeIdAsync(
            Guid masterTypeId,
            CancellationToken cancellationToken = default)
        {
            return await _context.MasterAttributeDefinitions
                .Include(a => a.MasterValues)
                .Where(a => a.MasterTypeId == masterTypeId)
                .OrderBy(a => a.DisplayOrder)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(MasterAttributeDefinition definition, CancellationToken cancellationToken = default)
        {
            await _context.MasterAttributeDefinitions.AddAsync(definition, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(MasterAttributeDefinition definition, CancellationToken cancellationToken = default)
        {
            _context.MasterAttributeDefinitions.Update(definition);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var definition = await GetByIdAsync(id, cancellationToken);
            if (definition != null)
            {
                definition.MarkAsDeleted();
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
