using System.Collections.Concurrent;
using System.Threading.Channels;

namespace TradingFoundations
{
    public static class ThreadSafetyToolkit
    {
        // ── Part 1: ConcurrentDictionary ─────────────────────────
        // simulates a live order book — multiple feeds updating simultaneously
        private static readonly ConcurrentDictionary<string, decimal> _orderBook = new();

        public static async Task ShowConcurrentDictionary()
        {
            Console.WriteLine("=== ConcurrentDictionary — Live Order Book ===");

            // simulate 3 feeds updating prices simultaneously
            var feed1 = Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    _orderBook.AddOrUpdate(
                        key: "EURUSD",
                        addValue: 1.0850m + i * 0.0001m,
                        updateValueFactory: (key, old) => 1.0850m + i * 0.0001m
                    );
                    Console.WriteLine($"[Feed1] EURUSD updated to {_orderBook["EURUSD"]}");
                    Thread.Sleep(50);
                }
            });

            var feed2 = Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    _orderBook.AddOrUpdate(
                        key: "XAUUSD",
                        addValue: 2300m + i * 0.5m,
                        updateValueFactory: (key, old) => 2300m + i * 0.5m
                    );
                    Console.WriteLine($"[Feed2] XAUUSD updated to {_orderBook["XAUUSD"]}");
                    Thread.Sleep(70);
                }
            });

            var feed3 = Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    _orderBook.AddOrUpdate(
                        key: "GBPUSD",
                        addValue: 1.2700m + i * 0.0001m,
                        updateValueFactory: (key, old) => 1.2700m + i * 0.0001m
                    );
                    Console.WriteLine($"[Feed3] GBPUSD updated to {_orderBook["GBPUSD"]}");
                    Thread.Sleep(60);
                }
            });

            await Task.WhenAll(feed1, feed2, feed3);

            Console.WriteLine("\n--- Final Order Book ---");
            foreach (var entry in _orderBook)
                Console.WriteLine($"  {entry.Key}: {entry.Value}");

            // safe read — returns false if key doesn't exist instead of throwing
            if (_orderBook.TryGetValue("EURUSD", out var eurPrice))
                Console.WriteLine($"\nEURUSD current price: {eurPrice}");

            // atomic remove
            if (_orderBook.TryRemove("GBPUSD", out var removed))
                Console.WriteLine($"GBPUSD removed: {removed}");
        }

        // ── Part 2: SemaphoreSlim ─────────────────────────────────
        // exchange API allows max 3 concurrent connections
        private static readonly SemaphoreSlim _throttle = new(3, 3);

        public static async Task ShowSemaphoreSlim()
        {
            Console.WriteLine("\n=== SemaphoreSlim — Rate Limiting Exchange API ===");

            // 10 orders trying to go through simultaneously
            // but only 3 can be sent at the same time
            var orders = Enumerable.Range(1, 10)
                .Select(i => SendOrderAsync(i))
                .ToList();

            await Task.WhenAll(orders);
            Console.WriteLine("All orders processed");
        }

        private static async Task SendOrderAsync(int orderId)
        {
            Console.WriteLine($"Order {orderId:D2} waiting for slot...");

            // blocks here if 3 slots are already taken
            await _throttle.WaitAsync();

            try
            {
                Console.WriteLine($"Order {orderId:D2} SENDING  — active slots: {3 - _throttle.CurrentCount}");
                await Task.Delay(300); // simulate exchange round trip
                Console.WriteLine($"Order {orderId:D2} DONE");
            }
            finally
            {
                // ALWAYS release in finally — even if exception is thrown
                _throttle.Release();
            }
        }

        // ── Part 3: Channel<T> ────────────────────────────────────
        // the modern way to pass data between producer and consumer
        // replaces BlockingCollection<T> — fully async, no thread blocking

        public static async Task ShowChannel()
        {
            Console.WriteLine("\n=== Channel<T> — Price Feed Producer/Consumer ===");

            // bounded channel — max 10 items in the buffer
            // if producer is faster than consumer, it waits (backpressure)
            var channel = Channel.CreateBounded<string>(capacity: 10);

            // producer — simulates incoming tick data from exchange
            var producer = Task.Run(async () =>
            {
                var symbols = new[] { "EURUSD", "XAUUSD", "GBPUSD", "USDJPY" };
                var rng = new Random();

                for (int i = 0; i < 20; i++)
                {
                    var symbol = symbols[rng.Next(symbols.Length)];
                    var price = 1.0850m + rng.Next(100) * 0.0001m;
                    var tick = $"{symbol}:{price:F5}";

                    // write to channel — waits if buffer is full
                    await channel.Writer.WriteAsync(tick);
                    Console.WriteLine($"[Producer] Published: {tick}");
                    await Task.Delay(50);
                }

                // signal that no more data is coming
                channel.Writer.Complete();
                Console.WriteLine("[Producer] Done — channel closed");
            });

            // consumer — processes ticks as they arrive
            var consumer = Task.Run(async () =>
            {
                // reads until channel is complete AND empty
                await foreach (var tick in channel.Reader.ReadAllAsync())
                {
                    Console.WriteLine($"[Consumer] Processing: {tick}");
                    await Task.Delay(80); // consumer is slightly slower than producer
                }
                Console.WriteLine("[Consumer] Done — all ticks processed");
            });

            await Task.WhenAll(producer, consumer);
        }

        // ── Part 4: volatile ──────────────────────────────────────
        // ensures all threads see the latest value
        // without volatile, a thread might cache the value in a CPU register
        // and never see the update from another thread
        private static volatile bool _isRunning = true;

        public static async Task ShowVolatile()
        {
            Console.WriteLine("\n=== volatile — Graceful Shutdown ===");

            var marketDataThread = new Thread(() =>
            {
                Console.WriteLine("[MarketData] Feed started");
                int tickCount = 0;

                while (_isRunning) // always reads from memory, not CPU cache
                {
                    tickCount++;
                    Thread.Sleep(100);
                }

                Console.WriteLine($"[MarketData] Feed stopped cleanly after {tickCount} ticks");
            });

            marketDataThread.IsBackground = true;
            marketDataThread.Start();

            // let it run for 500ms then shut it down gracefully
            await Task.Delay(500);
            Console.WriteLine("[Main] Sending shutdown signal...");
            _isRunning = false;

            marketDataThread.Join(); // wait for clean stop
            Console.WriteLine("[Main] Shutdown complete");
        }
    }
}
