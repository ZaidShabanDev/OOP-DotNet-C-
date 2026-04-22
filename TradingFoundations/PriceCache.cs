namespace TradingFoundations
{
    public class PriceCache
    {
        private readonly Dictionary<string, decimal> _cache = new()
        {
            ["EURUSD"] = 1.0851m,
            ["XAUUSD"] = 2300.00m
        };

        // BAD for hot path — always allocates a Task object on the heap
        public Task<decimal> GetPriceSlowAsync(string symbol)
        {
            if (_cache.TryGetValue(symbol, out var price))
                return Task.FromResult(price); // still allocates a Task

            return FetchFromProviderAsync(symbol);
        }

        // GOOD — ValueTask is a struct, zero allocation when result is cached
        public ValueTask<decimal> GetPriceFastAsync(string symbol)
        {
            if (_cache.TryGetValue(symbol, out var price))
                return ValueTask.FromResult(price); // NO heap allocation

            // only allocates when we actually need to go async
            return new ValueTask<decimal>(FetchFromProviderAsync(symbol));
        }

        private async Task<decimal> FetchFromProviderAsync(string symbol)
        {
            await Task.Delay(30); // simulate network call
            return 1.0852m;
        }
    }
}
