using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.FairValue
{
    public sealed class MicropriceModel : IFairValueModel
    {
        public MicropriceModel()
        {

        }

        public decimal Calculate(MarketDataSnapshot market)
        {
            if (market == null)
            {
                throw new ArgumentNullException(nameof(market));
            }
            if (!market.BestBid.HasValue)
            {
                throw new ArgumentException("invalid Bid");
            }
            if (!market.BestAsk.HasValue)
            {
                throw new ArgumentException("invalid Ask");
            }

            decimal total_quantities = (decimal)market.BidQuantity + market.AskQuantity;

            return ((market.BestBid.Value * market.AskQuantity) + (market.BestAsk.Value * market.BidQuantity)) / total_quantities;
        }
    }
}
