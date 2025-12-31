using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Rules
{
    public sealed class MasterTypeCodeMustBeUniqueRule : IBusinessRule
    {
        private readonly Func<bool> _codeExistsFunc;
        public string RuleName => "MasterTypeCodeMustBeUnique";
        public string Message => "Master type code must be unique";

        public MasterTypeCodeMustBeUniqueRule(Func<bool> codeExistsFunc)
        {
            _codeExistsFunc = codeExistsFunc;
        }

        public bool IsBroken() => _codeExistsFunc();
    }
}
