using ECourt.Application.Common;
using ECourt.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public record UpdateMasterTypeCommand : ICommand<Result<Guid>>
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public int DisplayOrder { get; init; }
    }
}
