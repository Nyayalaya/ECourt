using ECourt.Domain.Enums;
using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Entities
{
    /// <summary>
    /// Default permissions assigned to a role by Super Admin
    /// Template for what permissions a role should have
    /// </summary>
    public class RoleDefaultPermission:Entity
    {
        public Guid Id { get; private set; }
        public UserRole Role { get; private set; }
        public Guid SystemPermissionId { get; private set; }
        public bool IsGranted { get; private set; }
        public DateTime AssignedAt { get; private set; }
        public Guid AssignedBy { get; private set; } // Super Admin who assigned

        // Navigation
        public virtual SystemPermission SystemPermission { get; private set; }

        private RoleDefaultPermission() { }

        public static RoleDefaultPermission Create(
            UserRole role,
            Guid systemPermissionId,
            Guid assignedBy)
        {
            return new RoleDefaultPermission
            {
                Id = Guid.NewGuid(),
                Role = role,
                SystemPermissionId = systemPermissionId,
                IsGranted = true,
                AssignedAt = DateTime.UtcNow,
                AssignedBy = assignedBy
            };
        }
    }
}
