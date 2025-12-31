using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterValues.Commands
{
    public class CreateMasterValueCommandValidator : AbstractValidator<CreateMasterValueCommand>
    {
        public CreateMasterValueCommandValidator()
        {
            RuleFor(x => x.AttributeDefinitionId).NotEmpty();
            RuleFor(x => x.Value).NotEmpty().MaximumLength(500);
            RuleFor(x => x.DisplayText).NotEmpty().MaximumLength(200);
            RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
        }
    }
}
