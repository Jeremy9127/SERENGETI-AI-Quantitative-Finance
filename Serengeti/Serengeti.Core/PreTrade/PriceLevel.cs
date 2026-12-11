using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.PreTrade
{
    public class PriceLevel
    {
        public decimal Price { get; }
        public int Quantity { get; }

        public PriceLevel(decimal price, int quantity)
        {
            if (price > 0 && quantity >= 0) 
            {
                Price = price;
                Quantity = quantity;
            }
            else
            {
                if (quantity < 0)
                {
                    
                    throw new ArgumentOutOfRangeException(nameof(quantity), "quantity is negative");

                }
                if (price <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(price),"price in négative");
                }
            }
           
        }
    }
}
