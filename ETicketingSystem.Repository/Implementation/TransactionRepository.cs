using ETicketingSystem.Domain.Entities;
using ETicketingSystem.Repository.Interfaces;

namespace ETicketingSystem.Repository.Implementation;

public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
