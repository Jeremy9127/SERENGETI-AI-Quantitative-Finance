using System;
using Xunit;
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing.FairValue;

namespace Serengeti.Tests.PreTrade.Pricing.FairValue
{
    public class MicroPriceModelTests
    {
        private readonly Instrument instrument =
            new Instrument("TTE", "FR0000120271");

        private readonly DateTimeOffset timestamp =
            DateTimeOffset.UtcNow;

        [Fact]
        public void Calculate_BalancedMarket_ReturnsMidPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 500);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(100m, result);
        }

        [Fact]
        public void Calculate_BuyingPressure_ReturnsHigherPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 900, 100);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(100.8m, result);
        }

        [Fact]
        public void Calculate_SellingPressure_ReturnsLowerPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 100, 900);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(99.2m, result);
        }

        [Fact]
        public void Calculate_ModerateImbalance_ReturnsCorrectPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 700, 300);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(100.4m, result);
        }

        [Fact]
        public void Calculate_LockedMarket_ReturnsSamePrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                100m, 100m, 900, 100);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(100m, result);
        }

        [Fact]
        public void Calculate_DifferentPrices_ReturnsCorrectPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                60m, 62m, 300, 100);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(61.5m, result);
        }

        [Fact]
        public void Calculate_NullMarket_ThrowsArgumentNullException()
        {
            MicropriceModel model = new MicropriceModel();

            Assert.Throws<ArgumentNullException>(() =>
                model.Calculate(null!));
        }

        [Fact]
        public void Calculate_MissingBid_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                null, 101m, 0, 500);

            MicropriceModel model = new MicropriceModel();

            Assert.Throws<ArgumentException>(() =>
                model.Calculate(market));
        }

        [Fact]
        public void Calculate_MissingAsk_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, null, 500, 0);

            MicropriceModel model = new MicropriceModel();

            Assert.Throws<ArgumentException>(() =>
                model.Calculate(market));
        }

        [Fact]
        public void Calculate_EmptyMarket_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                null, null, 0, 0);

            MicropriceModel model = new MicropriceModel();

            Assert.Throws<ArgumentException>(() =>
                model.Calculate(market));
        }

        [Fact]
        public void Calculate_LargeQuantities_DoesNotOverflow()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, int.MaxValue, int.MaxValue);

            MicropriceModel model = new MicropriceModel();

            decimal result = model.Calculate(market);

            Assert.Equal(100m, result);
        }

        [Fact]
        public void Calculate_MultipleMarketplaces_ReturnsIndependentPrices()
        {
            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 900, 100);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp,
                99m, 101m, 100, 900);

            MicropriceModel model = new MicropriceModel();

            decimal result1 = model.Calculate(market1);
            decimal result2 = model.Calculate(market2);

            Assert.Equal(100.8m, result1);
            Assert.Equal(99.2m, result2);
        }
    }
}