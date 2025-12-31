using ECourt.Application.Common;
using ECourt.Domain.Entities;
using ECourt.Domain.ValueObjects;
using ECourt.Infrastructure.Identity;
using ECourt.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ECourt.Infrastructure.DependencyInjection
{
    /// <summary>
    /// Application DbContext for Identity + Domain entities
    /// Lives in Infrastructure layer
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTime _dateTime;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUserService currentUserService,
            IDateTime dateTime)
            : base(options)
        {
            _currentUserService = currentUserService;
            _dateTime = dateTime;
        }

        // Identity-related Domain entities
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<IndividualProfile> individualProfiles=> Set<IndividualProfile>();
        public DbSet<CorporateProfile> CorporateProfiles => Set<CorporateProfile>();
        public DbSet<SystemPermission> Permissions => Set<SystemPermission>();
        public DbSet<RoleDefaultPermission> RoleDefaultPermissions => Set<RoleDefaultPermission>();
        public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
        public DbSet<UserHierarchy> UserHierarchies => Set<UserHierarchy>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<ContactInfo> ContactInfos { get; set; }

        // Business entities
        public DbSet<MasterType> MasterTypes => Set<MasterType>();
        public DbSet<MasterAttributeDefinition> MasterAttributeDefinitions => Set<MasterAttributeDefinition>();
        public DbSet<MasterValue> MasterValues => Set<MasterValue>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply all IEntityTypeConfiguration<> from current assembly
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Optional: Global query filter for soft delete
            builder.Entity<UserProfile>().HasQueryFilter(p => !p.IsDeleted);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.UserId ?? Guid.Empty;

            foreach (var entry in ChangeTracker.Entries<UserProfile>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = _dateTime.UtcNow;
                        entry.Entity.CreatedBy = userId;
                        entry.Entity.IsActive = true;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = _dateTime.UtcNow;
                        entry.Entity.UpdatedBy = userId;
                        break;

                    case EntityState.Deleted:
                        // Soft delete
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.UpdatedAt = _dateTime.UtcNow;
                        entry.Entity.UpdatedBy = userId;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
