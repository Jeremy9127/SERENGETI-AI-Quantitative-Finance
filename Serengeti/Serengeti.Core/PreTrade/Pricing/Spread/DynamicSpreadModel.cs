using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.Spread
{
    public sealed class DynamicSpreadModel:ISpreadModel
    {
        private readonly decimal _minSpreadBps;
        private readonly decimal _multiplier;
        public DynamicSpreadModel(decimal _minSpreadBps, decimal _multiplier)
        {
            if (_minSpreadBps <= 0 || _minSpreadBps >= 20000)
            {
                throw new ArgumentOutOfRangeException(nameof(_minSpreadBps));
            }
            if(_multiplier <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(_multiplier));
            }
            this._minSpreadBps = _minSpreadBps;
            this._multiplier = _multiplier;
        }
        public decimal Calculate(decimal fairValue, PricingContext context)
        {
            if (fairValue <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fairValue));
            }
            if(context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            if(context.Market.BestBid == null)
            {
                throw new ArgumentException(nameof(context.Market.BestBid));
            }
            if (context.Market.BestAsk == null)
            {
                throw new ArgumentException(nameof(context.Market.BestAsk));
            }
            decimal min_Spread = fairValue * _minSpreadBps / 10000;
            decimal market_Spread = context.Market.BestAsk.Value - context.Market.BestBid.Value;
            decimal adjusted_Spread = market_Spread * _multiplier;

            decimal final_Spread = decimal.Max(min_Spread, adjusted_Spread);

            if (final_Spread >= fairValue * 2) 
            {
                throw new ArgumentException("invalid final spread");
            }
            return final_Spread;

        }
    }
}
