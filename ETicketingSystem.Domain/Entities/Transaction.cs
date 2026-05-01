using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; }
    public TransactionStatusEnum Status { get; set; } = TransactionStatusEnum.Pending;
    public string? GatewayReference { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public Order Order { get; set; } = null!;
    public ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
}




