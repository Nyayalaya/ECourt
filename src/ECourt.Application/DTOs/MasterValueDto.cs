using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs
{
    public record MasterValueDto
    {
        public Guid Id { get; init; }
        public Guid AttributeDefinitionId { get; init; }
        public string Value { get; init; }
        public string DisplayText { get; init; }
        public string Description { get; init; }
        public int DisplayOrder { get; init; }
        public bool IsActive { get; init; }
        public bool IsDefault { get; init; }
    }
}
