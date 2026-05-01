using System.Data;
using ETicketingSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ETicketingSystem.Repository.Implementation;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;

    public UnitOfWork(
        AppDbContext dbContext,
        ITicketRepository tickets,
        IOrderRepository orders,
        ITransactionRepository transactions,
        ILedgerEntryRepository ledgerEntries)
    {
        _dbContext = dbContext;
        Tickets = tickets;
        Orders = orders;
        Transactions = transactions;
        LedgerEntries = ledgerEntries;
    }

    public ITicketRepository Tickets { get; }
    public IOrderRepository Orders { get; }
    public ITransactionRepository Transactions { get; }
    public ILedgerEntryRepository LedgerEntries { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.Serializable)
    {
        return _dbContext.Database.BeginTransactionAsync(isolationLevel);
    }

    public void ClearChangeTracker()
    {
        _dbContext.ChangeTracker.Clear();
    }
}
