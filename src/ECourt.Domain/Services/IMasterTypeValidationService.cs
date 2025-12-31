using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Services
{
    public interface IMasterTypeValidationService
    {
        Task<bool> CanDeleteMasterTypeAsync(Guid masterTypeId, CancellationToken cancellationToken = default);
    }
}
