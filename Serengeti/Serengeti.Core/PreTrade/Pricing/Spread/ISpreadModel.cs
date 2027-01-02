using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.Spread
{
    public interface ISpreadModel
    {
        public decimal Calculate(decimal fairValue, PricingContext context);
        
    }
}
