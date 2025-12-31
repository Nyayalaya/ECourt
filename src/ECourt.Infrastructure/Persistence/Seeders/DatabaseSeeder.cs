using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Persistence.Seeders
{
    public class DatabaseSeeder
    {
        private readonly IEnumerable<IDatabaseSeeder> _seeders;

        public DatabaseSeeder(IEnumerable<IDatabaseSeeder> seeders)
        {
            _seeders = seeders;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            foreach (var seeder in _seeders)
            {
                await seeder.SeedAsync(cancellationToken);
            }
        }
    }
}
