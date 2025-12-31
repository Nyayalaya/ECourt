using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Exceptions
{
    public sealed class BusinessRuleException:DomainException
    {
        public string RuleName { get; }

        public BusinessRuleException(string ruleName, string message) : base(message)
        {
            RuleName = ruleName;
        }
    }
}
