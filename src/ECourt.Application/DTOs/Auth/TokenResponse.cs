using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs.Auth
{
    public record TokenResponse(string Token, DateTime ExpiresAt);
}
