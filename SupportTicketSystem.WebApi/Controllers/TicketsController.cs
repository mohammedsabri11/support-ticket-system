using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Application.Commands;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Application.Queries;

namespace SupportTicketSystem.WebApi.Controllers;

/// <summary>
/// Tickets controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get ticket by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetTicketById(Guid id)
    {
        var query = new GetTicketByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Create a new ticket
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TicketDto>> CreateTicket([FromBody] CreateTicketCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetTicketById), new { id = result.Id }, result);
    }
}

