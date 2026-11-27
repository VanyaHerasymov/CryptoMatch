
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMatch.Orders
{
    public class MarketOrder : Order
    {

        public MarketOrder(int id, OrderSide side, string orderName, decimal quantity) : base(id, side, orderName, quantity)
        {
        }
    }
}
