using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Application.Commands.AddComment;
using SupportTicketSystem.Application.Commands.CreateTicket;
using SupportTicketSystem.Application.Queries.GetTicketById;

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
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    /// <summary>
    /// Get ticket by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetTicketByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetTicketByIdResponse>> GetTicketById(Guid id)
    {
        var query = new GetTicketByIdQuery { TicketId = id };
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Create a new ticket
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateTicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateTicketResponse>> CreateTicket([FromBody] CreateTicketCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(
            nameof(GetTicketById), 
            new { id = result.TicketId }, 
            result);
    }

    /// <summary>
    /// Add a comment to a ticket
    /// </summary>
    [HttpPost("{id}/comments")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddComment(Guid id, [FromBody] AddCommentCommand command)
    {
        command.TicketId = id;
        await _mediator.Send(command);
        return NoContent();
    }
}

