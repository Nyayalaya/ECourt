using ECourt.Domain.Exceptions;
using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.ValueObjects
{
    // Attribute Definition Name
    public sealed class AttributeName : ValueObject
    {
        public string Value { get; }

        private AttributeName(string value)
        {
            Value = value;
        }

        public static AttributeName Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Attribute name cannot be empty");

            if (name.Length < 2 || name.Length > 100)
                throw new DomainValidationException("Attribute name must be between 2 and 100 characters");

            return new AttributeName(name.Trim());
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
