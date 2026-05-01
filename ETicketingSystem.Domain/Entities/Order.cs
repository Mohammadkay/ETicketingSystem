using ETicketingSystem.Shared.Model.Enums;

namespace ETicketingSystem.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public string? OrderNumber { get; set; }
    public Guid TicketId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatusEnum Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}


