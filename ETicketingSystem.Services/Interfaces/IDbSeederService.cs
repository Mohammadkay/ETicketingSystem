namespace ETicketingSystem.Services.Interfaces;

public interface IDbSeederService
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
