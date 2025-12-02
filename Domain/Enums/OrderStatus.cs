using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.Enums
{
    public enum OrderStatus
    {
        Draft = 1,

        Confirmed = 2,

        Paid = 3,

        Completed = 4,

        Cancelled = 5,

        OnHold = 6
    }
}
