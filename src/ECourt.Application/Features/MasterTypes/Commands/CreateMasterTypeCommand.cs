using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public record CreateMasterTypeCommand : ICommand<Result<Guid>>
    {
        public string Code { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public MasterTypeCategory Category { get; init; }
        public int DisplayOrder { get; init; }
    }
}
