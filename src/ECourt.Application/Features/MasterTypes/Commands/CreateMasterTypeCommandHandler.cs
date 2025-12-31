using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Entities;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public class CreateMasterTypeCommandHandler : IRequestHandler<CreateMasterTypeCommand, Result<Guid>>
    {
        private readonly IMasterTypeRepository _repository;
        private readonly IValidator<CreateMasterTypeCommand> _validator;

        public CreateMasterTypeCommandHandler(IMasterTypeRepository repository,IValidator<CreateMasterTypeCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<Result<Guid>> Handle( CreateMasterTypeCommand request, CancellationToken cancellationToken)
        {
            
            try
            {
                // Create entity
                var masterType = MasterType.Create(
                    request.Code,
                    request.Name,
                    request.Description,
                    request.Category,
                    request.DisplayOrder,
                    code => _repository.ExistsByCodeAsync(code, cancellationToken).Result);

                // Persist
                await _repository.AddAsync(masterType, cancellationToken);

                // Map to DTO
                var dto = new MasterTypeDto
                {
                    Id = masterType.Id,
                    Code = masterType.Code.Value,
                    Name = masterType.Name,
                    Description = masterType.Description,
                    Category = masterType.Category,
                    IsActive = masterType.IsActive,
                    DisplayOrder = masterType.DisplayOrder
                };

                return Result<Guid>.Success(masterType.Id);
            }
            catch (DomainException ex)
            {
                return Result<Guid>.Failure(ex.Message);
            }
        }
    }
}
