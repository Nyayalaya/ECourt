using ECourt.Domain.Entities;

namespace ECourt.Domain.Repositories
{
    public interface IUserPermissionRepository
    {
        Task<IEnumerable<UserPermission>> GetByUserIdAsync(Guid userId);
        Task<IEnumerable<SystemPermission>> GetEffectivePermissionsAsync(Guid userId);
        Task AddAsync(UserPermission userPermission);
        Task RemoveAsync(Guid id);
        Task<bool> HasPermissionAsync(Guid userId, string permissionCode);
    }
}
