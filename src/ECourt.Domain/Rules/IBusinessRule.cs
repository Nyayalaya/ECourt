using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Rules
{
    public interface IBusinessRule
    {
        string RuleName { get; }
        string Message { get; }
        bool IsBroken();
    }
}
