using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Enums
{
    /// <summary>
    /// Roles that users can have
    /// Hierarchical: Lawyer > Associate > Clerk
    /// </summary>
    public enum UserRole
    {
        SuperAdmin = 1,
        Lawyer = 2,
        Associate = 3,
        Clerk = 4,
        CorporateUser = 5
    }
}
