using ECourt.Domain.Entities;
using ECourt.Domain.Enums;
using ECourt.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace ECourt.Infrastructure.Persistence.Seeders
{
    public class PermissionSeeder : IDatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public PermissionSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var permissions = new[]
            {
            new
            {
                Code = "UserManagement.View",
                Name = "View Users",
                Description = "View user list",
                Module = Module.UserManagement,
                Resource = "UserList",
                Action = PermissionAction.View,
                Scope = PermissionScope.All
            },
            new
            {
                Code = "UserManagement.Create",
                Name = "Create Users",
                Description = "Create new users",
                Module = Module.UserManagement,
                Resource = "UserCreate",
                Action = PermissionAction.Create,
                Scope = PermissionScope.All
            }
        };

            foreach (var p in permissions)
            {
                var exists = await _context.Permissions
                    .AnyAsync(x => x.PermissionCode == p.Code, cancellationToken);

                if (!exists)
                {
                    _context.Permissions.Add(
                        SystemPermission.Create(
                            p.Code,
                            p.Name,
                            p.Description,
                            p.Module,
                            p.Resource,
                            p.Action,
                            p.Scope
                        )
                    );
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
