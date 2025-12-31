using ECourt.Application.Common;
using ECourt.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public record DeleteMasterTypeCommand : ICommand<Result<Guid>>
    {
        public Guid Id { get; init; }
    }
}
