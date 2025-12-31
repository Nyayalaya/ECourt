using ECourt.Domain.Enums;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Shared;
using ECourt.Domain.ValueObjects;

namespace ECourt.Domain.Entities
{
    public class UserProfile : Entity
    {
        public Guid UserId { get; private set; }
        public RegisterType UserType { get; private set; }
        public IndividualProfile? IndividualProfile { get; private set; }
        public CorporateProfile? CorporateProfile { get; private set; }

        private readonly List<ContactInfo> _contactInfo = new();
        public IReadOnlyCollection<ContactInfo> ContactInfo => _contactInfo.AsReadOnly();

        private readonly List<Address> _addresses = new();
        public IReadOnlyCollection<Address> Addresses => _addresses.AsReadOnly();
        public string? ProfilePictureUrl { get; private set; }
        public bool IsProfileComplete { get; private set; }

        private UserProfile() { } // EF Core

        // ---------- FACTORIES ----------
        public static UserProfile CreateIndividual(Guid userId,IndividualProfile individualProfile)
        {
            if (individualProfile == null)
                throw new DomainValidationException("Individual profile is required");

            return new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                UserType= RegisterType.Lawyer,
                IndividualProfile = individualProfile
            };
        }

        public static UserProfile CreateCorporate(
            Guid userId,
            CorporateProfile corporateProfile)
        {
            return new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                UserType = RegisterType.Corporate,
                CorporateProfile = corporateProfile
            };
        }

        // --------------------
        // Contact Info
        // --------------------
        public void AddContactInfo(ContactInfo contactInfo)
        {
            if (contactInfo.IsPrimary &&
                _contactInfo.Any(c => c.Type == contactInfo.Type && c.IsPrimary))
            {
                throw new DomainValidationException($"Primary {contactInfo.Type} contact already exists");
            }

            _contactInfo.Add(contactInfo);
            CheckProfileCompleteness();
        }

        public void UpdateContactInfo(Guid contactId, Action<ContactInfo> updateAction)
        {
            var contact = _contactInfo.FirstOrDefault(c => c.Id == contactId)
                ?? throw new DomainValidationException("Contact not found");

            updateAction(contact);
            CheckProfileCompleteness();
        }

        public void RemoveContactInfo(Guid contactId)
        {
            var contact = _contactInfo.FirstOrDefault(c => c.Id == contactId);
            if (contact != null)
            {
                _contactInfo.Remove(contact);
                CheckProfileCompleteness();
            }
        }

        // --------------------
        // Address
        // --------------------
        public void AddAddress(Address address)
        {
            if (address.IsPrimary)
            {
                foreach (var addr in _addresses.Where(a => a.Type == address.Type))
                {
                    addr.UnsetPrimary();
                }
            }

            _addresses.Add(address);
            CheckProfileCompleteness();
        }

        public void UpdateAddress(Guid addressId, Action<Address> updateAction)
        {
            var address = _addresses.FirstOrDefault(a => a.Id == addressId)
                ?? throw new DomainValidationException("Address not found");

            updateAction(address);
            CheckProfileCompleteness();
        }

        public void RemoveAddress(Guid addressId)
        {
            var address = _addresses.FirstOrDefault(a => a.Id == addressId);
            if (address != null)
            {
                _addresses.Remove(address);
                CheckProfileCompleteness();
            }
        }

        

        // --------------------
        // Profile Settings
        // --------------------
        public void UpdateProfilePicture(string pictureUrl)
        {
            ProfilePictureUrl = pictureUrl;
        }

        // --------------------
        // Queries
        // --------------------
        public Address? GetPrimaryAddress(AddressType type) =>
            _addresses.FirstOrDefault(a => a.Type == type && a.IsPrimary);

        public ContactInfo? GetPrimaryContact(ContactType type) =>
            _contactInfo.FirstOrDefault(c => c.Type == type && c.IsPrimary);

        // --------------------
        // Invariants
        // --------------------
        private void CheckProfileCompleteness()
        {
            bool identityCompleted =
                UserType == RegisterType.Corporate
                    ? CorporateProfile != null
                    : IndividualProfile != null;

            IsProfileComplete =
                identityCompleted &&
                _addresses.Any(a => a.IsPrimary) &&
                _contactInfo.Any(c => c.IsPrimary);
        }
    }
}
