using ECourt.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Repositories
{
    public interface IMasterAttributeDefinitionRepository
    {
        Task<MasterAttributeDefinition> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<MasterAttributeDefinition>> GetByMasterTypeIdAsync(Guid masterTypeId, CancellationToken cancellationToken = default);
        Task AddAsync(MasterAttributeDefinition definition, CancellationToken cancellationToken = default);
        Task UpdateAsync(MasterAttributeDefinition definition, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
