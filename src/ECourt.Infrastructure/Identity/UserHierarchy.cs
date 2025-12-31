using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Identity
{
    public class UserHierarchy : Entity
    {
        public Guid SupervisorId { get; set; }
        public Guid SubordinateId { get; set; }

        public DateTime AssignedAt { get; set; }
        public bool IsActive { get; set; }

        public virtual ApplicationUser Supervisor { get; set; } = null!;
        public virtual ApplicationUser Subordinate { get; set; } = null!;
    }
}
