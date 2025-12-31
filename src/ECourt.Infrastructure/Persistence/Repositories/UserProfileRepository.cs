using ECourt.Domain.Entities;
using ECourt.Domain.Enums;
using ECourt.Domain.Repositories;
using ECourt.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace ECourt.Infrastructure.Persistence.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public UserProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserProfile?> GetByIdAsync(Guid id)
        {
            return await _context.UserProfiles
                .Include(p => p.ContactInfo)
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<UserProfile?> GetByUserIdAsync(Guid userId)
        {
            return await _context.UserProfiles
                .Include(p => p.ContactInfo)
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<UserProfile?> GetByEmailAsync(string email)
        {
            var contact = await _context.ContactInfos
                .FirstOrDefaultAsync(c => c.Type == ContactType.Email && c.Value == email);

            if (contact == null) return null;

            var userProfileId = _context.Entry(contact).Property<Guid>("UserProfileId").CurrentValue;

            return await GetByIdAsync(userProfileId);
        }

        public async Task AddAsync(UserProfile userProfile)
        {
            await _context.UserProfiles.AddAsync(userProfile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserProfile userProfile)
        {
            _context.UserProfiles.Update(userProfile);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByUserIdAsync(Guid userId)
        {
            return await _context.UserProfiles.AnyAsync(p => p.UserId == userId);
        }

        public Task<IEnumerable<UserProfile>> GetPendingApprovalAsync()
        {
            throw new NotImplementedException();
        }
    }
}
