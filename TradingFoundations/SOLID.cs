using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingFoundations
{
    // ─── S: Single Responsibility ────────────────────────────────────
    // each class does exactly one thing

    // BAD — this class does too much
    public class BadOrderService
    {
        public void Execute(Order order) { /* execute */ }
        public void SaveToDatabase(Order order) { /* save */ }
        public void SendEmailConfirmation(Order order) { /* email */ }
        public void LogToFile(Order order) { /* log */ }
    }

    // GOOD — split into focused classes
    public class OrderExecutor
    {
        public void Execute(Order order)
        {
            order.Execute();
            Console.WriteLine($"[Executor] Order executed: {order}");
        }
    }

    public class OrderRepository
    {
        private readonly List<Order> _store = new();

        public void Save(Order order)
        {
            _store.Add(order);
            Console.WriteLine($"[Repository] Order saved: {order.Symbol}");
        }

        public IEnumerable<Order> GetAll() => _store.AsReadOnly();
    }

    public class OrderNotifier
    {
        public void Notify(Order order)
        {
            Console.WriteLine($"[Notifier] Confirmation sent for: {order.Symbol}");
        }
    }


    // ─── O: Open/Closed ──────────────────────────────────────────────
    // open for extension, closed for modification
    // you already did this — adding ForexPair, CfdIndex, Commodity
    // never touched the base Instrument class, just added new subclasses


    // ─── L: Liskov Substitution ──────────────────────────────────────
    // any subclass must be usable wherever the base type is expected
    // without breaking behavior

    // this works because ForexPair IS an Instrument
    // swapping it for CfdIndex doesn't break anything
    
    //public static void PrintMargin(Instrument instrument)
    //{
    //    Console.WriteLine($"{instrument.Symbol}: {instrument.CalculateMargin(1m, 2300m):C}");
    //}

    // you can pass ForexPair, CfdIndex, or Commodity — all work correctly


    // ─── I: Interface Segregation ─────────────────────────────────────
    // don't force classes to implement methods they don't need
    // split large interfaces into small focused ones

    // BAD — a read-only price feed shouldn't need SendOrderAsync
    public interface IBadProvider
    {
        Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct);
        Task<bool> SendOrderAsync(Order order, CancellationToken ct);
        Task CancelOrderAsync(string orderId, CancellationToken ct);
        Task<decimal> GetAccountBalanceAsync(CancellationToken ct);
    }

    // GOOD — split by responsibility
    public interface IQuoteProvider
    {
        Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct = default);
    }

    public interface IOrderSubmitter
    {
        Task<bool> SendOrderAsync(Order order, CancellationToken ct = default);
    }

    public interface IAccountInfo
    {
        Task<decimal> GetAccountBalanceAsync(CancellationToken ct = default);
    }

    // a full provider implements all three
    public class FullProvider : IQuoteProvider, IOrderSubmitter, IAccountInfo
    {
        public string Name => "FullProvider";

        public async Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct = default)
        {
            await Task.Delay(30, ct);
            return new Quote { Symbol = symbol, Bid = 1.0849m, Ask = 1.0851m, Timestamp = DateTime.UtcNow };
        }

        public async Task<bool> SendOrderAsync(Order order, CancellationToken ct = default)
        {
            await Task.Delay(40, ct);
            Console.WriteLine($"[FullProvider] Sent: {order}");
            return true;
        }

        public async Task<decimal> GetAccountBalanceAsync(CancellationToken ct = default)
        {
            await Task.Delay(20, ct);
            return 50_000m;
        }
    }

    // a read-only market data feed only implements IQuoteProvider
    // it doesn't need SendOrderAsync at all
    public class ReadOnlyFeed : IQuoteProvider
    {
        public async Task<Quote> GetQuoteAsync(string symbol, CancellationToken ct = default)
        {
            await Task.Delay(10, ct);
            return new Quote { Symbol = symbol, Bid = 1.0848m, Ask = 1.0852m, Timestamp = DateTime.UtcNow };
        }
    }


    // ─── D: Dependency Inversion ──────────────────────────────────────
    // depend on abstractions, not concrete implementations

    // BAD — TradingEngine is hardwired to PrimeXM
    public class BadTradingEngine
    {
        private readonly PrimeXMProvider _provider = new(); // hardcoded!

        public async Task PlaceOrder(Order order)
        {
            await _provider.SendOrderAsync(order);
        }
    }

    // GOOD — depends on the interface, not the implementation
    public class TradingEngine
    {
        private readonly IQuoteProvider _quoteProvider;
        private readonly IOrderSubmitter _orderSubmitter;
        private readonly OrderExecutor _executor;
        private readonly OrderRepository _repository;
        private readonly OrderNotifier _notifier;

        // dependencies are INJECTED — engine doesn't care which provider it gets
        public TradingEngine(
            IQuoteProvider quoteProvider,
            IOrderSubmitter orderSubmitter,
            OrderExecutor executor,
            OrderRepository repository,
            OrderNotifier notifier)
        {
            _quoteProvider = quoteProvider;
            _orderSubmitter = orderSubmitter;
            _executor = executor;
            _repository = repository;
            _notifier = notifier;
        }

        public async Task PlaceOrderAsync(string symbol, decimal volume)
        {
            // get quote from whatever provider was injected
            var quote = await _quoteProvider.GetQuoteAsync(symbol);
            Console.WriteLine($"Got quote: {quote}");

            // create and execute the order
            var order = new Order(symbol, quote.Ask, volume);
            _executor.Execute(order);
            _repository.Save(order);
            _notifier.Notify(order);

            // send to exchange
            await _orderSubmitter.SendOrderAsync(order);
        }
    }
}
