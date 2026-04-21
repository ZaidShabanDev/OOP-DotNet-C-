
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

    #region
    #endregion
}