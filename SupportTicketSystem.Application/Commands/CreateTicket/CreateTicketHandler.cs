using MediatR;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Interfaces;
using SupportTicketSystem.Domain.ValueObjects;
using SupportTicketSystem.Shared.Exceptions;

namespace SupportTicketSystem.Application.Commands.CreateTicket;

/// <summary>
/// Handler for CreateTicketCommand
/// </summary>
public class CreateTicketHandler : IRequestHandler<CreateTicketCommand, CreateTicketResponse>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketHandler(ITicketRepository ticketRepository, IUnitOfWork unitOfWork)
    {
        _ticketRepository = ticketRepository ?? throw new ArgumentNullException(nameof(ticketRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CreateTicketResponse> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Create value objects
            var title = Title.Create(request.Title);
            var description = Description.Create(request.Description);
            var priority = Priority.Create(request.Priority);
            var category = Category.Create(request.Category);
            var createdBy = UserId.Create(request.CreatedBy);

            // Create aggregate using domain factory
            var ticketAggregate = TicketAggregate.Create(
                title,
                description,
                priority,
                category,
                createdBy
            );

            // Save aggregate (repository will handle persistence)
            await _ticketRepository.AddAsync(ticketAggregate, cancellationToken);

            // Commit changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Return response
            return new CreateTicketResponse
            {
                TicketId = ticketAggregate.Ticket.Id.Value
            };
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
            throw new ApplicationException($"Error in CreateTicketHandler: {ex.Message}", ex);
        }
    }
}

