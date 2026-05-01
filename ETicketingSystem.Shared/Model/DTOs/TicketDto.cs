namespace ETicketingSystem.Shared.Model.DTOs;

public class TicketDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuotaRemaining { get; set; }
}
