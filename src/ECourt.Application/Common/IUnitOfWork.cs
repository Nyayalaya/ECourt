using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Common
{
    public interface IUnitOfWork
    {
        Task<Guid> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
