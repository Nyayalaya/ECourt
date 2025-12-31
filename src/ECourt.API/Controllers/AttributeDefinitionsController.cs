using ECourt.Application.Features.AttributeDefinitions.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECourt.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class AttributeDefinitionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AttributeDefinitionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Create a new attribute definition for a master type
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateAttributeDefinitionCommand command,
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
                new { id = result.Data.MasterTypeId },
                new { data = result.Data, success = true });
        }
    }
}
