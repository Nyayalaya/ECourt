using ECourt.Application.Features.MasterTypes.Commands;
using ECourt.Application.Features.MasterTypes.Queries;
using Microsoft.AspNetCore.Mvc;

namespace ECourt.API.Controllers
{

    public class MasterTypesController : BaseApiController
    {
        /// <summary>
        /// Get all master types
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetAllMasterTypesQuery(),
                cancellationToken);

            return HandleResult(result);
        }

        /// <summary>
        /// Get master type by ID with all attribute definitions
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetMasterTypeByIdQuery { Id = id },
                cancellationToken);

            return HandleResult(result);
        }

        /// <summary>
        /// Create a new master type
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateMasterTypeCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);

            if (!result.IsSuccess)
                return HandleResult(result);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data },
                result);
        }

        /// <summary>
        /// Update an existing master type
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateMasterTypeCommand command,
            CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest(new
                {
                    success = false,
                    message = "ID mismatch"
                });

            var result = await Mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        /// <summary>
        /// Delete a master type (soft delete)
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new DeleteMasterTypeCommand { Id = id },
                cancellationToken);

            if (!result.IsSuccess)
                return HandleResult(result);

            return NoContent();
        }
    }
}

