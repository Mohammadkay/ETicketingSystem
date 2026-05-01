using ETicketingSystem.Shared.Model.DTOs;
using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Services.Payments;

public class QrPaymentHandler : IPaymentHandler
{
    public PaymentMethodEnum Method => PaymentMethodEnum.QR;

    public async Task<PaymentResultDto> ProcessAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(8), cancellationToken);

        return new PaymentResultDto
        {
            IsSuccess = true,
            Reference = $"QR-{Guid.NewGuid():N}",
            CompletedAt = DateTime.UtcNow
        };
    }
}
