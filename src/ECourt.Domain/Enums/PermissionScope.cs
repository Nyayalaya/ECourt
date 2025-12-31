using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Enums
{
    /// <summary>
    /// Permission scope level
    /// </summary>
    public enum PermissionScope
    {
        Module = 1,    // Entire module
        Page = 2,      // Specific page within module
        Action = 3 ,    // Specific action on a page
        All = 4,       // All scopes
        Own = 5        // Own data only
    }
}
