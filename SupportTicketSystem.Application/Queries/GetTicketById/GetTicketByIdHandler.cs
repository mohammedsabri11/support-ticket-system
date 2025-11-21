using AutoMapper;
using MediatR;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Domain.Interfaces;
using SupportTicketSystem.Domain.ValueObjects;
using SupportTicketSystem.Shared.Exceptions;

namespace SupportTicketSystem.Application.Queries.GetTicketById;

/// <summary>
/// Handler for GetTicketByIdQuery
/// </summary>
public class GetTicketByIdHandler : IRequestHandler<GetTicketByIdQuery, GetTicketByIdResponse?>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IMapper _mapper;

    public GetTicketByIdHandler(ITicketRepository ticketRepository, IMapper mapper)
    {
        _ticketRepository = ticketRepository ?? throw new ArgumentNullException(nameof(ticketRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<GetTicketByIdResponse?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var ticketId = TicketId.Create(request.TicketId);

            // Load aggregate
            var ticketAggregate = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken);

            if (ticketAggregate == null)
            {
                return null;
            }

            // Map to DTO
            var ticketDto = _mapper.Map<TicketDto>(ticketAggregate);

            return new GetTicketByIdResponse
            {
                Ticket = ticketDto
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
            throw new ApplicationException($"Error in GetTicketByIdHandler: {ex.Message}", ex);
        }
    }
}

