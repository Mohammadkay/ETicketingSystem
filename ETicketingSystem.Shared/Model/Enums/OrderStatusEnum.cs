using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicketingSystem.Shared.Model.Enums
{
    public enum OrderStatusEnum
    {
        PendingPayment = 0,
        Paid = 1,
        Failed = 2,
        Cancelled = 3,
        Expired = 4
    }
}
