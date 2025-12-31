using ECourt.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Repositories
{
    public interface IMasterTypeRepository
    {
        Task<MasterType> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<MasterType> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<IEnumerable<MasterType>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task AddAsync(MasterType masterType, CancellationToken cancellationToken = default);
        Task UpdateAsync(MasterType masterType, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
