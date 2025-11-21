using MediatR;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Interfaces;
using SupportTicketSystem.Domain.ValueObjects;
using SupportTicketSystem.Shared.Exceptions;

namespace SupportTicketSystem.Application.Commands.AddComment;

/// <summary>
/// Handler for AddCommentCommand
/// </summary>
public class AddCommentHandler : IRequestHandler<AddCommentCommand, Unit>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddCommentHandler(ITicketRepository ticketRepository, IUnitOfWork unitOfWork)
    {
        _ticketRepository = ticketRepository ?? throw new ArgumentNullException(nameof(ticketRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Unit> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var ticketId = TicketId.Create(request.TicketId);
            var createdBy = UserId.Create(request.CreatedBy);

            // Load aggregate
            var ticketAggregate = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken);

            if (ticketAggregate == null)
            {
                throw new NotFoundException($"Ticket with ID {request.TicketId} was not found.");
            }

            // Add comment using domain method (this raises domain event)
            ticketAggregate.AddComment(request.Message, createdBy);

            // Update aggregate
            await _ticketRepository.UpdateAsync(ticketAggregate, cancellationToken);

            // Commit changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (ArgumentException ex)
        {
            throw new DomainException($"Invalid input: {ex.Message}", ex);
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Error in AddCommentHandler: {ex.Message}", ex);
        }
    }
}

