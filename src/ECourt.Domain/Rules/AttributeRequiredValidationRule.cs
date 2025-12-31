using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Rules
{
    public sealed class AttributeRequiredValidationRule:IBusinessRule
    {
        private readonly AttributeDataType _dataType;
        private readonly bool _isRequired;

        public string RuleName => "AttributeRequiredValidation";
        public string Message => "Boolean attributes cannot be marked as required";

        public AttributeRequiredValidationRule(AttributeDataType dataType, bool isRequired)
        {
            _dataType = dataType;
            _isRequired = isRequired;
        }

        public bool IsBroken()
        {
            return _dataType == AttributeDataType.Boolean && _isRequired;
        }
    }
}
