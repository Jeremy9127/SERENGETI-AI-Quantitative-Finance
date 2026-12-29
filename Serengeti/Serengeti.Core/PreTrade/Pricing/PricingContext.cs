using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing
{
    public class PricingContext
    {
        public MarketDataSnapshot Market { get; }
        public ReferencePrice? Reference { get; }

    public PricingContext(MarketDataSnapshot market, ReferencePrice? reference = null)
        {
            if(market == null)
            {
                throw new ArgumentNullException(nameof(market));
            }
            if(reference != null && reference.Instrument.Isin != market.Instrument.Isin)
            {
                throw new ArgumentException("It's not the same Isin ");
            }
            Market = market;
            Reference = reference;
        }
    
    }
}
