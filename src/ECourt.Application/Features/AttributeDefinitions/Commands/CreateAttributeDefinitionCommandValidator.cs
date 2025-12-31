using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.AttributeDefinitions.Commands
{
    public class CreateAttributeDefinitionCommandValidator : AbstractValidator<CreateAttributeDefinitionCommand>
    {
        public CreateAttributeDefinitionCommandValidator()
        {
            RuleFor(x => x.MasterTypeId).NotEmpty();
            RuleFor(x => x.AttributeKey).NotEmpty().MaximumLength(100);
            RuleFor(x => x.AttributeName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DataType).IsInEnum();
            RuleFor(x => x.InputType).IsInEnum();
            RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
        }
    }
}
