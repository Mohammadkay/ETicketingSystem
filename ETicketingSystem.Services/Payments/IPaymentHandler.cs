using ETicketingSystem.Shared.Model.DTOs;
using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Services.Payments;

public interface IPaymentHandler
{
    PaymentMethodEnum Method { get; }
    Task<PaymentResultDto> ProcessAsync(CancellationToken cancellationToken);
}
