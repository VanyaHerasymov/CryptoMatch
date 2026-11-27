using System;
using CryptoMatch.Orders;
using CryptoMatch.OrderBookSystem;
using CryptoMatch.Matching;

namespace CryptoMatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("PROGRAM STARTED");

            // Создаём стакан и движок сопоставления
            OrderBook orderBook = new OrderBook();
            MatchingEngine matchingEngine = new MatchingEngine(orderBook);

            Console.WriteLine("OrderBook and MatchingEngine created");

            // Первый ордер на продажу
            LimitOrder sellOrder = new LimitOrder(
                2,
                OrderSide.Sell,
                "Seller 1",
                1m,
                100m
            );

            orderBook.AddOrder(sellOrder);

            Console.WriteLine("Sell order added");

            // Второй ордер на продажу
            LimitOrder sellOrder2 = new LimitOrder(
                3,
                OrderSide.Sell,
                "Seller 2",
                1m,
                100m
            );

            orderBook.AddOrder(sellOrder2);

            Console.WriteLine("Sell order 2 added");

            // Ордер на покупку
            LimitOrder buyOrder = new LimitOrder(
                1,
                OrderSide.Buy,
                "Buyer",
                1m,
                110m
            );

            Console.WriteLine("Buy order created");

            // Проверяем исходные данные
            Console.WriteLine($"Sell 1 ID: {sellOrder.Id}");
            Console.WriteLine($"Sell 1 Quantity: {sellOrder.Quantity}");

            Console.WriteLine($"Sell 2 ID: {sellOrder2.Id}");
            Console.WriteLine($"Sell 2 Quantity: {sellOrder2.Quantity}");

            Console.WriteLine($"Buy ID: {buyOrder.Id}");
            Console.WriteLine($"Buy Quantity: {buyOrder.Quantity}");

            Console.WriteLine($"Ask levels: {orderBook.Asks.Count}");
            Console.WriteLine($"Orders at 100: {orderBook.Asks[100m].Count()}");

            // Передаём Buy-ордер в MatchingEngine
            matchingEngine.ProcessLimitOrder(buyOrder);

            Console.WriteLine("Buy order processed");

            // Проверяем остатки
            Console.WriteLine($"Sell 1 remaining: {sellOrder.RemainQuantity}");
            Console.WriteLine($"Sell 2 remaining: {sellOrder2.RemainQuantity}");
            Console.WriteLine($"Buy remaining: {buyOrder.RemainQuantity}");

            Console.WriteLine($"Sell 1 status: {sellOrder.Status}");
            Console.WriteLine($"Sell 2 status: {sellOrder2.Status}");
            Console.WriteLine($"Buy status: {buyOrder.Status}");

            // Выводим историю сделок
            Console.WriteLine("\n=== TRADES ===");

            foreach (Trade trade in matchingEngine.Trades)
            {
                Console.WriteLine(
                    $"Trade ID: {trade.Id}, " +
                    $"Buy Order: {trade.BuyOrderId}, " +
                    $"Sell Order: {trade.SellOrderId}, " +
                    $"Price: {trade.Price}, " +
                    $"Quantity: {trade.Quantity}"
                );
            }

            // Выводим состояние стакана
            Console.WriteLine("\n=== ORDER BOOK ===");

            Console.WriteLine($"Bids: {orderBook.Bids.Count}");
            Console.WriteLine($"Asks: {orderBook.Asks.Count}");

            if (orderBook.Asks.ContainsKey(100m))
            {
                Console.WriteLine(
                    $"Orders remaining at 100: {orderBook.Asks[100m].Count()}"
                );
            }

            Console.ReadLine();
        }
    }
}