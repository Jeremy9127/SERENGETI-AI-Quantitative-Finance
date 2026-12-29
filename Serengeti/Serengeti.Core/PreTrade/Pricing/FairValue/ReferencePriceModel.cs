using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Serengeti.Core.PreTrade.Pricing.FairValue
{
    public sealed class ReferencePriceModel : IFairValueModel
    {
        public ReferencePriceModel() 
        { 
            
        }
        public decimal Calculate(PricingContext context)
        {
            if(context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            if(context.Reference == null)
            {
                throw new ArgumentException("Reference price is missing", nameof(context));
            }
            return context.Reference.Price;

        }
    }
}
