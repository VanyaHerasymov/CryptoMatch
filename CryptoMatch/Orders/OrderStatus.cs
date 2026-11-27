using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMatch.Orders
{
    public enum OrderStatus
    {
        Active,
        PartiallyFilled,
        Filled,
        Canceled
    }
}
