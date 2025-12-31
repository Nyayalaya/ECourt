using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Entities
{
    public class UserPermission : Entity
    {
        public Guid UserId { get; private set; }
        public Guid PermissionId { get; private set; }
        public bool IsGranted { get; private set; }
        public DateTime? ExpiresAt { get; private set; }

        private UserPermission() { }

        public static UserPermission Create(
            Guid userId,
            Guid permissionId,
            bool isGranted = true,
            DateTime? expiresAt = null)
        {
            return new UserPermission
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                PermissionId = permissionId,
                IsGranted = isGranted,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void Grant() => IsGranted = true;
        public void Revoke() => IsGranted = false;
        public bool IsExpired() => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
        public bool IsActive() => IsGranted && !IsExpired();
    }
}
