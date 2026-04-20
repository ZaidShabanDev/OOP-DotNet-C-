using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingFoundations
{
    public abstract class Instrument
    {
        public string Symbol { get; }
        public string Description { get; }

        protected Instrument(string symbol, string description) 
        {
            Symbol = symbol;
            Description = description;
        }

        // every instrument calculates margin differently — force subclasses to implement it
        public abstract decimal CalculateMargin(decimal lotSize, decimal currentPrice);

        // if it was virtual class 
        //public virtual decimal CalculateMargin(decimal lotSize, decimal currentPrice)
        //{
        //    return lotSize * currentPrice;
        //}

        // shared behavior — all instruments format themselves the same way
        public override string ToString() => $"{Symbol} — {Description}";
    }

    public class ForexPair : Instrument
    {
        public int Leverage { get; }
        public decimal ContractSize { get; } // standard lot = 100,000 units

        public ForexPair(string symbol, string description, int leverage = 100)
            : base(symbol, description)
        {
            Leverage = leverage;
            ContractSize = 100_000m;
        }

        public override decimal CalculateMargin(decimal lotSize, decimal currentPrice)
        {
            // Margin = (LotSize * ContractSize * Price) / Leverage
            return (lotSize * ContractSize * currentPrice) / Leverage;
        }
    }

    public class CfdIndex : Instrument
    {
        public decimal ContractSize { get; }

        public CfdIndex(string symbol, string description, decimal contractSize)
            : base(symbol, description)
        {
            ContractSize = contractSize;
        }

        public override decimal CalculateMargin(decimal lotSize, decimal currentPrice)
        {
            // Margin = LotSize * ContractSize * Price (no leverage divisor — different model)
            return lotSize * ContractSize * currentPrice;
        }
    }

    public class Commodity : Instrument
    {
        public decimal ContractSize { get; }
        public int Leverage { get; }

        public Commodity(string symbol, string description, decimal contractSize, int leverage = 20)
            : base(symbol, description)
        {
            ContractSize = contractSize;
            Leverage = leverage;
        }

        public override decimal CalculateMargin(decimal lotSize, decimal currentPrice)
        {
            return (lotSize * ContractSize * currentPrice) / Leverage;
        }
    }
}
