
using TradingFoundations;

public class Program
{
    #region [encapsulation]
    //public static void Main(string[] args)
    //{
    //    // create instances of the Order class
    //    var order1 = new Order("EURUSD", 1.0850m, 1.0m);
    //    var order2 = new Order("XAUUSD", 2300.00m, 0.5m);

    //    Console.WriteLine(order1); // calls ToString()
    //    Console.WriteLine(order2);

    //    // execute order1
    //    order1.Execute();
    //    Console.WriteLine(order1);

    //    // try to execute it again — should throw
    //    try
    //    {
    //        order1.Execute();
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        Console.WriteLine($"Error: {ex.Message}");
    //    }

    //    // cancel order2
    //    order2.Cancel();
    //    Console.WriteLine(order2);

    //    // try to cancel an executed order — should throw
    //    try
    //    {
    //        order1.Cancel();
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        Console.WriteLine($"Error: {ex.Message}");
    //    }
    //}
    #endregion

    #region [Inheritance]
    //public static void Main(string[] args)
    //{
    //    // create instruments
    //    var eurusd = new ForexPair("EURUSD", "Euro vs US Dollar", leverage: 100);
    //    var sp500 = new CfdIndex("SP500", "S&P 500 Index", contractSize: 10m);
    //    var gold = new Commodity("XAUUSD", "Gold vs US Dollar", contractSize: 100m, leverage: 20);

    //    // polymorphism — same method call, different behavior
    //    Instrument[] instruments = { eurusd, sp500, gold };

    //    foreach (var instrument in instruments)
    //    {
    //        decimal margin = instrument.CalculateMargin(lotSize: 1.0m, currentPrice: 2300m);
    //        Console.WriteLine($"{instrument} | Margin required: {margin:C}");
    //    }
    //}
    #endregion

    #region [Interface]
    //public static async Task Main(string[] args)
    //{
    //    var providers = new List<ILiquidityProvider>
    //    {
    //        new PrimeXMProvider(),
    //        new FXcubicProvider()
    //    };

    //    // polymorphism through interface — same call, different provider
    //    foreach (var provider in providers)
    //    {
    //        var quote = await provider.GetQuoteAsync("EURUSD");
    //        Console.WriteLine($"[{provider.Name}] {quote}");
    //    }

    //    Console.WriteLine("\n--- Best price (fastest provider wins) ---");

    //    // Task.WhenAny — whoever responds first wins (smart order routing)
    //    var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
    //    var tasks = providers.Select(p => p.GetQuoteAsync("EURUSD", cts.Token));
    //    var fastest = await Task.WhenAny(tasks);
    //    var bestQuote = await fastest;

    //    Console.WriteLine($"Best quote: {bestQuote}");
    //}
    #endregion

    #region [SOLID]
    //public static async Task Main(string[] args)
    //{
    //    // swap PrimeXM for FXcubic and NOTHING else changes
    //    var provider = new FullProvider();

    //    var engine = new TradingEngine(
    //        quoteProvider: provider,
    //        orderSubmitter: provider,
    //        executor: new OrderExecutor(),
    //        repository: new OrderRepository(),
    //        notifier: new OrderNotifier()
    //    );

    //    await engine.PlaceOrderAsync("EURUSD", 1.0m);
    //    await engine.PlaceOrderAsync("XAUUSD", 0.5m);
    //}
    #endregion

    #region [Class Types]

        #region [ class vs struct]
        //public static void Main(string[] args)
        //{
        //    // ── Reference type (class) ───────────────────────────────
        //    var classQuote1 = new QuoteClass { Symbol = "EURUSD", Bid = 1.0849m, Ask = 1.0851m };
        //    var classQuote2 = classQuote1; // both point to the SAME object in memory

        //    classQuote2.Bid = 9.9999m; // modifying through classQuote2...

        //    Console.WriteLine($"classQuote1.Bid = {classQuote1.Bid}"); // 9.9999 — CHANGED!
        //    Console.WriteLine($"classQuote2.Bid = {classQuote2.Bid}"); // 9.9999

        //    Console.WriteLine();

        //    // ── Value type (struct) ──────────────────────────────────
        //    var structQuote1 = new QuoteStruct { Symbol = "EURUSD", Bid = 1.0849m, Ask = 1.0851m };
        //    var structQuote2 = structQuote1; // full COPY — independent

        //    structQuote2.Bid = 9.9999m; // modifying the copy...

        //    Console.WriteLine($"structQuote1.Bid = {structQuote1.Bid}"); // 1.0849 — UNCHANGED
        //    Console.WriteLine($"structQuote2.Bid = {structQuote2.Bid}"); // 9.9999
        //}
        #endregion

        #region [Record]
        //public static void Main(string[] args)
        //{
        //    // ── Record ───────────────────────────────────────────────────
        //    var confirmation1 = new TradeConfirmation(
        //            TradeId: "TRD-001",
        //            Symbol: "EURUSD",
        //            Price: 1.0851m,
        //            Volume: 1.0m,
        //            ExecutedAt: DateTime.UtcNow
        //        );

        //    // records have value-based equality built in
        //    var confirmation2 = new TradeConfirmation(
        //        TradeId: "TRD-001",
        //        Symbol: "EURUSD",
        //        Price: 1.0851m,
        //        Volume: 1.0m,
        //        ExecutedAt: confirmation1.ExecutedAt
        //    );

        //    var classQuote1 = new QuoteClass { Symbol = "EURUSD", Bid = 1.0849m, Ask = 1.0851m };
        //    var classQuote2 = new QuoteClass { Symbol = "EURUSD", Bid = 1.0849m, Ask = 1.0851m };

        //    Console.WriteLine(classQuote1 == classQuote2);     // False - even same values but Concrete (Regular) class doesnt compare values it compares memory.
        //    Console.WriteLine(confirmation1 == confirmation2); // True — same values
        //    Console.WriteLine(confirmation1);                  // prints all properties

        //    // non-destructive mutation — creates a NEW record with one field changed
        //    var amended = confirmation1 with { Volume = 2.0m };
        //    Console.WriteLine(amended);                        // same everything, Volume = 2.0
        //    Console.WriteLine(confirmation1.Volume);           // still 1.0 — original unchanged
        //}
        #endregion

        #region [sealed, static, abstract]
        //public static void Main(string[] args)
        //{
        //    // ── Sealed ───────────────────────────────────────────────────
        //    var limits = new RiskLimits();
        //    Console.WriteLine($"Max position: {limits.MaxPositionSize:C}");
        //    // new class that inherits RiskLimits → compile error

        //    // ── Static ───────────────────────────────────────────────────
        //    var spread = SpreadCalculator.Calculate(1.0849m, 1.0851m);
        //    var points = SpreadCalculator.ToPoints(spread);
        //    var ok = SpreadCalculator.IsAcceptable(spread);

        //    Console.WriteLine($"Spread: {spread} | Points: {points} | Acceptable: {ok}");
        //}
        #endregion

        #region [IDisposable aand the using statement]
        //public static void Main(string[] args)
        //{
        //    // ── IDisposable + using ───────────────────────────────────────
        //    // 'using' guarantees Dispose() is called even if an exception is thrown
        //    using (var conn = new ExchangeConnection("PrimeXM"))
        //    {
        //        var order = new Order("EURUSD", 1.0851m, 1.0m);
        //        conn.SendOrder(order);
        //    } // Dispose() called here automatically

        //    // modern syntax — cleaner, same behavior
        //    using var conn2 = new ExchangeConnection("FXcubic");
        //    var order2 = new Order("XAUUSD", 2300m, 0.5m);
        //    conn2.SendOrder(order2);
        //    // Dispose() called at end of scope
        //}
    #endregion

        #region [Boxing and why it kills performance]
        // BOXING — wrapping a value type in a reference type (heap allocation)
        // happens silently, costs memory and GC pressure

        public static void ShowBoxingCost()
        {
            // BAD — non-generic collection boxes every decimal
            var badList = new System.Collections.ArrayList();
            for (int i = 0; i < 100_000; i++)
            {
                decimal price = 1.0850m + i * 0.0001m;
                badList.Add(price); // BOXING — each decimal goes to the heap
            }

            // GOOD — generic collection, no boxing ever
            var goodList = new List<decimal>();
            for (int i = 0; i < 100_000; i++)
            {
                decimal price = 1.0850m + i * 0.0001m;
                goodList.Add(price); // no boxing — stays as value type
            }

            Console.WriteLine($"Both lists have data. Generic list = zero boxing.");
        }
    #endregion

    #endregion

    #region [Access Modifiers]
    //public static void Main(string[] args)
    //{
    //    var account = new TradingAccount("ACC-001", 10_000m);

    //    // ✅ public — accessible anywhere
    //    Console.WriteLine($"Account: {account.AccountId}");
    //    Console.WriteLine($"Balance: {account.Balance:C}");

    //    account.Deposit(5_000m);
    //    account.Withdraw(2_000m);
    //    Console.WriteLine($"Balance after transactions: {account.Balance:C}");

    //    // ✅ internal — accessible within same project
    //    account.RecalculateRisk();
    //    Console.WriteLine($"Risk score: {account.RiskScore}");

    //    // ❌ private — compile error if you uncomment these
    //     //account._internalReserve = 0;
    //     //account._auditLog.Clear();

    //    // ❌ private set on Balance — compile error
    //    //account.Balance = 999m;

    //    var margin = new MarginAccount("ACC-002", 50_000m, 100m);
    //    margin.OpenPosition(10_000m);
    //}
    #endregion

    #region [memory optimization]

    #region [ Span<T> — zero allocation parsing]
    //public static void Main(string[] args)
    //{
    //    var raw = "EURUSD,1.08490,1.08510";

    //    var slow = TickParser.ParseSlow(raw);
    //    Console.WriteLine($"Slow parse: {slow.symbol} {slow.bid} {slow.ask}");

    //    var fast = TickParser.ParseFast(raw.AsSpan());
    //    Console.WriteLine($"Fast parse: {fast.symbol} {fast.bid} {fast.ask}");
    //}
    #endregion

    #region [ArrayPool<T> — rent and return buffers]
    //public static void Main(string[] args)
    //{
    //    var prices = Enumerable.Range(1, 1000)
    //        .Select(i => 1.0850m + i * 0.0001m)
    //        .ToList();

    //    TickBatchProcessor.ProcessSlow(prices);
    //    TickBatchProcessor.ProcessFast(prices);
    //}
    #endregion

    #region [GC generations]
    //public static void ExplainGC()
    //{
    //    // .NET GC has 3 generations:
    //    //
    //    // Gen 0 — new short-lived objects (tick data, temp buffers)
    //    //         collected very frequently, very fast (~1ms)
    //    //
    //    // Gen 1 — objects that survived Gen 0 collection
    //    //         medium frequency collection
    //    //
    //    // Gen 2 — long-lived objects (static data, caches, connection pools)
    //    //         collected rarely, but pauses can be 10-100ms+
    //    //         THIS is what kills trading system latency
    //    //
    //    // Your job: keep hot path objects in Gen 0
    //    // How: use structs, Span<T>, ArrayPool — avoid heap allocations on the hot path

    //    Console.WriteLine($"Gen 0 collections: {GC.CollectionCount(0)}");
    //    Console.WriteLine($"Gen 1 collections: {GC.CollectionCount(1)}");
    //    Console.WriteLine($"Gen 2 collections: {GC.CollectionCount(2)}");
    //    Console.WriteLine($"Total memory:      {GC.GetTotalMemory(false) / 1024 / 1024} MB");
    //}
    #endregion

    #region [ValueTask]
    //public static async Task Main(string[] args)
    //{
    //    // ── ValueTask vs Task ─────────────────────────────────────────
    //    var cache = new PriceCache();

    //    // cache hit — ValueTask returns with zero allocation
    //    var price1 = await cache.GetPriceFastAsync("EURUSD");
    //    Console.WriteLine($"Cached price: {price1}");

    //    // cache miss — goes async, allocates only when needed
    //    var price2 = await cache.GetPriceFastAsync("GBPUSD");
    //    Console.WriteLine($"Fetched price: {price2}");

    //    // GC stats after all this
    //    ExplainGC();
    //}
    #endregion

    #endregion

    #region [Threading]
    //public static void Main(string[] args)
    //{
    //    Console.WriteLine("=== Race Condition ===");
    //    ThreadingDemo.ShowRaceCondition();

    //    Console.WriteLine("\n=== Lock Fix ===");
    //    ThreadingDemo.ShowLockFix();

    //    Console.WriteLine("\n=== Interlocked Fix ===");
    //    ThreadingDemo.ShowInterlockedFix();

    //    Console.WriteLine("\n=== Thread Properties ===");
    //    ThreadingDemo.ShowThreadProperties();
    //}
    //public static async Task Main(string[] args)
    //{
    //    // previous demos...

    //    //Console.WriteLine("\n=== ThreadPool ===");
    //    //ThreadingDemo.ShowThreadPool();

    //    //Console.WriteLine("\n=== Tasks ===");
    //    //await ThreadingDemo.ShowTasksAsync();

    //    //Console.WriteLine("\n=== async/await thread proof ===");
    //    //await ThreadingDemo.ShowAsyncAwaitThreads();

    //    //Console.WriteLine("\n=== Cancellation ===");
    //    //await ThreadingDemo.ShowCancellationAsync();

    //    //await ThreadingDemo.DemoWithExceptionHandling();
    //}
    #endregion

    #region [Thread Safety Toolkit]
    //public static async Task Main(string[] args)
    //{
    //    await ThreadSafetyToolkit.ShowConcurrentDictionary();
    //    await ThreadSafetyToolkit.ShowSemaphoreSlim();
    //    await ThreadSafetyToolkit.ShowChannel();
    //    await ThreadSafetyToolkit.ShowVolatile();
    //}
    #endregion

    #region [LINQ]
    public static void Main(string[] args)
    {
        LinqDemo.Run();
    }
    #endregion
}