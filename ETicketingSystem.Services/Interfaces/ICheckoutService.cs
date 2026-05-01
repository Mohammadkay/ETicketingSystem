using ETicketingSystem.Shared.Model.DTOs;

namespace ETicketingSystem.Services.Interfaces;

public interface ICheckoutService
{
    Task<CheckoutResultDto> ProcessCheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken = default);
}
