using ECourt.Domain.Entities;
using ECourt.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace ECourt.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public RegisterType RegisterType { get; set; }
        public UserRole UserType { get; set; }
        public virtual UserProfile? Profile { get; set; }
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public virtual ICollection<UserHierarchy> Supervisors { get; set; } = new List<UserHierarchy>();
        public virtual ICollection<UserHierarchy> Subordinates { get; set; } = new List<UserHierarchy>();
    }
}
