using ECourt.Application.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
namespace ECourt.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                return Guid.TryParse(value, out var id)
                    ? id
                    : null;
            }
        }

        public Guid? UserProfileId =>
            Guid.TryParse(
                _httpContextAccessor.HttpContext?.User?
                    .FindFirstValue("userProfileId"),
                out var id)
                ? id
                : null;

        public Guid? TenantId =>
            Guid.TryParse(
                _httpContextAccessor.HttpContext?.User?
                    .FindFirstValue("tenantId"),
                out var id)
                ? id
                : null;

        public bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    }
}
