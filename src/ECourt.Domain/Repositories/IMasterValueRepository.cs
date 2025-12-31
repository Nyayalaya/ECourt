using ECourt.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Repositories
{
    public interface IMasterValueRepository
    {
        Task<MasterValue> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<MasterValue>> GetByAttributeDefinitionIdAsync(Guid attributeDefinitionId, CancellationToken cancellationToken = default);
        Task AddAsync(MasterValue value, CancellationToken cancellationToken = default);
        Task UpdateAsync(MasterValue value, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
