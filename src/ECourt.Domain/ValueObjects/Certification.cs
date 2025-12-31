using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.ValueObjects
{
    public class Certification : ValueObject
    {
        public string Name { get; }
        public string IssuingOrganization { get; }
        public DateTime IssueDate { get; }
        public DateTime? ExpiryDate { get; }
        public string CredentialId { get; }
        public string CredentialUrl { get; }

        private Certification() { }

        private Certification(
            string name,
            string issuingOrganization,
            DateTime issueDate,
            DateTime? expiryDate,
            string credentialId,
            string credentialUrl)
        {
            Name = name;
            IssuingOrganization = issuingOrganization;
            IssueDate = issueDate;
            ExpiryDate = expiryDate;
            CredentialId = credentialId;
            CredentialUrl = credentialUrl;
        }

        public static Certification Create(
            string name,
            string issuingOrganization,
            DateTime issueDate,
            DateTime? expiryDate = null,
            string credentialId = null,
            string credentialUrl = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Certification name is required", nameof(name));

            if (string.IsNullOrWhiteSpace(issuingOrganization))
                throw new ArgumentException("Issuing organization is required", nameof(issuingOrganization));

            return new Certification(
                name.Trim(),
                issuingOrganization.Trim(),
                issueDate,
                expiryDate,
                credentialId?.Trim(),
                credentialUrl?.Trim());
        }

        public bool IsExpired() => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Today;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Name;
            yield return IssuingOrganization;
            yield return CredentialId ?? string.Empty;
        }
    }
}
