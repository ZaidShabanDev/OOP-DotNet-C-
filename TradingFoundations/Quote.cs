
namespace TradingFoundations
{
    // represents a price quote from a liquidity provider
    public class Quote
    {
        public string Symbol { get; init; }
        public decimal Bid { get; init; }
        public decimal Ask { get; init; }
        public DateTime Timestamp { get; init; }
        public decimal Spread => Ask - Bid;

        public override string ToString() =>
            $"{Symbol} | Bid: {Bid} Ask: {Ask} Spread: {Spread:F5} | {Timestamp:HH:mm:ss}";
    }

    // the contract — any liquidity provider must fulfill this
    public interface ILiquidityProvider
    {
        string Name { get; }
        Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct = default);
        Task<bool> SendOrderAsync(Order order, CancellationToken ct = default);
    }

    // first implementation — simulates PrimeXM feed
    public class PrimeXMProvider : ILiquidityProvider
    {
        private readonly Random _rng = new();
        public string Name => "PrimeXM";

        public async Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct = default)
        {
            // simulate network latency to the liquidity provider
            await Task.Delay(30, ct);

            var mid = symbol == "EURUSD" ? 1.0850m : 2300.00m;
            var spread = 0.00020m;

            return new Quote
            {
                Symbol = symbol,
                Bid = mid - spread / 2,
                Ask = mid + spread / 2,
                Timestamp = DateTime.Now
            };
        }

        public async Task<bool> SendOrderAsync(Order order, CancellationToken ct = default)
        {
            await Task.Delay(40, ct); // simulate execution latency
            Console.WriteLine($"[{Name}] Order sent: {order}");
            return true;
        }
    }

    // second implementation — simulates FXcubic feed
    public class FXcubicProvider : ILiquidityProvider
    {
        private readonly Random _rng = new();
        public string Name => "FXcubic";

        public async Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct = default)
        {
            // FXcubic is slightly slower
            await Task.Delay(55, ct);

            var mid = symbol == "EURUSD" ? 1.0851m : 2300.50m;
            var spread = 0.00018m;

            return new Quote
            {
                Symbol = symbol,
                Bid = mid - spread / 2,
                Ask = mid + spread / 2,
                Timestamp = DateTime.UtcNow
            };
        }

        public async Task<bool> SendOrderAsync(Order order, CancellationToken ct = default)
        {
            await Task.Delay(60, ct);
            Console.WriteLine($"[{Name}] Order sent: {order}");
            return true;
        }
    }
}
