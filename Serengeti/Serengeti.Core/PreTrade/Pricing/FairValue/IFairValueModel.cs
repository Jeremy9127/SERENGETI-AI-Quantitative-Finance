using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.FairValue
{
    public interface IFairValueModel
    {
        decimal Calculate(PricingContext context);
    }
}
