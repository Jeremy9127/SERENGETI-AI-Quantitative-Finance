using Serengeti.Core.PreTrade;
using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.FairValue
{
    public sealed class MidPriceModel : IFairValueModel
    {
        public MidPriceModel()
        {
        }
        public decimal Calculate(PricingContext context)
        {
            if(context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            MarketDataSnapshot market = context.Market;
            if (!market.BestBid.HasValue)
            {
                throw new ArgumentException("invalid Bid");
            }
            if (!market.BestAsk.HasValue)
            {
                throw new ArgumentException("invalid Ask");
            }
            return (market.BestBid.Value + market.BestAsk.Value) / 2;
        }
    }
}
