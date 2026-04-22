using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingFoundations
{
    public static class LinqDemo
    {
        // fake trading data to query against
        public record Trade(
            string Symbol,
            decimal Price,
            decimal Volume,
            string Side,       // "BUY" or "SELL"
            DateTime ExecutedAt,
            string Trader
        );

        private static readonly List<Trade> Trades = new()
        {
            new("EURUSD", 1.0850m, 1.0m,  "BUY",  DateTime.UtcNow.AddMinutes(-50), "Alice"),
            new("EURUSD", 1.0855m, 2.0m,  "SELL", DateTime.UtcNow.AddMinutes(-45), "Bob"),
            new("EURUSD", 1.0848m, 0.5m,  "BUY",  DateTime.UtcNow.AddMinutes(-30), "Alice"),
            new("XAUUSD", 2300.0m, 0.1m,  "BUY",  DateTime.UtcNow.AddMinutes(-40), "Charlie"),
            new("XAUUSD", 2310.0m, 0.2m,  "SELL", DateTime.UtcNow.AddMinutes(-20), "Alice"),
            new("XAUUSD", 2305.0m, 0.3m,  "BUY",  DateTime.UtcNow.AddMinutes(-10), "Bob"),
            new("GBPUSD", 1.2700m, 1.5m,  "BUY",  DateTime.UtcNow.AddMinutes(-35), "Charlie"),
            new("GBPUSD", 1.2710m, 1.0m,  "SELL", DateTime.UtcNow.AddMinutes(-15), "Bob"),
            new("GBPUSD", 1.2695m, 2.0m,  "SELL", DateTime.UtcNow.AddMinutes(-5),  "Alice"),
            new("USDJPY", 149.50m, 1.0m,  "BUY",  DateTime.UtcNow.AddMinutes(-25), "Charlie"),
        };

        public static void Run()
        {
            // ── Where — filter ────────────────────────────────────
            var buyTrades = Trades.Where(t => t.Side == "BUY");
            Console.WriteLine("=== BUY trades ===");
            foreach (var t in buyTrades)
                Console.WriteLine($"  {t.Symbol} {t.Volume} @ {t.Price}");

            // ── Select — transform/project ────────────────────────
            var symbols = Trades.Select(t => t.Symbol);
            Console.WriteLine("\n=== All symbols (with duplicates) ===");
            Console.WriteLine(string.Join(", ", symbols));

            // ── Distinct — remove duplicates ──────────────────────
            var uniqueSymbols = Trades.Select(t => t.Symbol).Distinct();
            Console.WriteLine("\n=== Unique symbols ===");
            Console.WriteLine(string.Join(", ", uniqueSymbols));

            // ── OrderBy / OrderByDescending ───────────────────────
            var byVolume = Trades.OrderByDescending(t => t.Volume);
            Console.WriteLine("\n=== Trades by volume (highest first) ===");
            foreach (var t in byVolume)
                Console.WriteLine($"  {t.Symbol} {t.Volume}");

            // ── GroupBy — group trades by symbol ──────────────────
            var bySymbol = Trades.GroupBy(t => t.Symbol);
            Console.WriteLine("\n=== Trades grouped by symbol ===");
            foreach (var group in bySymbol)
            {
                Console.WriteLine($"  {group.Key}:");
                foreach (var t in group)
                    Console.WriteLine($"    {t.Side} {t.Volume} @ {t.Price}");
            }

            // ── Aggregation ───────────────────────────────────────
            Console.WriteLine("\n=== Aggregations ===");
            Console.WriteLine($"  Total trades:      {Trades.Count()}");
            Console.WriteLine($"  Total volume:      {Trades.Sum(t => t.Volume)}");
            Console.WriteLine($"  Average price:     {Trades.Average(t => t.Price):F5}");
            Console.WriteLine($"  Highest price:     {Trades.Max(t => t.Price)}");
            Console.WriteLine($"  Lowest price:      {Trades.Min(t => t.Price)}");

            // ── FirstOrDefault / SingleOrDefault ──────────────────
            var firstEur = Trades.FirstOrDefault(t => t.Symbol == "EURUSD");
            Console.WriteLine($"\n=== First EURUSD trade ===");
            Console.WriteLine($"  {firstEur}");

            // ── Any / All ─────────────────────────────────────────
            var hasLargeTrade = Trades.Any(t => t.Volume >= 2.0m);
            var allPositive = Trades.All(t => t.Price > 0);
            Console.WriteLine($"\n=== Any/All ===");
            Console.WriteLine($"  Has large trade (volume >= 2): {hasLargeTrade}");
            Console.WriteLine($"  All prices positive:           {allPositive}");

            // ── Take / Skip — pagination ──────────────────────────
            var page1 = Trades.OrderBy(t => t.ExecutedAt).Take(3);
            var page2 = Trades.OrderBy(t => t.ExecutedAt).Skip(3).Take(3);
            Console.WriteLine("\n=== Page 1 (first 3 trades) ===");
            foreach (var t in page1) Console.WriteLine($"  {t.Symbol} {t.Side}");
            Console.WriteLine("=== Page 2 (next 3 trades) ===");
            foreach (var t in page2) Console.WriteLine($"  {t.Symbol} {t.Side}");

            // ── Select with anonymous type — project what you need ─
            var summary = Trades
                .Where(t => t.Side == "BUY")
                .OrderByDescending(t => t.Volume)
                .Select(t => new { t.Symbol, t.Volume, t.Price, t.Trader });

            Console.WriteLine("\n=== BUY summary (projected) ===");
            foreach (var s in summary)
                Console.WriteLine($"  {s.Trader}: {s.Symbol} {s.Volume} @ {s.Price}");

            // ── GroupBy with aggregation — volume per symbol ───────
            var volumePerSymbol = Trades
                .GroupBy(t => t.Symbol)
                .Select(g => new
                {
                    Symbol = g.Key,
                    TotalVolume = g.Sum(t => t.Volume),
                    TradeCount = g.Count(),
                    AvgPrice = g.Average(t => t.Price)
                })
                .OrderByDescending(x => x.TotalVolume);

            Console.WriteLine("\n=== Volume per symbol ===");
            foreach (var v in volumePerSymbol)
                Console.WriteLine($"  {v.Symbol}: volume={v.TotalVolume} trades={v.TradeCount} avgPrice={v.AvgPrice:F5}");

            // ── Top traders by volume ──────────────────────────────
            var topTraders = Trades
                .GroupBy(t => t.Trader)
                .Select(g => new { Trader = g.Key, TotalVolume = g.Sum(t => t.Volume) })
                .OrderByDescending(x => x.TotalVolume)
                .Take(3);

            Console.WriteLine("\n=== Top 3 traders by volume ===");
            foreach (var tr in topTraders)
                Console.WriteLine($"  {tr.Trader}: {tr.TotalVolume}");

            // ── Deferred vs immediate execution ───────────────────
            Console.WriteLine("\n=== Deferred execution demo ===");
            var query = Trades.Where(t => t.Symbol == "EURUSD"); // NOT executed yet
            Trades.Add(new("EURUSD", 1.0860m, 5.0m, "BUY", DateTime.UtcNow, "Zaid"));
            var count = query.Count(); // executed NOW — includes the trade we just added
            Console.WriteLine($"  EURUSD trades (including new one): {count}");

            // force immediate execution with ToList()
            var snapshot = Trades.Where(t => t.Symbol == "EURUSD").ToList(); // executed NOW
            Trades.Add(new("EURUSD", 1.0861m, 3.0m, "SELL", DateTime.UtcNow, "Zaid"));
            Console.WriteLine($"  Snapshot count (won't include last add): {snapshot.Count}");
        }
    }
}
