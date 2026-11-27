using System;
using System.Collections.Generic;
using CryptoMatch.Orders;
using CryptoMatch.OrderBookSystem;

namespace CryptoMatch.Matching
{
    public class MatchingEngine
    {
        private readonly OrderBook orderBook;

        // История всех совершённых сделок
        private readonly List<Trade> trades = new List<Trade>();

        public IReadOnlyList<Trade> Trades => trades.AsReadOnly();

        public MatchingEngine(OrderBook orderBook)
        {
            if (orderBook == null)
                throw new ArgumentNullException(nameof(orderBook));

            this.orderBook = orderBook;
        }

        // Главный метод обработки лимитного ордера
        public void ProcessLimitOrder(LimitOrder order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            switch (order.Side)
            {
                case OrderSide.Buy:
                    ProcessBuyOrder(order);
                    break;

                case OrderSide.Sell:
                    ProcessSellOrder(order);
                    break;

                default:
                    throw new ArgumentException("Invalid order side");
            }
        }

        // Обработка ордера на покупку
        private void ProcessBuyOrder(LimitOrder buyOrder)
        {
            while (buyOrder.RemainQuantity > 0 &&
                   orderBook.CanMatchBuy(buyOrder))
            {
                LimitOrder sellOrder = orderBook.GetBestAskOrder();

                decimal tradeQuantity = Math.Min(
                    buyOrder.RemainQuantity,
                    sellOrder.RemainQuantity
                );

                // Исполнение обоих ордеров
                buyOrder.Fill(tradeQuantity);
                sellOrder.Fill(tradeQuantity);

                // Создание сделки по цене продавца
                Trade trade = new Trade(
                    trades.Count + 1,
                    buyOrder.Id,
                    sellOrder.Id,
                    sellOrder.Price,
                    tradeQuantity
                );

                trades.Add(trade);

                // Удаление полностью исполненного Sell
                if (sellOrder.IsFilled())
                {
                    orderBook.DeleteOrder(sellOrder);
                }
            }

            // Если Buy исполнен не полностью,
            // добавляем его остаток в книгу заявок
            if (buyOrder.RemainQuantity > 0)
            {
                orderBook.AddOrder(buyOrder);
            }
        }

        // Обработка ордера на продажу
        private void ProcessSellOrder(LimitOrder sellOrder)
        {
            while (sellOrder.RemainQuantity > 0 &&
                   orderBook.CanMatchSell(sellOrder))
            {
                LimitOrder buyOrder = orderBook.GetBestBidOrder();

                decimal tradeQuantity = Math.Min(
                    sellOrder.RemainQuantity,
                    buyOrder.RemainQuantity
                );

                // Исполнение обоих ордеров
                sellOrder.Fill(tradeQuantity);
                buyOrder.Fill(tradeQuantity);

                // Создание сделки по цене покупателя
                Trade trade = new Trade(
                    trades.Count + 1,
                    buyOrder.Id,
                    sellOrder.Id,
                    buyOrder.Price,
                    tradeQuantity
                );

                trades.Add(trade);

                // Удаление полностью исполненного Buy
                if (buyOrder.IsFilled())
                {
                    orderBook.DeleteOrder(buyOrder);
                }
            }

            // Если Sell исполнен не полностью,
            // добавляем его остаток в книгу заявок
            if (sellOrder.RemainQuantity > 0)
            {
                orderBook.AddOrder(sellOrder);
            }
        }
    }
}