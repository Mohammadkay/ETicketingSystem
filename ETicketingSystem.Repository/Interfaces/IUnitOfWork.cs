using System.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ETicketingSystem.Repository.Interfaces;

public interface IUnitOfWork
{
    ITicketRepository Tickets { get; }
    IOrderRepository Orders { get; }
    ITransactionRepository Transactions { get; }
    ILedgerEntryRepository LedgerEntries { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.Serializable);

    void ClearChangeTracker();
}
