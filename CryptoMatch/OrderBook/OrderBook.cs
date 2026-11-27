using System;
using System.Collections.Generic;
using System.Linq;
using CryptoMatch.Orders;

namespace CryptoMatch.OrderBookSystem
{
    public class OrderBook
    {
        public SortedDictionary<decimal, PriceLevel> Bids { get; }

        public SortedDictionary<decimal, PriceLevel> Asks { get; }

        public OrderBook()
        {
            // Bids: сортировка по убыванию цены
            Bids = new SortedDictionary<decimal, PriceLevel>(
                Comparer<decimal>.Create((y, x) => y.CompareTo(x))
            );

            // Asks: сортировка по возрастанию цены
            Asks = new SortedDictionary<decimal, PriceLevel>();
        }

        // Добавление лимитной заявки в стакан
        public void AddOrder(LimitOrder order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.Side == OrderSide.Sell)
            {
                if (!Asks.ContainsKey(order.Price))
                {
                    Asks.Add(order.Price, new PriceLevel(order.Price));
                }

                Asks[order.Price].AddToOrder(order);
            }
            else
            {
                if (!Bids.ContainsKey(order.Price))
                {
                    Bids.Add(order.Price, new PriceLevel(order.Price));
                }

                Bids[order.Price].AddToOrder(order);
            }
        }

        // Получение лучшей цены покупки
        public bool TryGetBestBid(out decimal price)
        {
            if (Bids.Count == 0)
            {
                price = 0;
                return false;
            }

            price = Bids.Keys.First();
            return true;
        }

        // Получение лучшей цены продажи
        public bool TryGetBestAsk(out decimal price)
        {
            if (Asks.Count == 0)
            {
                price = 0;
                return false;
            }

            price = Asks.Keys.First();
            return true;
        }

        // Получение лучшего Bid
        public decimal GetBestBid()
        {
            if (!TryGetBestBid(out decimal price))
            {
                throw new InvalidOperationException(
                    "No buy orders available"
                );
            }

            return price;
        }

        // Получение лучшего Ask
        public decimal GetBestAsk()
        {
            if (!TryGetBestAsk(out decimal price))
            {
                throw new InvalidOperationException(
                    "No sell orders available"
                );
            }

            return price;
        }

        // Получение первой заявки на лучшем уровне Bid
        public LimitOrder GetBestBidOrder()
        {
            return Bids[GetBestBid()].PeekFirstOrder();
        }

        // Получение первой заявки на лучшем уровне Ask
        public LimitOrder GetBestAskOrder()
        {
            return Asks[GetBestAsk()].PeekFirstOrder();
        }

        // Проверка возможности исполнения Buy
        public bool CanMatchBuy(LimitOrder order)
        {
            if (!TryGetBestAsk(out decimal ask))
                return false;

            return ask <= order.Price;
        }

        // Проверка возможности исполнения Sell
        public bool CanMatchSell(LimitOrder order)
        {
            if (!TryGetBestBid(out decimal bid))
                return false;

            return bid >= order.Price;
        }

        // Удаление полностью исполненной заявки
        public void DeleteOrder(LimitOrder order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            SortedDictionary<decimal, PriceLevel> book;

            if (order.Side == OrderSide.Buy)
            {
                book = Bids;
            }
            else
            {
                book = Asks;
            }

            if (!book.TryGetValue(order.Price, out PriceLevel priceLevel))
            {
                throw new InvalidOperationException(
                    "Price level not found"
                );
            }

            if (priceLevel.IsEmpty())
            {
                throw new InvalidOperationException(
                    "Price level is empty"
                );
            }

            // Проверяем, что удаляем именно первую заявку
            if (!ReferenceEquals(priceLevel.PeekFirstOrder(), order))
            {
                throw new InvalidOperationException(
                    "Order is not the first order in the queue"
                );
            }

            // Удаляем заявку из очереди
            priceLevel.RemoveFirstOrder();

            // Если очередь пуста, удаляем ценовой уровень
            if (priceLevel.IsEmpty())
            {
                book.Remove(order.Price);
            }
        }
    }
}