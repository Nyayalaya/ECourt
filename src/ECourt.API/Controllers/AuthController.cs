using ECourt.Application.DTOs.Auth;
using ECourt.Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECourt.API.Controllers
{
    [AllowAnonymous]
    public class AuthController : BaseApiController
    {
        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var command = new RegisterCommand { Request = request };
            var result = await Mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    message = result.Message,
                    errors = result.Errors
                });
            }

            return Ok(new
            {
                message = result.Message,
                data = result.Data
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var loginCommand = new LoginCommand(request);
            var result = await Mediator.Send(loginCommand);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new { data = result.Data });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var command = new RefreshTokenCommand { RefreshToken = request.RefreshToken };
            var result = await Mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new { data = result.Data });
        }

        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenRequest request)
        {
            var command = new RevokeTokenCommand(request.RefreshToken);
            var result = await Mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new { message = result.Message });
        }
    }

    public record RefreshTokenRequest(string RefreshToken);
}


