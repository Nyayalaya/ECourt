using ECourt.Application.Features.MasterValues.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECourt.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class MasterValuesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MasterValuesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Create a new master value for an attribute definition
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateMasterValueCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.ValidationErrors.Any())
                    return BadRequest(new { errors = result.ValidationErrors, success = false });

                return BadRequest(new { error = result.Message, success = false });
            }

            return CreatedAtAction(
                "GetById",
                "MasterTypes",
                new { id = result.Data.AttributeDefinitionId },
                new { data = result.Data, success = true });
        }
    }
}
