using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingFoundations
{
    public static class TickParser
    {
        // WITHOUT Span — allocates new strings on the heap for every parse
        public static (string symbol, decimal bid, decimal ask) ParseSlow(string raw)
        {
            // raw format: "EURUSD,1.08490,1.08510"
            var parts = raw.Split(',');         // allocates a new string array
            var symbol = parts[0];             // allocates a new string
            var bid = decimal.Parse(parts[1]); // allocates a new string
            var ask = decimal.Parse(parts[2]); // allocates a new string
            return (symbol, bid, ask);
        }

        // WITH Span — reads directly from the original memory, zero allocations
        public static (string symbol, decimal bid, decimal ask) ParseFast(ReadOnlySpan<char> raw)
        {
            // raw format: "EURUSD,1.08490,1.08510"
            var firstComma = raw.IndexOf(',');
            var secondComma = raw.Slice(firstComma + 1).IndexOf(',') + firstComma + 1;

            // Slice just points into the existing memory — no new string created
            var symbolSpan = raw.Slice(0, firstComma);
            var bidSpan = raw.Slice(firstComma + 1, secondComma - firstComma - 1);
            var askSpan = raw.Slice(secondComma + 1);

            // decimal.Parse has a Span overload — still no allocation
            return (
                symbolSpan.ToString(),              // only ONE allocation — the symbol string we need to keep
                decimal.Parse(bidSpan),             // no allocation
                decimal.Parse(askSpan)              // no allocation
            );
        }
    }
}
