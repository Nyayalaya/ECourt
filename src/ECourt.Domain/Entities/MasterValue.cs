using ECourt.Domain.Exceptions;
using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Entities
{
    public sealed class MasterValue : Entity
    {
        public Guid AttributeDefinitionId { get; private set; }
        public string Value { get; private set; }
        public string DisplayText { get; private set; }
        public string Description { get; private set; }
        public int DisplayOrder { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsDefault { get; private set; }

        private MasterValue() { } // EF Core

        private MasterValue(
            Guid attributeDefinitionId,
            string value,
            string displayText,
            string description,
            int displayOrder,
            bool isDefault)
        {
            AttributeDefinitionId = attributeDefinitionId;
            Value = value;
            DisplayText = displayText;
            Description = description;
            DisplayOrder = displayOrder;
            IsDefault = isDefault;
            IsActive = true;
        }

        public static MasterValue Create(
            Guid attributeDefinitionId,
            string value,
            string displayText,
            string description,
            int displayOrder,
            bool isDefault)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainValidationException("Master value cannot be empty");

            if (string.IsNullOrWhiteSpace(displayText))
                throw new DomainValidationException("Display text cannot be empty");

            if (displayOrder < 0)
                throw new DomainValidationException("Display order must be non-negative");

            return new MasterValue(
                attributeDefinitionId,
                value,
                displayText,
                description ?? string.Empty,
                displayOrder,
                isDefault);
        }

        public void Update(string displayText, string description, int displayOrder, bool isDefault)
        {
            if (string.IsNullOrWhiteSpace(displayText))
                throw new DomainValidationException("Display text cannot be empty");

            DisplayText = displayText;
            Description = description ?? string.Empty;
            DisplayOrder = displayOrder;
            IsDefault = isDefault;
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
    }
}
