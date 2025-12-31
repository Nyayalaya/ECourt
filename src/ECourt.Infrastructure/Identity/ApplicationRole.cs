using ECourt.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Identity
{
    /// <summary>
    /// Extend IdentityRole WITHOUT modifying the base table
    /// </summary>
    public class ApplicationRole : IdentityRole<Guid>
    {
        // DO NOT add custom properties here
        // Only navigation properties

        public virtual ICollection<RoleDefaultPermission> DefaultPermissions { get; set; }
            = new List<RoleDefaultPermission>();
    }
}
