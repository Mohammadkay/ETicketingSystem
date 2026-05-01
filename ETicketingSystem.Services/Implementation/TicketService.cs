using ETicketingSystem.Repository.Interfaces;
using ETicketingSystem.Services.Interfaces;
using ETicketingSystem.Shared.Model.DTOs;

namespace ETicketingSystem.Services.Implementation;

public class TicketService : ITicketService
{
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TicketDto>> GetAvailableTicketsAsync(CancellationToken cancellationToken = default)
    {
        var tickets = await _unitOfWork.Tickets.GetActiveTicketsAsync(cancellationToken);

        return tickets
            .Select(x => new TicketDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Price = x.Price,
                QuotaRemaining = x.QuotaRemaining
            })
            .ToList();
    }
}
