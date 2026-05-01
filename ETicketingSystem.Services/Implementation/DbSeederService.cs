using ETicketingSystem.Domain.Entities;
using ETicketingSystem.Repository.Implementation;
using ETicketingSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ETicketingSystem.Services.Implementation;

public class DbSeederService : IDbSeederService
{
    private readonly AppDbContext _dbContext;

    public DbSeederService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        if (await _dbContext.Tickets.AnyAsync(cancellationToken))
        {
            return;
        }

        var tickets = new[]
        {
            new Ticket
            {
                Id = Guid.NewGuid(),
                Code = "GOLD",
                Name = "Gold Ticket",
                Price = 100m,
                QuotaTotal = 100,
                QuotaRemaining = 100,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            new Ticket
            {
                Id = Guid.NewGuid(),
                Code = "PREMIUM",
                Name = "Premium Ticket",
                Price = 200m,
                QuotaTotal = 100,
                QuotaRemaining = 100,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            new Ticket
            {
                Id = Guid.NewGuid(),
                Code = "VIP",
                Name = "VIP Ticket",
                Price = 500m,
                QuotaTotal = 100,
                QuotaRemaining = 100,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        };

        _dbContext.Tickets.AddRange(tickets);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
