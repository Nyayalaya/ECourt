using ECourt.Application.Common;
using ECourt.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterValues.Commands
{
    public record CreateMasterValueCommand : ICommand<Result<MasterValueDto>>
    {
        public Guid AttributeDefinitionId { get; init; }
        public string Value { get; init; }
        public string DisplayText { get; init; }
        public string Description { get; init; }
        public int DisplayOrder { get; init; }
        public bool IsDefault { get; init; }
    }
}
