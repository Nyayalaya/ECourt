using ECourt.Application.Common;
using ECourt.Application.DTOs.Auth;
using ECourt.Domain.Entities;
using ECourt.Domain.Enums;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Repositories;
using ECourt.Domain.ValueObjects;
using MediatR;


namespace ECourt.Application.Features.Auth
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
    {
        private readonly IIdentityService _identityService;
        private readonly IUserProfileRepository _userProfileRepository;

        public RegisterCommandHandler(
            IIdentityService identityService,
            IUserProfileRepository userProfileRepository)
        {
            _identityService = identityService;
            _userProfileRepository = userProfileRepository;
        }

        public async Task<Result<AuthResponseDto>> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            var request = command.Request;
            // 1️⃣ Check Email
            if (await _identityService.UserExistsAsync(request.Email))
                return Result<AuthResponseDto>.Failure("Email already registered");

            // 2️⃣ Create Identity User
            var identityResult = await _identityService.RegisterAsync(request);
            if (!identityResult.IsSuccess)
                return identityResult;

            try
            {
                UserProfile userProfile;
                Guid userId = identityResult.Data.UserId;

                // 3️⃣ ROLE BASED PROFILE CREATION
                if (request.UserType == RegisterType.Corporate)
                {
                    if (request.CompanyInfoDto is null)
                        throw new DomainValidationException("Company details are required");

                    var companyInfo = CompanyInfo.Create
                    (
                        request.CompanyInfoDto.CompanyName,
                        request.CompanyInfoDto.RegistrationNumber,
                        request.CompanyInfoDto.IncorporationDate,
                        request.CompanyInfoDto.GstNumber,
                        request.CompanyInfoDto.AutherizedPerson
                    );
                    var corporateProfile = new CorporateProfile(companyInfo);
                    userProfile = UserProfile.CreateCorporate(userId, corporateProfile);
                }
                else
                {
                    if (request.IndividualInfoDto is null)
                        throw new DomainValidationException("Individual details are required");

                    var individualDto = request.IndividualInfoDto;

                    var personalInfo = PersonalInfo.Create(
                        individualDto.FirstName,
                        individualDto.MiddleName,
                        individualDto.LastName,
                        individualDto.DateOfBirth,
                        individualDto.Gender,
                        "INDIAN",
                        individualDto.EnrollmentNumber
                    );

                    var individualProfile = new IndividualProfile(personalInfo);

                    // Lawyer / Clerk professional info
                    if (!string.IsNullOrWhiteSpace(individualDto.EnrollmentNumber))
                    {
                        var professionalInfo = ProfessionalInfo.Create(
                            individualDto.EnrollmentNumber,
                            string.Empty,
                            0
                        );

                        individualProfile.UpdateProfessionalInfo(professionalInfo);
                    }

                    userProfile = UserProfile.CreateIndividual(userId,individualProfile);
                }

                // 4️⃣ CONTACT INFO (COMMON)
                userProfile.AddContactInfo(
                    ContactInfo.Create(ContactType.Email, request.Email, true));

                userProfile.AddContactInfo(
                    ContactInfo.Create(ContactType.Mobile, request.Contact, true));

                // 5️⃣ SAVE AGGREGATE
                await _userProfileRepository.AddAsync(userProfile);

                // 6️⃣ RESPONSE
                identityResult.Data.IsProfileComplete = userProfile.IsProfileComplete;
                return identityResult;
            }
            catch (DomainValidationException ex)
            {
                // Rollback identity user if domain profile creation fails
                // Consider implementing a Unit of Work pattern for transactions
                return Result<AuthResponseDto>.Failure(
                    "Profile creation failed",
                    new List<string> { ex.Message }
                );
            }
        }
    }
}
