using ETicketingSystem.Repository;
using ETicketingSystem.Services.Implementation;
using ETicketingSystem.Services.Interfaces;
using ETicketingSystem.Services.Payments;
using Microsoft.Extensions.DependencyInjection;

namespace ETicketingSystem.Services;

public static class ServicesServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, string connectionString)
    {
        services.AddRepositoryLayer(connectionString);

        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<IDbSeederService, DbSeederService>();

        services.AddScoped<PaymentHandlerResolver>();
        services.AddScoped<IPaymentHandler, CreditCardPaymentHandler>();
        services.AddScoped<IPaymentHandler, QrPaymentHandler>();

        return services;
    }
}
