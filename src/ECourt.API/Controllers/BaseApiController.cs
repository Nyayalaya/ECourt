using ECourt.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECourt.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public abstract class BaseApiController : ControllerBase
    {
        private IMediator? _mediator;

        protected IMediator Mediator =>
            _mediator ??= HttpContext.RequestServices
                .GetRequiredService<IMediator>();

        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result == null)
                return NotFound();

            if (result.IsSuccess)
                return Ok(result);

            if (result.IsValidationFailure)
                return BadRequest(new
                {
                    success = false,
                    validationErrors = result.ValidationErrors
                });

            return BadRequest(new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }
    }
}
