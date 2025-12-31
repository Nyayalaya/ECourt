using ECourt.Application.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ECourt.Infrastructure.DependencyInjection
{
    public sealed class ApplicationDbContextFactory
        : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // IMPORTANT: Use Infrastructure project directory
            var basePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..",
                "ECourt.API");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            optionsBuilder.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));

            // Safe design-time services
            ICurrentUserService currentUserService = new DesignTimeCurrentUserService();
            IDateTime dateTime = new SystemDateTime();

            return new ApplicationDbContext(
                optionsBuilder.Options,
                currentUserService,
                dateTime);
        }
    }

    // ✔ SAFE design-time implementation
    internal sealed class DesignTimeCurrentUserService : ICurrentUserService
    {
        public Guid? UserId => Guid.Empty;
        public Guid? UserProfileId => Guid.Empty;
        public Guid? TenantId => Guid.Empty;
        public bool IsAuthenticated => false;
    }

    internal sealed class SystemDateTime : IDateTime
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
