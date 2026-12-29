using System;
using System.Collections.Generic;
using System.Text;
using Serengeti.Core.Bank1Core;

namespace Serengeti.Core.PreTrade.MarketData
{
    public sealed class ReferencePrice
    {
        public Instrument Instrument { get; }
        public decimal Price { get; }
        public DateTimeOffset Timestamp { get; }

    public ReferencePrice(Instrument instrument, decimal price, DateTimeOffset timestamp)
        {
            if (instrument == null)
            {
                throw new ArgumentNullException(nameof(instrument));
            }
            if (price <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price));
            }
            Instrument = instrument;
            Price = price;
            Timestamp = timestamp;


        }
    }
}
