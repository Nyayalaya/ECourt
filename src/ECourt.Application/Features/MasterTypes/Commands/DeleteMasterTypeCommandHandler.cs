using ECourt.Application.Common;
using ECourt.Domain.Repositories;
using ECourt.Domain.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public class DeleteMasterTypeCommandHandler : IRequestHandler<DeleteMasterTypeCommand, Result<Guid>>
    {
        private readonly IMasterTypeRepository _repository;
        private readonly IMasterTypeValidationService _validationService;

        public DeleteMasterTypeCommandHandler(
            IMasterTypeRepository repository,
            IMasterTypeValidationService validationService)
        {
            _repository = repository;
            _validationService = validationService;
        }

        public async Task<Result<Guid>> Handle(DeleteMasterTypeCommand request, CancellationToken cancellationToken)
        {
            var canDelete = await _validationService.CanDeleteMasterTypeAsync(request.Id, cancellationToken);
            if (!canDelete)
                return Result<Guid>.Failure("Cannot delete master type with active attribute definitions");

            await _repository.DeleteAsync(request.Id, cancellationToken);
            return Result<Guid>.Success(request.Id);
        }
    }
}
