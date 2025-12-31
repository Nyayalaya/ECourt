using ECourt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECourt.Infrastructure.Persistence.Seeders
{
    public class RoleSeeder : IDatabaseSeeder
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public RoleSeeder(RoleManager<IdentityRole<Guid>> roleManager)
        {
            _roleManager = roleManager;
        }
        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var roles = new[]
            {
                ApplicationRoles.Lawyer,
                ApplicationRoles.Corporate,
                ApplicationRoles.Associate,
                ApplicationRoles.Clerk
            };

            foreach (var roleName in roles)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var role = new IdentityRole<Guid>
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpperInvariant()
                    };

                    var result = await _roleManager.CreateAsync(role);

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role '{roleName}': " +
                            string.Join(", ", result.Errors.Select(e => e.Description))
                        );
                    }
                }
            }
        }
    }
}
