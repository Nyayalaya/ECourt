using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs
{
    public record CreateValidationRuleDto
    {
        public ValidationRuleType RuleType { get; init; }
        public string RuleValue { get; init; }
        public string ErrorMessage { get; init; }
    }
}
