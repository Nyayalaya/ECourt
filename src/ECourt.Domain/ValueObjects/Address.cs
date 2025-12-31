using ECourt.Domain.Enums;
using ECourt.Domain.Shared;

namespace ECourt.Domain.Entities
{
    public class Address : Entity
    {
        public AddressType Type { get; private set; }

        public string AddressLine1 { get; private set; } = null!;
        public string? AddressLine2 { get; private set; }
        public string City { get; private set; } = null!;
        public string State { get; private set; } = null!;
        public string Country { get; private set; } = null!;
        public string PostalCode { get; private set; } = null!;

        public bool IsPrimary { get; private set; }

        private Address() { } // EF Core

        private Address(
            AddressType type,
            string addressLine1,
            string? addressLine2,
            string city,
            string state,
            string country,
            string postalCode,
            bool isPrimary)
        {
            Type = type;
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            City = city;
            State = state;
            Country = country;
            PostalCode = postalCode;
            IsPrimary = isPrimary;
        }

        public static Address Create(
            AddressType type,
            string addressLine1,
            string? addressLine2,
            string city,
            string state,
            string country,
            string postalCode,
            bool isPrimary)
        {
            return new Address(
                type,
                addressLine1,
                addressLine2,
                city,
                state,
                country,
                postalCode,
                isPrimary);
        }

        // --------------------
        // Domain Behavior
        // --------------------
        public void SetPrimary()
        {
            IsPrimary = true;
        }

        public void UnsetPrimary()
        {
            IsPrimary = false;
        }

        public void Update(
            string addressLine1,
            string? addressLine2,
            string city,
            string state,
            string country,
            string postalCode)
        {
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            City = city;
            State = state;
            Country = country;
            PostalCode = postalCode;
        }
    }
}
