using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public class UpdateMasterTypeCommandValidator : AbstractValidator<UpdateMasterTypeCommand>
    {
        public UpdateMasterTypeCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
        }
    }
}
