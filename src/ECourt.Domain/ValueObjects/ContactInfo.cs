using ECourt.Domain.Enums;
using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.ValueObjects
{
    /// <summary>
    /// Value Object for contact information
    /// Can be phone, email, WhatsApp, etc.
    /// </summary>
    public class ContactInfo : ValueObject
    {
        public Guid Id { get; }
        public ContactType Type { get; }
        public string Value { get; }
        public bool IsPrimary { get; }
        public bool IsVerified { get; }
        public DateTime? VerifiedAt { get; }

        private ContactInfo() { } // EF Core

        private ContactInfo(
            ContactType type,
            string value,
            bool isPrimary,
            bool isVerified = false)
        {
            Id = Guid.NewGuid();
            Type = type;
            Value = value;
            IsPrimary = isPrimary;
            IsVerified = isVerified;
            VerifiedAt = isVerified ? DateTime.UtcNow : null;
        }

        public static ContactInfo Create(
            ContactType type,
            string value,
            bool isPrimary,
            bool isVerified = false)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Contact value is required", nameof(value));

            // Validate based on type
            switch (type)
            {
                case ContactType.Mobile:
                case ContactType.Phone:
                case ContactType.WhatsApp:
                    if (!IsValidPhoneNumber(value))
                        throw new ArgumentException("Invalid phone number format", nameof(value));
                    break;

                case ContactType.Email:
                case ContactType.WorkEmail:
                    if (!IsValidEmail(value))
                        throw new ArgumentException("Invalid email format", nameof(value));
                    break;
            }

            return new ContactInfo(type, value.Trim(), isPrimary, isVerified);
        }

        public ContactInfo MarkAsVerified()
        {
            return new ContactInfo(Type, Value, IsPrimary, true);
        }

        private static bool IsValidPhoneNumber(string phone)
        {
            // Basic validation - adjust based on requirements
            var cleaned = new string(phone.Where(char.IsDigit).ToArray());
            return cleaned.Length >= 10 && cleaned.Length <= 15;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Type;
            yield return Value;
        }
    }
}
