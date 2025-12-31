using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Entities;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Repositories;
using FluentValidation;
using MediatR;
namespace ECourt.Application.Features.MasterValues.Commands
{
    public class CreateMasterValueCommandHandler : IRequestHandler<CreateMasterValueCommand, Result<MasterValueDto>>
    {
        private readonly IMasterValueRepository _repository;
        private readonly IValidator<CreateMasterValueCommand> _validator;

        public CreateMasterValueCommandHandler(
            IMasterValueRepository repository,
            IValidator<CreateMasterValueCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<Result<MasterValueDto>> Handle(
            CreateMasterValueCommand request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return Result<MasterValueDto>.ValidationFailure(errors);
            }

            try
            {
                var masterValue = MasterValue.Create(
                    request.AttributeDefinitionId,
                    request.Value,
                    request.DisplayText,
                    request.Description,
                    request.DisplayOrder,
                    request.IsDefault);

                await _repository.AddAsync(masterValue, cancellationToken);

                var dto = new MasterValueDto
                {
                    Id = masterValue.Id,
                    AttributeDefinitionId = masterValue.AttributeDefinitionId,
                    Value = masterValue.Value,
                    DisplayText = masterValue.DisplayText,
                    Description = masterValue.Description,
                    DisplayOrder = masterValue.DisplayOrder,
                    IsActive = masterValue.IsActive,
                    IsDefault = masterValue.IsDefault
                };

                return Result<MasterValueDto>.Success(dto);
            }
            catch (DomainException ex)
            {
                return Result<MasterValueDto>.Failure(ex.Message);
            }
        }
    }
}
