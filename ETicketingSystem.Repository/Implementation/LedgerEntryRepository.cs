using ETicketingSystem.Domain.Entities;
using ETicketingSystem.Repository.Interfaces;

namespace ETicketingSystem.Repository.Implementation;

public class LedgerEntryRepository : GenericRepository<LedgerEntry>, ILedgerEntryRepository
{
    public LedgerEntryRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
