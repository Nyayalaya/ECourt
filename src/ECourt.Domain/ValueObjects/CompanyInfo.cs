using ECourt.Domain.Shared;
namespace ECourt.Domain.ValueObjects
{
    public class CompanyInfo : ValueObject
    {
        public string CompanyName { get; }
        public string RegistrationNumber { get; }
        public DateTime? IncorporationDate { get; }
        public string? GstNumber { get; }
        private CompanyInfo() { } // EF Core

        public CompanyInfo(
            string companyName,
            string registrationNumber,
            DateTime? incorporationDate,
            string? gstNumber)
        {
            CompanyName = companyName;
            RegistrationNumber = registrationNumber;
            IncorporationDate = incorporationDate;
            GstNumber = gstNumber;
        }

        public static CompanyInfo Create(
            string companyName,
            string registrationNumber,
            DateTime? incorporationDate = null,
            string? gstNumber = null,string? AutherizedPerson=null)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("Company name is required", nameof(companyName));
            if (string.IsNullOrWhiteSpace(registrationNumber))
                throw new ArgumentException("Registration number is required", nameof(registrationNumber));
            return new CompanyInfo(
                companyName.Trim(),
                registrationNumber.Trim(),
                incorporationDate,
                gstNumber?.Trim());
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return CompanyName;
            yield return RegistrationNumber;
            yield return GstNumber ?? string.Empty;
        }
    }
}
