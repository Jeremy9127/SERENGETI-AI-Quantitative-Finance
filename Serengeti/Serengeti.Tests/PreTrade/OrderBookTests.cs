using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade;
using Serengeti.Core.Trade;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Serengeti.Tests.PreTrade
{
    public class OrderBookTests
    {
        [Fact]
        public void Constructor_ValidParameters()
        {
            
            Instrument instrument = new Instrument("AAPL", "US0378331005");

            
            OrderBook orderBook = new OrderBook("MARKET1", instrument);


            
            Assert.Equal("MARKET1", orderBook.MarketplaceID);
            Assert.Same(instrument, orderBook.instrument);
            Assert.Null(orderBook.BestBid());
            Assert.Null(orderBook.BestAsk());
        }
        [Fact]
        public void Constructor_InvalidMarketPlaceID()
        {
            Instrument instrument = new Instrument("AAPL", "1123445");


            Assert.Throws<ArgumentException>(() =>
                new OrderBook("", instrument));
        }
        [Fact]
        public void ConstructorNullInstrument()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new OrderBook("MARKET1", null!));
        }
        [Fact]
        public void UpdatePriceLevel_AddBid()
        {
            Instrument instrument = new Instrument("AAPL", "US0378331005");
            OrderBook orderBook = new OrderBook("MARKET1", instrument);

            PriceLevel pricelevel = new PriceLevel(100m, 50);

            orderBook.Update_PriceLevel(Side.Buy, pricelevel);

            Assert.NotNull(orderBook.BestBid());
            Assert.Equal(100m, orderBook.BestBid().Price);
            Assert.Equal(50, orderBook.BestBid().Quantity);
            Assert.Null(orderBook.BestAsk());

        }
        [Fact]
        public void UpdatePriceLevel_AddAsk()
        {
            Instrument instrument = new Instrument("AAPL", "US0378331005");
            OrderBook orderBook = new OrderBook("MARKET1", instrument);

            PriceLevel pricelevel = new PriceLevel(105m, 30);

            orderBook.Update_PriceLevel(Side.Sell, pricelevel);

            Assert.NotNull(orderBook.BestAsk());
            Assert.Equal(105m, orderBook.BestAsk().Price);
            Assert.Equal(30, orderBook.BestAsk().Quantity);
            Assert.Null(orderBook.BestBid());

        }
    }
}
