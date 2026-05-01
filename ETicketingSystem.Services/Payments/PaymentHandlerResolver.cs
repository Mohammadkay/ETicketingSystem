using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Services.Payments;

public class PaymentHandlerResolver
{
    private readonly Dictionary<PaymentMethodEnum, IPaymentHandler> _handlers;

    public PaymentHandlerResolver(IEnumerable<IPaymentHandler> handlers)
    {
        _handlers = handlers.ToDictionary(x => x.Method, x => x);
    }

    public IPaymentHandler Resolve(PaymentMethodEnum method)
    {
        if (_handlers.TryGetValue(method, out var handler))
        {
            return handler;
        }

        throw new InvalidOperationException($"No payment handler is registered for method '{method}'.");
    }
}
