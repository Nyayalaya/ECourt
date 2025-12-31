using ECourt.Domain.Enums;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.ValueObjects
{
    // Validation Rule Configuration
    public sealed class ValidationRule : ValueObject
    {
        public ValidationRuleType RuleType { get; }
        public string RuleValue { get; }
        public string ErrorMessage { get; }

        private ValidationRule(ValidationRuleType ruleType, string ruleValue, string errorMessage)
        {
            RuleType = ruleType;
            RuleValue = ruleValue;
            ErrorMessage = errorMessage;
        }

        public static ValidationRule Create(ValidationRuleType ruleType, string ruleValue, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
                throw new DomainValidationException("Error message cannot be empty");

            return new ValidationRule(ruleType, ruleValue ?? string.Empty, errorMessage);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return RuleType;
            yield return RuleValue;
            yield return ErrorMessage;
        }
    }
}
