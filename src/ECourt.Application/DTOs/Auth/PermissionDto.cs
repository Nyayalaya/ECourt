using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs.Auth
{
    public class PermissionDto
    {
        public Guid Id { get; set; }
        public string PermissionCode { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public string PageName { get; set; }
        public string Action { get; set; }
        public string Scope { get; set; }
        public bool IsActive { get; set; }
    }
}
