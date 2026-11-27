using System;
using System.Collections.Generic;
using CryptoMatch.Orders;

namespace CryptoMatch.OrderBookSystem
{
    public class PriceLevel
    {
        public decimal Price { get; }

        private Queue<LimitOrder> orders;

        public PriceLevel(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be positive");

            Price = price;
            orders = new Queue<LimitOrder>();
        }

        public void AddToOrder(LimitOrder order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            orders.Enqueue(order);
        }

        public LimitOrder PeekFirstOrder()
        {
            return orders.Peek();
        }

        public LimitOrder RemoveFirstOrder()
        {
            return orders.Dequeue();
        }

        public bool IsEmpty()
        {
            return orders.Count == 0;
        }

        public int Count()
        {
            return orders.Count;
        }

        public void Clear()
        {
            orders.Clear();
        }
    }
}