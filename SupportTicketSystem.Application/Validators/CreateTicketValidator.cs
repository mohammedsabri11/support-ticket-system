using FluentValidation;
using SupportTicketSystem.Application.Commands;

namespace SupportTicketSystem.Application.Validators;

/// <summary>
/// Validator for CreateTicketCommand
/// </summary>
public class CreateTicketValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("Priority is required");
    }
}

