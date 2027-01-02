using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.Spread
{
    public sealed class FixedSpreadModel:ISpreadModel
    {
        private readonly decimal _spreadBps;
        public FixedSpreadModel(decimal _spreadBps)
        {
            if (_spreadBps <= 0 || _spreadBps >= 20000)
            {
                throw new ArgumentOutOfRangeException(nameof(_spreadBps));
            }
            this._spreadBps = _spreadBps;
        }

        public decimal Calculate(decimal fairValue, PricingContext context)
        {
            if(context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            if(fairValue <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fairValue));
            }
            return fairValue * (this._spreadBps) / 10000;
        }
    }
}
