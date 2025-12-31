using ECourt.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Repositories
{
    public interface IUserProfileRepository
    {
        Task<UserProfile?> GetByIdAsync(Guid id);
        Task<UserProfile?> GetByUserIdAsync(Guid userId);
        Task<UserProfile?> GetByEmailAsync(string email);
        Task<IEnumerable<UserProfile>> GetPendingApprovalAsync();
        Task AddAsync(UserProfile userProfile);
        Task UpdateAsync(UserProfile userProfile);
        Task<bool> ExistsByUserIdAsync(Guid userId);
    }
}
