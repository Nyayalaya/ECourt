using ECourt.Application.Common;
using ECourt.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Queries
{
    public record GetAllMasterTypesQuery : IQuery<Result<List<MasterTypeDto>>>
    {
    }
}
