using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Enums
{
    public enum  ValidationRuleType
    {
        Required = 1,
        MinLength = 2,
        MaxLength = 3,
        Range = 4,
        Regex = 5,
        Email = 6,
        Url = 7,
        Custom = 8
    }
}
