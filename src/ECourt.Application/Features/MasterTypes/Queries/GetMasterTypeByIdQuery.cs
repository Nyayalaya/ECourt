using ECourt.Application.Common;
using ECourt.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Queries
{
    public record GetMasterTypeByIdQuery : IQuery<Result<MasterTypeDetailDto>>
    {
        public Guid Id { get; init; }
    }
}
