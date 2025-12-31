using ECourt.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Repositories
{
    public interface ISystemPermissionRepository
    {
        Task<SystemPermission?> GetByIdAsync(Guid id);
        Task<SystemPermission?> GetByCodeAsync(string permissionCode);
        Task<IEnumerable<SystemPermission>> GetAllActiveAsync();
        Task AddAsync(SystemPermission permission);
        Task UpdateAsync(SystemPermission permission);
    }
}
