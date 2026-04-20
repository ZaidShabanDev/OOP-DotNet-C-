namespace TradingFoundations
{
    public enum OrderStatus { Pending, Executed, Cancelled }

    public class Order
    {
        private readonly string _symbol;
        private readonly decimal _price;
        private readonly decimal _volume;
        private OrderStatus _status;

        public string Symbol => _symbol;
        public decimal Price => _price;
        public decimal Volume => _volume;
        public OrderStatus Status => _status;

        public Order(string symbol, decimal price, decimal volume)
        {
            if (string.IsNullOrEmpty(symbol))
                throw new ArgumentNullException("Symbol is Required");

            if (price < 0) throw new ArgumentOutOfRangeException("Price should be greater than zero");
            if (volume < 0) throw new ArgumentOutOfRangeException("Volumn should be greater than zero");

            _symbol = symbol;
            _price = price;
            _volume = volume;
            _status = OrderStatus.Pending;
        }

        public void Execute()
        {
            if (_status != OrderStatus.Pending)
            {
                throw new InvalidOperationException($"Cannot execute an order in {_status} state");
            }

            _status = OrderStatus.Executed;
        }

        public void Cancel()
        {
            if (_status == OrderStatus.Executed)
                throw new InvalidOperationException("Cannot cancel an already executed order");
            _status = OrderStatus.Cancelled;
        }

        public override string ToString() =>
            $"[{_status}] {_symbol} — Price: {_price}, Volume: {_volume}";

    }

}
