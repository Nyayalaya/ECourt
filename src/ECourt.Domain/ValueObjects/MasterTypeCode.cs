using ECourt.Domain.Exceptions;
using ECourt.Domain.Shared;
namespace ECourt.Domain.ValueObjects
{
    public sealed class MasterTypeCode : ValueObject
    {
        public string Value { get; }

        private MasterTypeCode(string value)
        {
            Value = value;
        }

        public static MasterTypeCode Create(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new DomainValidationException("Master type code cannot be empty");

            if (code.Length < 3 || code.Length > 50)
                throw new DomainValidationException("Master type code must be between 3 and 50 characters");

            if (!System.Text.RegularExpressions.Regex.IsMatch(code, "^[A-Z0-9_]+$"))
                throw new DomainValidationException("Master type code must contain only uppercase letters, numbers, and underscores");

            return new MasterTypeCode(code.ToUpperInvariant());
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            throw new NotImplementedException();
        }
    }
}
