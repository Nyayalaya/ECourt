using ECourt.Domain.Enums;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Rules;
using ECourt.Domain.Shared;
using ECourt.Domain.ValueObjects;

namespace ECourt.Domain.Entities
{
    public sealed class MasterType:Entity
    {
        public MasterTypeCode Code { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public MasterTypeCategory Category { get; private set; }
        public bool IsActive { get; private set; }
        public int DisplayOrder { get; private set; }

        private readonly List<MasterAttributeDefinition> _attributeDefinitions = new();
        public IReadOnlyCollection<MasterAttributeDefinition> AttributeDefinitions => _attributeDefinitions.AsReadOnly();

        private MasterType() { } // EF Core

        private MasterType(
            MasterTypeCode code,
            string name,
            string description,
            MasterTypeCategory category,
            int displayOrder)
        {
            Code = code;
            Name = name;
            Description = description;
            Category = category;
            DisplayOrder = displayOrder;
            IsActive = true;
        }

        public static MasterType Create(
            string code,
            string name,
            string description,
            MasterTypeCategory category,
            int displayOrder,
            Func<string, bool> codeExistsFunc)
        {
            var typeCode = MasterTypeCode.Create(code);

            // Check business rule
            var uniqueRule = new MasterTypeCodeMustBeUniqueRule(() => codeExistsFunc(typeCode.Value));
            if (uniqueRule.IsBroken())
                throw new BusinessRuleException(uniqueRule.RuleName, uniqueRule.Message);

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Master type name cannot be empty");

            if (displayOrder < 0)
                throw new DomainValidationException("Display order must be non-negative");

            return new MasterType(typeCode, name, description ?? string.Empty, category, displayOrder);
        }

        public void Update(string name, string description, int displayOrder)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Master type name cannot be empty");

            if (displayOrder < 0)
                throw new DomainValidationException("Display order must be non-negative");

            Name = name;
            Description = description ?? string.Empty;
            DisplayOrder = displayOrder;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddAttributeDefinition(MasterAttributeDefinition definition)
        {
            if (_attributeDefinitions.Any(a => a.AttributeKey == definition.AttributeKey))
                throw new DuplicateEntityException("AttributeDefinition", definition.AttributeKey);

            _attributeDefinitions.Add(definition);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
