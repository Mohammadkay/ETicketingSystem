using ETicketingSystem.Domain.Entities;

namespace ETicketingSystem.Repository.Interfaces;

public interface ITicketRepository : IGenericRepository<Ticket>
{
    Task<List<Ticket>> GetActiveTicketsAsync(CancellationToken cancellationToken = default);

    Task<Ticket?> GetActiveTicketByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
