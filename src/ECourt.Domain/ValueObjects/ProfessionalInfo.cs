using ECourt.Domain.Enums;
using ECourt.Domain.Shared;

namespace ECourt.Domain.ValueObjects
{
    public sealed class ProfessionalInfo : ValueObject
    {
        public string RegistrationNumber { get; }
        public string PracticeArea { get; }
        public int ExperienceYears { get; }

        private ProfessionalInfo() { }

        private ProfessionalInfo(
            string registrationNumber,
            string practiceArea,
            int experienceYears)
        {
            RegistrationNumber = registrationNumber;
            PracticeArea = practiceArea;
            ExperienceYears = experienceYears;
        }

        public static ProfessionalInfo Create(
            string registrationNumber,
            string practiceArea,
            int experienceYears)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
                throw new ArgumentException("Registration number is required");

            if (experienceYears < 0 || experienceYears > 60)
                throw new ArgumentException("Invalid experience years");

            return new ProfessionalInfo(
                registrationNumber.Trim(),
                practiceArea?.Trim(),
                experienceYears
            );
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return RegistrationNumber;
            yield return PracticeArea ?? string.Empty;
            yield return ExperienceYears;
        }
    }
}
