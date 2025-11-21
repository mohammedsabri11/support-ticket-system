using FluentValidation;
using SupportTicketSystem.Application.Commands.CreateTicket;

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
            .MinimumLength(3).WithMessage("Title must be at least 3 characters")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("Priority is required")
            .Must(BeValidPriority).WithMessage("Priority must be one of: Low, Medium, High, Critical");

        RuleFor(x => x.CreatedBy)
            .NotEmpty().WithMessage("CreatedBy is required")
            .NotEqual(Guid.Empty).WithMessage("CreatedBy cannot be empty Guid");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .MaximumLength(50).WithMessage("Category must not exceed 50 characters");
    }

    private bool BeValidPriority(string priority)
    {
        var validPriorities = new[] { "Low", "Medium", "High", "Critical" };
        return validPriorities.Contains(priority, StringComparer.OrdinalIgnoreCase);
    }
}
