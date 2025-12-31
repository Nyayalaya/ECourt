using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Identity
{
    public class RolePermission : Entity
    {
        public Guid RoleId { get; private set; }
        public Guid PermissionId { get; private set; }
        public bool IsGranted { get; private set; }

        private RolePermission() { }

        public static RolePermission Create(Guid roleId, Guid permissionId, bool isGranted = true)
        {
            return new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = roleId,
                PermissionId = permissionId,
                IsGranted = isGranted,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void Grant() => IsGranted = true;
        public void Revoke() => IsGranted = false;
    }
}
