namespace ETicketingSystem.Shared.Model.DTOs;

public class CheckoutResponseDto
{
    public Guid OrderId { get; set; }
    public Guid TransactionId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string PaymentReference { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime Timestamp { get; set; }
}
