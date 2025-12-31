using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Common
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }      // Identity User Id
        Guid? UserProfileId { get; } // Domain UserProfile Id
        Guid? TenantId { get; }
        bool IsAuthenticated { get; }
    }
}
