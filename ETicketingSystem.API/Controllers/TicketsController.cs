using ETicketingSystem.Services.Interfaces;
using ETicketingSystem.Shared.Model.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ETicketingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> GetAvailableTickets(CancellationToken cancellationToken)
    {
        var tickets = await _ticketService.GetAvailableTicketsAsync(cancellationToken);
        return Ok(tickets);
    }
}
