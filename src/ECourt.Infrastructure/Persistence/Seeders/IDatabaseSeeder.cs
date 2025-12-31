using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Persistence.Seeders
{
    public interface IDatabaseSeeder
    {
        Task SeedAsync(CancellationToken cancellationToken = default);
    }
}
