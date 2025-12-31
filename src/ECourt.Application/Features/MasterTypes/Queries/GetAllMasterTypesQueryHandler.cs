using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Queries
{
    public class GetAllMasterTypesQueryHandler : IRequestHandler<GetAllMasterTypesQuery, Result<List<MasterTypeDto>>>
    {
        private readonly IMasterTypeRepository _repository;

        public GetAllMasterTypesQueryHandler(IMasterTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<List<MasterTypeDto>>> Handle(
            GetAllMasterTypesQuery request,
            CancellationToken cancellationToken)
        {
            var masterTypes = await _repository.GetAllAsync(cancellationToken);

            var dtos = masterTypes.Select(mt => new MasterTypeDto
            {
                Id = mt.Id,
                Code = mt.Code.Value,
                Name = mt.Name,
                Description = mt.Description,
                Category = mt.Category,
                IsActive = mt.IsActive,
                DisplayOrder = mt.DisplayOrder
               
            }).ToList();

            return Result<List<MasterTypeDto>>.Success(dtos);
        }
    }
}
