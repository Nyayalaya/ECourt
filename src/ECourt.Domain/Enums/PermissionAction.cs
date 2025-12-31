using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Enums
{
    /// <summary>
    /// Actions that can be performed on modules
    /// </summary>
    public enum PermissionAction
    {
        View = 1,
        Create = 2,
        Edit = 3,
        Delete = 4,
        Assign = 5,
        Close = 6,
        Approve = 7,
        Export = 8,
        Archive = 9
    }
}
