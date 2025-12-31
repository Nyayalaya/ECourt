using ECourt.Application.Common;
using ECourt.Application.DTOs.Auth;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.Auth
{
    public record RefreshTokenCommand : IRequest<Result<AuthResponseDto>>
    {
        public string RefreshToken { get; init; }
    }
}
