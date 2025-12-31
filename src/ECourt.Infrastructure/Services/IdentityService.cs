using ECourt.Application.Common;
using ECourt.Application.DTOs.Auth;
using ECourt.Domain.Enums;
using ECourt.Infrastructure.DependencyInjection;
using ECourt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace ECourt.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ApplicationDbContext _context;
        public IdentityService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenGenerator jwtTokenGenerator, ApplicationDbContext _context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            this._context = _context;
        }

        public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
        {

            try
            {
                if (request.UserType != RegisterType.Lawyer && request.UserType != RegisterType.Corporate)
                {
                    return Result<AuthResponseDto>.Failure("Invalid user type");
                }

                var applicationUser = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = request.Email,
                    Email = request.Email,
                    RegisterType = request.UserType,
                    EmailConfirmed = false,
                    PhoneNumber = request.Contact,
                    PhoneNumberConfirmed = false
                };

                var result = await _userManager.CreateAsync(applicationUser, request.Password);

                if (!result.Succeeded)
                {
                    return Result<AuthResponseDto>.Failure("Registration failed",
                        result.Errors.Select(e => e.Description).ToList()
                    );
                }

                // Assign Public Role
                var roleName = ApplicationRoles.GetRoleName(request.UserType);
                await _userManager.AddToRoleAsync(applicationUser, roleName);

                // Generate JWT token
                var tokenResponse = await _jwtTokenGenerator.GenerateTokenAsync(applicationUser);
                var refreshToken = await CreateRefreshTokenAsync(applicationUser.Id);

                // Compute full name based on user type
                string fullName = string.Empty;
                string role = string.Empty;
                if (request.UserType == RegisterType.Lawyer)
                {
                    if (request.IndividualInfoDto == null)
                        return Result<AuthResponseDto>.Failure("Individual info is required");

                    fullName = $"{request.IndividualInfoDto.FirstName} {request.IndividualInfoDto.MiddleName} {request.IndividualInfoDto.LastName}".Trim();
                    role = "Lawyer";
                }
                else if (request.UserType == RegisterType.Corporate)
                {
                    if (request.CompanyInfoDto == null)
                        return Result<AuthResponseDto>.Failure("Company info is required");

                    fullName = request.CompanyInfoDto.CompanyName;
                    role = "Corporate";
                }

                var response = new AuthResponseDto
                {
                    UserId = applicationUser.Id,
                    Email = applicationUser.Email,
                    FullName = fullName,
                    Role = role,
                    Token = tokenResponse.Token,
                    RefreshToken = refreshToken,
                    ExpiresAt = tokenResponse.ExpiresAt,
                    IsProfileComplete = false
                };

                return Result<AuthResponseDto>.Success(response, "Registration successful");
            }
            catch (Exception ex)
            {
                return Result<AuthResponseDto>.Failure(
                    "An error occurred during registration",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request)
        {
            try
            {
                var user = await _userManager.Users
            .Include(u => u.Profile)
                .ThenInclude(p => p.IndividualProfile)
                    .ThenInclude(ip => ip.PersonalInfo)
            .Include(u => u.Profile)
                .ThenInclude(p => p.CorporateProfile)
                    .ThenInclude(cp => cp.CompanyInfo)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (user == null)
                    return Result<AuthResponseDto>.Failure("Invalid credentials");

                var result = await _signInManager.CheckPasswordSignInAsync(
                    user,
                    request.Password,
                    lockoutOnFailure: false
                );

                if (!result.Succeeded)
                    return Result<AuthResponseDto>.Failure("Invalid credentials");

                var tokenResponse = await _jwtTokenGenerator.GenerateTokenAsync(user);
                var refreshToken = await CreateRefreshTokenAsync(user.Id);

                // Determine full name based on user type
                string fullName = user.RegisterType switch
                {
                    RegisterType.Lawyer => user.Profile?.IndividualProfile?.PersonalInfo?.FullName ?? user.Email,
                    RegisterType.Corporate => user.Profile?.CorporateProfile?.CompanyInfo?.CompanyName ?? user.Email,
                    _ => user.Email
                };

                var role = user.RegisterType == RegisterType.Lawyer ? "Lawyer" : "Corporate";

                var response = new AuthResponseDto
                {
                    UserId = user.Id,
                    Email = user.Email,
                    FullName = fullName,
                    Token = tokenResponse.Token,
                    RefreshToken = refreshToken,
                    ExpiresAt = tokenResponse.ExpiresAt,
                    Role = role,
                    IsProfileComplete = user.Profile?.IsProfileComplete ?? false
                };

                return Result<AuthResponseDto>.Success(response, "Login successful");
            }
            catch (Exception ex)
            {
                return Result<AuthResponseDto>.Failure(
                    "An error occurred during login",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                    .ThenInclude(u => u.Profile)
                        .ThenInclude(p => p.IndividualProfile)
                            .ThenInclude(ip => ip.PersonalInfo)
                .Include(rt => rt.User)
                    .ThenInclude(u => u.Profile)
                        .ThenInclude(p => p.CorporateProfile)
                            .ThenInclude(cp => cp.CompanyInfo)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken == null || !storedToken.IsActive)
                return Result<AuthResponseDto>.Failure("Invalid or expired refresh token");

            // Revoke old token
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;

            // Generate new tokens
            var tokenResponse = await _jwtTokenGenerator.GenerateTokenAsync(storedToken.User);
            var newRefreshToken = await CreateRefreshTokenAsync(storedToken.UserId);

            storedToken.ReplacedByToken = newRefreshToken;
            await _context.SaveChangesAsync();

            // Determine full name based on user type
            string fullName = storedToken.User.RegisterType switch
            {
                RegisterType.Lawyer => storedToken.User.Profile?.IndividualProfile?.PersonalInfo?.FullName ?? storedToken.User.Email,
                RegisterType.Corporate => storedToken.User.Profile?.CorporateProfile?.CompanyInfo?.CompanyName ?? storedToken.User.Email,
                _ => storedToken.User.Email
            };

            var role = storedToken.User.RegisterType == RegisterType.Lawyer ? "Lawyer" : "Corporate";

            var response = new AuthResponseDto
            {
                UserId = storedToken.User.Id,
                Email = storedToken.User.Email,
                FullName = fullName,
                Role = role,
                Token = tokenResponse.Token,
                RefreshToken = newRefreshToken,
                ExpiresAt = tokenResponse.ExpiresAt,
                IsProfileComplete = storedToken.User.Profile?.IsProfileComplete ?? false
            };

            return Result<AuthResponseDto>.Success(response);
        }


        public async Task<Result<bool>> RevokeTokenAsync(string refreshToken)
        {
            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken == null)
            {
                return Result<bool>.Failure("Token not found");
            }

            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Result<bool>.Success(true, "Token revoked");
        }

        public async Task<Result<bool>> ConfirmEmailAsync(Guid userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return Result<bool>.Failure("User not found");
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            return result.Succeeded
                ? Result<bool>.Success(true, "Email confirmed")
                : Result<bool>.Failure("Email confirmation failed");
        }

        public async Task<Result<bool>> ChangePasswordAsync(
            Guid userId,
            string currentPassword,
            string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return Result<bool>.Failure("User not found");
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                currentPassword,
                newPassword
            );

            return result.Succeeded
                ? Result<bool>.Success(true, "Password changed")
                : Result<bool>.Failure("Password change failed",
                    result.Errors.Select(e => e.Description).ToList());
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) != null;
        }

        private async Task<string> CreateRefreshTokenAsync(Guid userId)
        {
            var refreshToken = new RefreshToken
            {
                UserId = userId,
                Token = Guid.NewGuid().ToString() + Guid.NewGuid().ToString(),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();

            return refreshToken.Token;
        }
    }
}
