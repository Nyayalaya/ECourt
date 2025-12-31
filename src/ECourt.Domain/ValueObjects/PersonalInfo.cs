using ECourt.Domain.Enums;
using ECourt.Domain.Shared;
namespace ECourt.Domain.ValueObjects
{  
    public class PersonalInfo : ValueObject
    {
        public string FirstName { get; }
        public string MiddleName { get; }
        public string LastName { get; }
        public DateTime DateOfBirth { get; }
        public Gender Gender { get; }
        public string Nationality { get; }
        public string EnrollmentNumber { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();
        private PersonalInfo() { } // EF Core

        private PersonalInfo(
            string firstName,
            string middleName,
            string lastName,
            DateTime dateOfBirth,
            Gender gender,
            string nationality,
            string enrollmentNumber
            )
        {
            FirstName = firstName;
            MiddleName = middleName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Nationality = nationality;
            EnrollmentNumber = enrollmentNumber;
        }

        public static PersonalInfo Create(
            string firstName,
            string middleName,
            string lastName,
            DateTime dateOfBirth,
            Gender gender,
            string nationality,
            string enrollmentNumber 
            )
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required", nameof(firstName));

            if (string.IsNullOrWhiteSpace(enrollmentNumber))
                throw new ArgumentException("Enrollment is required", nameof(enrollmentNumber));

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required", nameof(lastName));

            if (dateOfBirth > DateTime.Today)
                throw new ArgumentException("Date of birth cannot be in the future", nameof(dateOfBirth));

            var age = DateTime.Today.Year - dateOfBirth.Year;
            if (age < 18 || age > 120)
                throw new ArgumentException("Age must be between 13 and 120 years", nameof(dateOfBirth));

            return new PersonalInfo(
                firstName.Trim(),
                middleName?.Trim(),
                lastName.Trim(),
                dateOfBirth,
                gender,
                nationality, enrollmentNumber
               );
        }

        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return MiddleName ?? string.Empty;
            yield return LastName;
            yield return DateOfBirth;
            yield return Gender;
            yield return Nationality;
            yield return EnrollmentNumber;
        }
    }
}
