using System.Buffers;

namespace TradingFoundations
{
    public static class TickBatchProcessor
    {
        // BAD — allocates a new array every single call
        public static void ProcessSlow(List<decimal> prices)
        {
            decimal[] buffer = new decimal[prices.Count]; // heap allocation every time
            for (int i = 0; i < prices.Count; i++)
                buffer[i] = prices[i] * 1.0001m; // apply markup

            Console.WriteLine($"Slow: processed {buffer.Length} prices");
            // buffer goes out of scope — GC has to collect it
        }

        // GOOD — rent a buffer from the pool, return it when done
        public static void ProcessFast(List<decimal> prices)
        {
            // rent from the shared pool — no heap allocation
            decimal[] buffer = ArrayPool<decimal>.Shared.Rent(prices.Count);

            try
            {
                for (int i = 0; i < prices.Count; i++)
                    buffer[i] = prices[i] * 1.0001m;

                Console.WriteLine($"Fast: processed {prices.Count} prices");
            }
            finally
            {
                // ALWAYS return in finally — even if exception is thrown
                ArrayPool<decimal>.Shared.Return(buffer);
            }
        }
    }
}
