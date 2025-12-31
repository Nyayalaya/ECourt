using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Repositories;
using MediatR;


namespace ECourt.Application.Features.MasterTypes.Queries
{
    public class GetMasterTypeByIdQueryHandler : IRequestHandler<GetMasterTypeByIdQuery, Result<MasterTypeDetailDto>>
    {
        private readonly IMasterTypeRepository _repository;

        public GetMasterTypeByIdQueryHandler(IMasterTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<MasterTypeDetailDto>> Handle(
            GetMasterTypeByIdQuery request,
            CancellationToken cancellationToken)
        {
            var masterType = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (masterType == null)
                return Result<MasterTypeDetailDto>.Failure($"Master type with id {request.Id} not found");

            var dto = new MasterTypeDetailDto
            {
                Id = masterType.Id,
                Code = masterType.Code.Value,
                Name = masterType.Name,
                Description = masterType.Description,
                Category = masterType.Category,
                IsActive = masterType.IsActive,
                DisplayOrder = masterType.DisplayOrder,
                AttributeDefinitions = masterType.AttributeDefinitions.Select(a => new MasterAttributeDefinitionDto
                {
                    Id = a.Id,
                    MasterTypeId = a.MasterTypeId,
                    AttributeKey = a.AttributeKey,
                    AttributeName = a.AttributeName.Value,
                    DataType = a.DataType,
                    InputType = a.InputType,
                    IsRequired = a.IsRequired,
                    IsUnique = a.IsUnique,
                    DefaultValue = a.DefaultValue,
                    PlaceholderText = a.PlaceholderText,
                    HelpText = a.HelpText,
                    DisplayOrder = a.DisplayOrder,
                    IsActive = a.IsActive,
                    ValidationRules = a.ValidationRules.Select(v => new ValidationRuleDto
                    {
                        RuleType = v.RuleType,
                        RuleValue = v.RuleValue,
                        ErrorMessage = v.ErrorMessage
                    }).ToList(),
                    MasterValues = a.MasterValues.Select(m => new MasterValueDto
                    {
                        Id = m.Id,
                        AttributeDefinitionId = m.AttributeDefinitionId,
                        Value = m.Value,
                        DisplayText = m.DisplayText,
                        Description = m.Description,
                        DisplayOrder = m.DisplayOrder,
                        IsActive = m.IsActive,
                        IsDefault = m.IsDefault
                    }).ToList()
                }).ToList()
            };

            return Result<MasterTypeDetailDto>.Success(dto);
        }
    }
}
