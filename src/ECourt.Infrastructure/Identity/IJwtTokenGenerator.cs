using ECourt.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Identity
{
    public interface IJwtTokenGenerator
    {
        Task<TokenResponse> GenerateTokenAsync(ApplicationUser user);
    }
}
