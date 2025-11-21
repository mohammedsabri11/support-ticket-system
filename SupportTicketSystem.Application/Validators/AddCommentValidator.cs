using FluentValidation;
using SupportTicketSystem.Application.Commands.AddComment;

namespace SupportTicketSystem.Application.Validators;

/// <summary>
/// Validator for AddCommentCommand
/// </summary>
public class AddCommentValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required")
            .MinimumLength(1).WithMessage("Message must be at least 1 character")
            .MaximumLength(2000).WithMessage("Message must not exceed 2000 characters");

        RuleFor(x => x.TicketId)
            .NotEmpty().WithMessage("TicketId is required")
            .NotEqual(Guid.Empty).WithMessage("TicketId cannot be empty Guid");

        RuleFor(x => x.CreatedBy)
            .NotEmpty().WithMessage("CreatedBy is required")
            .NotEqual(Guid.Empty).WithMessage("CreatedBy cannot be empty Guid");
    }
}

