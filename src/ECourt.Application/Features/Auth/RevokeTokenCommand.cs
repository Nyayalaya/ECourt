using ECourt.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.Auth
{
    public record RevokeTokenCommand(string RefreshToken)
    : ICommand<Result<bool>>;
}
