using Microsoft.EntityFrameworkCore;
namespace ETicketingSystem.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    [Precision(18, 2)]
    public decimal Price { get; set; }
    public int QuotaTotal { get; set; }
    public int QuotaRemaining { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public uint Xmin { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
