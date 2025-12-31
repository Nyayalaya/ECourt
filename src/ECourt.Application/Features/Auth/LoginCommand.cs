using ECourt.Application.Common;
using ECourt.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ECourt.Application.Features.Auth
{
    public record LoginCommand(LoginRequestDto Request):ICommand<Result<AuthResponseDto>>;
    
}
