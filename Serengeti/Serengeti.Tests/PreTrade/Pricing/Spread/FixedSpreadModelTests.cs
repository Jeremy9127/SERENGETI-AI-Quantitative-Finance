
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;
using Serengeti.Core.PreTrade.Pricing.Spread;
using Xunit;

namespace Serengeti.Tests.PreTrade.Pricing.Spread
{
    public class FixedSpreadModelTests
    {
        private readonly Instrument instrument = new Instrument("TTE", "FR0000120271");
        private readonly DateTimeOffset timestamp = DateTimeOffset.UtcNow;

        [Theory]
        [InlineData(100, 40, 0.4)]
        [InlineData(50, 40, 0.2)]
        [InlineData(500, 40, 2)]
        [InlineData(100, 20, 0.2)]
        [InlineData(100, 100, 1)]
        [InlineData(100.16, 40, 0.40064)]
        public void Calculate_ValidInputs_ReturnsCorrectSpread(
            decimal fairValue, decimal spreadBps, decimal expectedSpread)
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            FixedSpreadModel model = new FixedSpreadModel(spreadBps);

            Assert.Equal(expectedSpread, model.Calculate(fairValue, context));
        }

        [Theory]
        [InlineData(-40)]
        [InlineData(0)]
        [InlineData(20000)]
        [InlineData(25000)]
        public void Constructor_InvalidSpreadBps_ThrowsArgumentOutOfRangeException(
            decimal spreadBps)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new FixedSpreadModel(spreadBps));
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

            FixedSpreadModel model = new FixedSpreadModel(40m);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => model.Calculate(fairValue, context));
        }

        [Fact]
        public void Calculate_NullContext_ThrowsArgumentNullException()
        {
            FixedSpreadModel model = new FixedSpreadModel(40m);

            Assert.Throws<ArgumentNullException>(
                () => model.Calculate(100m, null!));
        }

        [Fact]
        public void Calculate_EmptyMarket_ReturnsCorrectSpread()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, null, 0, 0);

            PricingContext context = new PricingContext(market);

            FixedSpreadModel model = new FixedSpreadModel(40m);

            Assert.Equal(0.4m, model.Calculate(100m, context));
        }

        [Fact]
        public void Calculate_DifferentMarketplaces_ReturnsSameSpread()
        {
            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 95m, 105m, 300, 500);

            PricingContext context1 = new PricingContext(market1);
            PricingContext context2 = new PricingContext(market2);

            FixedSpreadModel model = new FixedSpreadModel(40m);

            Assert.Equal(0.4m, model.Calculate(100m, context1));
            Assert.Equal(0.4m, model.Calculate(100m, context2));
        }

        [Theory]
        [InlineData(0.01)]
        [InlineData(19999.99)]
        public void Constructor_ValidBoundarySpreadBps_DoesNotThrow(
            decimal spreadBps)
        {
            FixedSpreadModel model = new FixedSpreadModel(spreadBps);

            Assert.NotNull(model);
        }
    }
}
