using ETicketingSystem.Domain.Entities;
using ETicketingSystem.Repository.Interfaces;

namespace ETicketingSystem.Repository.Implementation;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
