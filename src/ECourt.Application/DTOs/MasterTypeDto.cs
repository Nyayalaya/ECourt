using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs
{
    public record MasterTypeDto
    {
        public Guid Id { get; init; }
        public string Code { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public MasterTypeCategory Category { get; init; }
        public bool IsActive { get; init; }
        public int DisplayOrder { get; init; }
        
    }
}
