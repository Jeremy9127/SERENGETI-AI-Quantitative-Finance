using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.FairValue
{
    public interface IFairValueModel
    {
        public decimal Calculate(MarketDataSnapshot market);
    }
}
