using ECourt.Infrastructure.DependencyInjection;
using ECourt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Persistence.Seeders
{
    public class SystemUserSeeder : IDatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public SystemUserSeeder(ApplicationDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }
        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var userManager = _serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = _serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            string superAdminRole = "SuperAdmin";
            string superAdminEmail = "superadmin@domain.com";
            string superAdminPassword = "SuperAdmin@123";

            // 1️⃣ Ensure role exists
            if (!await roleManager.RoleExistsAsync(superAdminRole))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(superAdminRole));
            }

            // 2️⃣ Ensure user exists
            var superAdminUser = await userManager.FindByEmailAsync(superAdminEmail);
            if (superAdminUser == null)
            {
                superAdminUser = new ApplicationUser
                {
                    UserName = superAdminEmail,
                    Email = superAdminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(superAdminUser, superAdminPassword);
                if (!result.Succeeded)
                    throw new Exception("Failed to create SuperAdmin: " + string.Join(", ", result.Errors));
            }

            // 3️⃣ Assign role
            if (!await userManager.IsInRoleAsync(superAdminUser, superAdminRole))
            {
                await userManager.AddToRoleAsync(superAdminUser, superAdminRole);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
