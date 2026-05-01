using ETicketingSystem.Shared.Model.DTOs;
using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Services.Payments;

public class CreditCardPaymentHandler : IPaymentHandler
{
    public PaymentMethodEnum Method => PaymentMethodEnum.CreditCard;

    public Task<PaymentResultDto> ProcessAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(
            new PaymentResultDto
            {
                IsSuccess = true,
                Reference = $"CC-{Guid.NewGuid():N}",
                CompletedAt = DateTime.UtcNow
            });
    }
}
