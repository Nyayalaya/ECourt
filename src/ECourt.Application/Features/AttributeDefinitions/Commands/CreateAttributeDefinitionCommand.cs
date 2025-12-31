using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.AttributeDefinitions.Commands
{
    public record CreateAttributeDefinitionCommand : ICommand<Result<MasterAttributeDefinitionDto>>
    {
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
        public List<CreateValidationRuleDto> ValidationRules { get; init; }
    }
}
