using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.Features.MasterTypes.Commands
{
    public class CreateMasterTypeCommandValidator : AbstractValidator<CreateMasterTypeCommand>
    {
        public CreateMasterTypeCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required")
                .MinimumLength(3).WithMessage("Code must be at least 3 characters")
                .MaximumLength(50).WithMessage("Code must not exceed 50 characters")
                .Matches("^[A-Z0-9_]+$").WithMessage("Code must contain only uppercase letters, numbers, and underscores");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Invalid category");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Display order must be non-negative");
        }
    }
}
