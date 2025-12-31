using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs
{
    public record MasterTypeDetailDto : MasterTypeDto
    {
        public List<MasterAttributeDefinitionDto> AttributeDefinitions { get; init; }
    }
}
