using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMatch.Orders
{
    public class LimitOrder : Order
    {
        public decimal Price { get; }

        public LimitOrder(
            int id,
            OrderSide side,
            string orderName,
            decimal quantity,
            decimal price)
            : base(id, side, orderName, quantity)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be positive.");

            Price = price;
        }
    }
}
