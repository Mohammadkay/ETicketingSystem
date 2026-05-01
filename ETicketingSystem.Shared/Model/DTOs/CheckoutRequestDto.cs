using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Shared.Model.DTOs;

public class CheckoutRequestDto
{
    public Guid TicketId { get; set; }
    public int Quantity { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; }
}
