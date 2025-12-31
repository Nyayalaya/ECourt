using ECourt.Domain.Enums;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Entities
{  
    public class SystemPermission:Entity
    {
        public string PermissionCode { get; private set; }
        public string DisplayName { get; private set; }
        public string Description { get; private set; }
        public Module Module { get; private set; }
        public string PageName { get; private set; }
        public PermissionAction Action { get; private set; }
        public PermissionScope Scope { get; private set; }
        public bool IsActive { get; private set; }

        private SystemPermission() { }

        public static SystemPermission Create(
            string permissionCode,
            string displayName,
            string description,
            Module module,
            string pageName,
            PermissionAction action,
            PermissionScope scope)
        {
            if (string.IsNullOrWhiteSpace(permissionCode))
                throw new DomainValidationException("Permission code is required");

            return new SystemPermission
            {
                Id = Guid.NewGuid(),
                PermissionCode = permissionCode,
                DisplayName = displayName,
                Description = description,
                Module = module,
                PageName = pageName,
                Action = action,
                Scope = scope,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;

        public void Update(string displayName, string description)
        {
            DisplayName = displayName;
            Description = description;
            MarkAsUpdated();
        }
    }
}
