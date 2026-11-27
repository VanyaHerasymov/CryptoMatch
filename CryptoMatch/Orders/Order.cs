namespace CryptoMatch.Orders
{
    public class Order
    {
        public int Id { get; }
        public OrderSide Side { get; }
        public string OrderName { get; } = string.Empty;
        public decimal Quantity { get; }
        public decimal RemainQuantity { get; protected set; }
        public OrderStatus Status { get; protected set; }

        protected Order(
            int id,
            OrderSide side,
            string orderName,
            decimal quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be positive");
            }

            Id = id;
            Side = side;
            OrderName = orderName;
            Quantity = quantity;
            RemainQuantity = quantity;
            Status = OrderStatus.Active;
        }

        public bool IsFilled()
        {
            return RemainQuantity == 0;
        }

        public void Fill(decimal quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException(
                    "Fill quantity must be positive");
            }

            if (quantity > RemainQuantity)
            {
                throw new InvalidOperationException(
                    "Cannot fill more than remaining quantity");
            }

            RemainQuantity -= quantity;

            if (RemainQuantity == 0)
            {
                Status = OrderStatus.Filled;
            }
            else
            {
                Status = OrderStatus.PartiallyFilled;
            }
        }
    }
}