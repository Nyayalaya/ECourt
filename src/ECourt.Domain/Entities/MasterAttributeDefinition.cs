using ECourt.Domain.Enums;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Rules;
using ECourt.Domain.Shared;
using ECourt.Domain.ValueObjects;


namespace ECourt.Domain.Entities
{
    public sealed class MasterAttributeDefinition:Entity
    {
        public Guid MasterTypeId { get; private set; }
        public string AttributeKey { get; private set; }
        public AttributeName AttributeName { get; private set; }
        public AttributeDataType DataType { get; private set; }
        public AttributeInputType InputType { get; private set; }
        public bool IsRequired { get; private set; }
        public bool IsUnique { get; private set; }
        public string DefaultValue { get; private set; }
        public string PlaceholderText { get; private set; }
        public string HelpText { get; private set; }
        public int DisplayOrder { get; private set; }
        private readonly List<ValidationRule> _validationRules = new();
        public IReadOnlyCollection<ValidationRule> ValidationRules => _validationRules.AsReadOnly();

        private readonly List<MasterValue> _masterValues = new();
        public IReadOnlyCollection<MasterValue> MasterValues => _masterValues.AsReadOnly();

        private MasterAttributeDefinition() { } // EF Core

        private MasterAttributeDefinition(
            Guid masterTypeId,
            string attributeKey,
            AttributeName attributeName,
            AttributeDataType dataType,
            AttributeInputType inputType,
            bool isRequired,
            bool isUnique,
            string defaultValue,
            string placeholderText,
            string helpText,
            int displayOrder)
        {
            MasterTypeId = masterTypeId;
            AttributeKey = attributeKey;
            AttributeName = attributeName;
            DataType = dataType;
            InputType = inputType;
            IsRequired = isRequired;
            IsUnique = isUnique;
            DefaultValue = defaultValue;
            PlaceholderText = placeholderText;
            HelpText = helpText;
            DisplayOrder = displayOrder;
            IsActive = true;
        }

        public static MasterAttributeDefinition Create(
            Guid masterTypeId,
            string attributeKey,
            string attributeName,
            AttributeDataType dataType,
            AttributeInputType inputType,
            bool isRequired,
            bool isUnique,
            string defaultValue,
            string placeholderText,
            string helpText,
            int displayOrder)
        {
            if (string.IsNullOrWhiteSpace(attributeKey))
                throw new DomainValidationException("Attribute key cannot be empty");

            var name = AttributeName.Create(attributeName);

            // Check business rule
            var requiredRule = new AttributeRequiredValidationRule(dataType, isRequired);
            if (requiredRule.IsBroken())
                throw new BusinessRuleException(requiredRule.RuleName, requiredRule.Message);

            if (displayOrder < 0)
                throw new DomainValidationException("Display order must be non-negative");

            return new MasterAttributeDefinition(
                masterTypeId,
                attributeKey,
                name,
                dataType,
                inputType,
                isRequired,
                isUnique,
                defaultValue ?? string.Empty,
                placeholderText ?? string.Empty,
                helpText ?? string.Empty,
                displayOrder);
        }

        public void Update(
            string attributeName,
            bool isRequired,
            string defaultValue,
            string placeholderText,
            string helpText,
            int displayOrder)
        {
            var name = AttributeName.Create(attributeName);

            var requiredRule = new AttributeRequiredValidationRule(DataType, isRequired);
            if (requiredRule.IsBroken())
                throw new BusinessRuleException(requiredRule.RuleName, requiredRule.Message);

            AttributeName = name;
            IsRequired = isRequired;
            DefaultValue = defaultValue ?? string.Empty;
            PlaceholderText = placeholderText ?? string.Empty;
            HelpText = helpText ?? string.Empty;
            DisplayOrder = displayOrder;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddValidationRule(ValidationRule rule)
        {
            _validationRules.Add(rule);
            UpdatedAt = DateTime.UtcNow;
        }

        public void ClearValidationRules()
        {
            _validationRules.Clear();
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddMasterValue(MasterValue value)
        {
            if (_masterValues.Any(v => v.Value == value.Value))
                throw new DuplicateEntityException("MasterValue", value.Value);

            _masterValues.Add(value);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
