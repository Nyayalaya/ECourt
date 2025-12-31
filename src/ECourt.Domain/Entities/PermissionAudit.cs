using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Entities
{
    /// <summary>
    /// Audit trail for permission changes
    /// Tracks all permission assignments, overrides, delegations
    /// </summary>
    public class PermissionAudit:Entity
    {
        public Guid Id { get; private set; }
        public Guid? UserId { get; private set; }
        public Guid? SystemPermissionId { get; private set; }
        public string Action { get; private set; } // "Assigned", "Revoked", "Overridden", "Delegated"
        public bool OldValue { get; private set; }
        public bool NewValue { get; private set; }
        public Guid PerformedBy { get; private set; }
        public string PerformedByRole { get; private set; }
        public string Reason { get; private set; }
        public string IpAddress { get; private set; }
        public DateTime PerformedAt { get; private set; }

        private PermissionAudit() { }

        public static PermissionAudit Create(
            Guid? userId,
            Guid? systemPermissionId,
            string action,
            bool oldValue,
            bool newValue,
            Guid performedBy,
            string performedByRole,
            string reason,
            string ipAddress)
        {
            return new PermissionAudit
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SystemPermissionId = systemPermissionId,
                Action = action,
                OldValue = oldValue,
                NewValue = newValue,
                PerformedBy = performedBy,
                PerformedByRole = performedByRole,
                Reason = reason,
                IpAddress = ipAddress,
                PerformedAt = DateTime.UtcNow
            };
        }
    }
}

