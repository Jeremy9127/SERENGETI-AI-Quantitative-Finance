using Serengeti.Core.PreTrade;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Xunit;

namespace Serengeti.Tests.PreTrade
{
    
    public class PriceLevelTests
    {
        [Fact]
        public void Constructor_ValidInputs_InitializesProperties()
        {
            decimal price = 70.50m;
            int quant = 56;


            PriceLevel P1 = new(price, quant);

            Assert.Equal(price, P1.Price);
            Assert.Equal(quant, P1.Quantity);

        }
        [Fact]
        public void Constructor_NegativePrice_ThrowsException()
        {
            
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                decimal price = -50m;
                int quant = 56;

                PriceLevel p1 = new(price, quant);

            });
        }

        [Fact]
        public void Constructor_ZeroQuantity_IsValid()
        {
            decimal price = 40;
            int quant = 0;
            PriceLevel p2 = new(price, quant);
            Assert.Equal(price, p2.Price);
            Assert.Equal(quant,p2.Quantity);
            
        }
        [Fact]
        public void Constructor_ZeroPrice_ThrowsException()
        {

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                decimal price = 0m;
                int quant = 56;

                PriceLevel p1 = new(price, quant);

            });
        }

        [Fact]
        public void Constructor_NegativeQuantity_ThrowsException()
        {

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                decimal price = 50m;
                int quant = -4;

                PriceLevel p1 = new(price, quant);

            });
        }

    }
}
