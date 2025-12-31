using ECourt.Domain.Enums;
using FluentValidation;
using System.Data;

namespace ECourt.Application.Features.Auth
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterUserCommandValidator()
        {
            /* ---------------- USER TYPE ---------------- */

            RuleFor(x => x.Request.UserType)
                .IsInEnum()
                .Must(x => x == RegisterType.Lawyer || x == RegisterType.Corporate)
                .WithMessage("UserType must be either Individual or Corporate");


            /* ---------------- COMMON ---------------- */

            RuleFor(x => x.Request.UserType)
                .IsInEnum();

            RuleFor(x => x.Request.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Request.Contact)
                .NotEmpty()
                .Matches(@"^[6-9]\d{9}$")
                .WithMessage("Invalid mobile number");

            RuleFor(x => x.Request.Password)
                .NotEmpty()
                .MinimumLength(6);

            /* ---------------- INDIVIDUAL ---------------- */

            When(x => x.Request.UserType == RegisterType.Lawyer, () =>
            {
                RuleFor(x => x.Request.IndividualInfoDto)
                    .NotNull()
                    .WithMessage("Individual details are required");

                When(x => x.Request.IndividualInfoDto != null, () =>
                {
                    RuleFor(x => x.Request.IndividualInfoDto!.FirstName)
                        .NotEmpty()
                        .WithMessage("First name is required");

                    RuleFor(x => x.Request.IndividualInfoDto!.LastName)
                        .NotEmpty()
                        .WithMessage("Last name is required");

                    RuleFor(x => x.Request.IndividualInfoDto!.Gender)
                        .IsInEnum();

                    RuleFor(x => x.Request.IndividualInfoDto!.DateOfBirth)
                        .Must(BeAtLeast18YearsOld)
                        .WithMessage("User must be at least 18 years old");

                    // Lawyer-specific (Enrollment number)
                    RuleFor(x => x.Request.IndividualInfoDto!.EnrollmentNumber)
                        .NotEmpty()
                        .WithMessage("Enrollment number is required");
                });
            });

            /* ---------------- CORPORATE ---------------- */

            When(x => x.Request.UserType == RegisterType.Corporate, () =>
            {
                RuleFor(x => x.Request.CompanyInfoDto)
                    .NotNull()
                    .WithMessage("Company details are required");

                When(x => x.Request.CompanyInfoDto != null, () =>
                {
                    RuleFor(x => x.Request.CompanyInfoDto!.CompanyName)
                        .NotEmpty()
                        .WithMessage("Company name is required");

                    RuleFor(x => x.Request.CompanyInfoDto!.RegistrationNumber)
                        .NotEmpty()
                        .WithMessage("Company registration number is required");
                });
            });
        }

        private bool BeAtLeast18YearsOld(DateTime dateOfBirth)
        {


            var today = DateTime.UtcNow.Date;
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > today.AddYears(-age))
                age--;

            return age >= 18;
        }
    }

}
