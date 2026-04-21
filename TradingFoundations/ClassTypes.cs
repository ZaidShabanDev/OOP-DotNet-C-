

namespace TradingFoundations
{
    // CLASS — reference type, lives on the HEAP
    // when you pass it around, you pass a reference (pointer) to the same object
    public class QuoteClass
    {
        public string Symbol { get; set; }
        public decimal Bid { get; set; }
        public decimal Ask { get; set; }
    }

    // STRUCT — value type, lives on the STACK
    // when you pass it around, you get a full COPY
    public struct QuoteStruct
    {
        public string Symbol { get; set; }
        public decimal Bid { get; set; }
        public decimal Ask { get; set; }
    }

    // RECORD — immutable reference type, value-based equality
    // perfect for trade confirmations, audit logs, anything that should never change
    public record TradeConfirmation(
        string TradeId,
        string Symbol,
        decimal Price,
        decimal Volume,
        DateTime ExecutedAt
    );

    // SEALED — nobody can inherit from this
    // use when a class is complete and inheritance would break it
    // also a small performance gain — JIT can optimize calls
    public sealed class RiskLimits
    {
        public decimal MaxPositionSize { get; } = 10_000_000m;
        public decimal MaxDailyLoss { get; } = 50_000m;
        public int MaxOpenOrders { get; } = 100;
    }

    // STATIC — no instances, just utility methods
    // all members must be static
    public static class SpreadCalculator
    {
        public static decimal Calculate(decimal bid, decimal ask) => ask - bid;

        public static decimal ToPoints(decimal spread, decimal pointSize = 0.0001m)
            => spread / pointSize;

        public static bool IsAcceptable(decimal spread, decimal maxAllowed = 0.0005m)
            => spread <= maxAllowed;
    }

    // anything that holds an unmanaged resource must implement IDisposable
    // database connections, file handles, network sockets, HTTP clients
    public class ExchangeConnection : IDisposable
    {
        private bool _disposed = false;
        public string Name { get; }

        public ExchangeConnection(string name)
        {
            Name = name;
            Console.WriteLine($"[{Name}] Connection opened");
        }

        public void SendOrder(Order order)
        {
            if (_disposed)
                throw new ObjectDisposedException(Name);

            Console.WriteLine($"[{Name}] Sending order: {order}");
        }

        public void Dispose()
        {
            if (_disposed) return;

            Console.WriteLine($"[{Name}] Connection closed — resources freed");
            _disposed = true;
        }
    }
}
