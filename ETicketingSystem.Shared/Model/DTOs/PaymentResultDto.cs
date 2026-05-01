namespace ETicketingSystem.Shared.Model.DTOs;

public class PaymentResultDto
{
    public bool IsSuccess { get; set; }
    public string Reference { get; set; } = string.Empty;
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}
