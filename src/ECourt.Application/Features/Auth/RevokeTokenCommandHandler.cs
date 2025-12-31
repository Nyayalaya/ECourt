using ECourt.Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.Auth
{
    public class RevokeTokenCommandHandler
    : IRequestHandler<RevokeTokenCommand, Result<bool>>
    {
        private readonly IIdentityService _identityService;

        public RevokeTokenCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<bool>> Handle(
            RevokeTokenCommand request,
            CancellationToken cancellationToken)
        {
            return await _identityService.RevokeTokenAsync(request.RefreshToken);
        }
    }
}
