using ECourt.Application.Common;
using ECourt.Application.DTOs.Auth;
using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.Auth
{
    public record RegisterCommand:ICommand<Result<AuthResponseDto>>
    {
        public RegisterRequestDto Request { get; set; }
    }
}
