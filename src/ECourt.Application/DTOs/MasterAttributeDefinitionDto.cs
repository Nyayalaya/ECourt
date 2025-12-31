using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs
{
    public record MasterAttributeDefinitionDto
    {
        public Guid Id { get; init; }
        public Guid MasterTypeId { get; init; }
        public string AttributeKey { get; init; }
        public string AttributeName { get; init; }
        public AttributeDataType DataType { get; init; }
        public AttributeInputType InputType { get; init; }
        public bool IsRequired { get; init; }
        public bool IsUnique { get; init; }
        public string DefaultValue { get; init; }
        public string PlaceholderText { get; init; }
        public string HelpText { get; init; }
        public int DisplayOrder { get; init; }
        public bool IsActive { get; init; }
        public List<ValidationRuleDto> ValidationRules { get; init; }
        public List<MasterValueDto> MasterValues { get; init; }
    }
}
