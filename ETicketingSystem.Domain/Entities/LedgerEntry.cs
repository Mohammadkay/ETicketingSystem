using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Domain.Entities;

public class LedgerEntry
{
    public Guid Id { get; set; }
    public Guid TransactionId { get; set; }
    public LedgerEntryTypeEnum EntryType { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime EntryTimestamp { get; set; } = DateTime.UtcNow;

    public Transaction Transaction { get; set; } = null!;
}
