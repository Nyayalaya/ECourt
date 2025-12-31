using ECourt.Application.Common;
using ECourt.Application.DTOs;
using ECourt.Domain.Entities;
using ECourt.Domain.Exceptions;
using ECourt.Domain.Repositories;
using ECourt.Domain.ValueObjects;
using FluentValidation;
using MediatR;


namespace ECourt.Application.Features.AttributeDefinitions.Commands
{
    public class CreateAttributeDefinitionCommandHandler
        : IRequestHandler<CreateAttributeDefinitionCommand, Result<MasterAttributeDefinitionDto>>
    {
        private readonly IMasterAttributeDefinitionRepository _repository;
        private readonly IValidator<CreateAttributeDefinitionCommand> _validator;

        public CreateAttributeDefinitionCommandHandler(
            IMasterAttributeDefinitionRepository repository,
            IValidator<CreateAttributeDefinitionCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<Result<MasterAttributeDefinitionDto>> Handle(
            CreateAttributeDefinitionCommand request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return Result<MasterAttributeDefinitionDto>.ValidationFailure(errors);
            }

            try
            {
                var definition = MasterAttributeDefinition.Create(
                    request.MasterTypeId,
                    request.AttributeKey,
                    request.AttributeName,
                    request.DataType,
                    request.InputType,
                    request.IsRequired,
                    request.IsUnique,
                    request.DefaultValue,
                    request.PlaceholderText,
                    request.HelpText,
                    request.DisplayOrder);

                // Add validation rules
                if (request.ValidationRules != null)
                {
                    foreach (var rule in request.ValidationRules)
                    {
                        var validationRule = ValidationRule.Create(
                            rule.RuleType,
                            rule.RuleValue,
                            rule.ErrorMessage);
                        definition.AddValidationRule(validationRule);
                    }
                }

                await _repository.AddAsync(definition, cancellationToken);

                var dto = new MasterAttributeDefinitionDto
                {
                    Id = definition.Id,
                    MasterTypeId = definition.MasterTypeId,
                    AttributeKey = definition.AttributeKey,
                    AttributeName = definition.AttributeName.Value,
                    DataType = definition.DataType,
                    InputType = definition.InputType,
                    IsRequired = definition.IsRequired,
                    IsUnique = definition.IsUnique,
                    DefaultValue = definition.DefaultValue,
                    PlaceholderText = definition.PlaceholderText,
                    HelpText = definition.HelpText,
                    DisplayOrder = definition.DisplayOrder,
                    IsActive = definition.IsActive,
                    ValidationRules = definition.ValidationRules.Select(v => new ValidationRuleDto
                    {
                        RuleType = v.RuleType,
                        RuleValue = v.RuleValue,
                        ErrorMessage = v.ErrorMessage
                    }).ToList(),
                    MasterValues = new List<MasterValueDto>()
                };

                return Result<MasterAttributeDefinitionDto>.Success(dto);
            }
            catch (DomainException ex)
            {
                return Result<MasterAttributeDefinitionDto>.Failure(ex.Message);
            }
        }
    }
}
