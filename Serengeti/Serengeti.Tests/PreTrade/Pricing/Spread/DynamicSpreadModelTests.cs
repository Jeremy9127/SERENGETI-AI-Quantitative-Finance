
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;
using Serengeti.Core.PreTrade.Pricing.Spread;
using Xunit;

namespace Serengeti.Tests.PreTrade.Pricing.Spread
{
    public class DynamicSpreadModelTests
    {
        private readonly Instrument instrument = new Instrument("TTE", "FR0000120271");
        private readonly DateTimeOffset timestamp = DateTimeOffset.UtcNow;

        [Theory]
        [InlineData(99.9, 100.1, 0.4)]
        [InlineData(99.5, 100.5, 0.5)]
        [InlineData(98, 102, 2)]
        [InlineData(100, 100, 0.4)]
        [InlineData(99, 101, 1)]
        public void Calculate_ValidMarket_ReturnsCorrectSpread(
            decimal bid, decimal ask, decimal expectedSpread)
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, bid, ask, 500, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Equal(expectedSpread, model.Calculate(100m, context));
        }

        [Theory]
        [InlineData(-40)]
        [InlineData(0)]
        [InlineData(20000)]
        [InlineData(25000)]
        public void Constructor_InvalidMinSpreadBps_ThrowsArgumentOutOfRangeException(
            decimal minSpreadBps)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new DynamicSpreadModel(minSpreadBps, 0.5m));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-0.5)]
        public void Constructor_InvalidMultiplier_ThrowsArgumentOutOfRangeException(
            decimal multiplier)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new DynamicSpreadModel(40m, multiplier));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Calculate_InvalidFairValue_ThrowsArgumentOutOfRangeException(
            decimal fairValue)
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => model.Calculate(fairValue, context));
        }

        [Fact]
        public void Calculate_NullContext_ThrowsArgumentNullException()
        {
            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Throws<ArgumentNullException>(
                () => model.Calculate(100m, null!));
        }

        [Fact]
        public void Calculate_MissingBid_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, 101m, 0, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Throws<ArgumentException>(
                () => model.Calculate(100m, context));
        }

        [Fact]
        public void Calculate_MissingAsk_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, null, 500, 0);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Throws<ArgumentException>(
                () => model.Calculate(100m, context));
        }

        [Fact]
        public void Calculate_EmptyMarket_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, null, 0, 0);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Throws<ArgumentException>(
                () => model.Calculate(100m, context));
        }

        [Theory]
        [InlineData(100)]
        [InlineData(125)]
        public void Calculate_ExcessiveFinalSpread_ThrowsArgumentException(
            decimal multiplier)
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, multiplier);

            Assert.Throws<ArgumentException>(
                () => model.Calculate(100m, context));
        }

        [Fact]
        public void Calculate_SpreadBelowUpperLimit_ReturnsCorrectSpread()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 99.5m);

            Assert.Equal(199m, model.Calculate(100m, context));
        }

        [Fact]
        public void Calculate_DifferentMarketplaces_ReturnsDifferentSpreads()
        {
            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99.9m, 100.1m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 98m, 102m, 500, 300);

            PricingContext context1 = new PricingContext(market1);
            PricingContext context2 = new PricingContext(market2);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Equal(0.4m, model.Calculate(100m, context1));
            Assert.Equal(2m, model.Calculate(100m, context2));
        }

        [Fact]
        public void Calculate_DifferentFairValues_UpdatesMinimumSpread()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99.9m, 100.1m, 500, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model = new DynamicSpreadModel(40m, 0.5m);

            Assert.Equal(0.4m, model.Calculate(100m, context));
            Assert.Equal(0.8m, model.Calculate(200m, context));
        }

        [Fact]
        public void Calculate_DifferentMultipliers_ReturnsDifferentSpreads()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            DynamicSpreadModel model1 = new DynamicSpreadModel(40m, 0.5m);
            DynamicSpreadModel model2 = new DynamicSpreadModel(40m, 1.5m);

            Assert.Equal(1m, model1.Calculate(100m, context));
            Assert.Equal(3m, model2.Calculate(100m, context));
        }
    }
}
