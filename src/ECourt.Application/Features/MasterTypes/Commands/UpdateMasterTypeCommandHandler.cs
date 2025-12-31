using ECourt.Application.Common;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public class UpdateMasterTypeCommandHandler : IRequestHandler<UpdateMasterTypeCommand, Result<Guid>>
    {
        private readonly IMasterTypeRepository _repository;
        private readonly IValidator<UpdateMasterTypeCommand> _validator;

        public UpdateMasterTypeCommandHandler(
            IMasterTypeRepository repository,
            IValidator<UpdateMasterTypeCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<Result<Guid>> Handle(
            UpdateMasterTypeCommand request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return Result<Guid>.ValidationFailure(errors);
            }

            try
            {
                var masterType = await _repository.GetByIdAsync(request.Id, cancellationToken);
                if (masterType == null)
                    return Result<Guid>.Failure($"Master type with id {request.Id} not found");

                masterType.Update(request.Name, request.Description, request.DisplayOrder);
                await _repository.UpdateAsync(masterType, cancellationToken);

                return Result<Guid>.Success(masterType.Id);
            }
            catch (DomainException ex)
            {
                return Result<Guid>.Failure(ex.Message);
            }
        }
    }
}
