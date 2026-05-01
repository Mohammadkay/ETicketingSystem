using ETicketingSystem.Shared.Model.DTOs;

namespace ETicketingSystem.Services.Interfaces;

public interface ITicketService
{
    Task<IReadOnlyList<TicketDto>> GetAvailableTicketsAsync(CancellationToken cancellationToken = default);
}
