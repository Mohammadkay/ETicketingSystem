using ETicketingSystem.Domain.Entities;
using ETicketingSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ETicketingSystem.Repository.Implementation;

public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
{
    public TicketRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public Task<List<Ticket>> GetActiveTicketsAsync(CancellationToken cancellationToken = default)
    {
        return DbSet
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Price)
            .ToListAsync(cancellationToken);
    }

    public Task<Ticket?> GetActiveTicketByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(x => x.Id == id && x.IsActive, cancellationToken);
    }
}
