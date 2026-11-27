using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoMatch.Matching
{
    public class Trade
    {
        public int Id { get; }
        public int BuyOrderId { get; }
        public int SellOrderId { get; }
        public decimal Price { get; }
        public decimal Quantity { get; }
        public DateTime Timestamp { get; }

        public Trade(
            int id,
            int buyOrderId,
            int sellOrderId,
            decimal price,
            decimal quantity)
        {
            Id = id;
            BuyOrderId = buyOrderId;
            SellOrderId = sellOrderId;
            Price = price;
            Quantity = quantity;
            Timestamp = DateTime.UtcNow;
        }

    }
}
