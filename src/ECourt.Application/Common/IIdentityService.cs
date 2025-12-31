using ECourt.Application.DTOs.Auth;


namespace ECourt.Application.Common
{
    public interface IIdentityService
    {
        Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);
        Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request);
        Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
        Task<Result<bool>> RevokeTokenAsync(string refreshToken);
        Task<Result<bool>> ConfirmEmailAsync(Guid userId, string token);
        Task<Result<bool>> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
        Task<bool> UserExistsAsync(string email);
    }
}
