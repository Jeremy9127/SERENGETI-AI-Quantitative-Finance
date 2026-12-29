
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;
using Serengeti.Core.PreTrade.Pricing.FairValue;
using Xunit;

namespace Serengeti.Tests.PreTrade.Pricing.FairValue
{
    public class MicroPriceModelTests
    {
        private readonly Instrument instrument = new Instrument("TTE", "FR0000120271");
        private readonly DateTimeOffset timestamp = DateTimeOffset.UtcNow;
        private readonly MicropriceModel model = new MicropriceModel();

        [Fact]
        public void Calculate_BalancedMarket_ReturnsMidPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 500);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_BuyingPressure_ReturnsHigherPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 900, 100);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100.8m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_SellingPressure_ReturnsLowerPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 100, 900);

            PricingContext context = new PricingContext(market);

            Assert.Equal(99.2m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_ModerateImbalance_ReturnsCorrectPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 700, 300);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100.4m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_LockedMarket_ReturnsSamePrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 100m, 100m, 900, 100);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_DifferentPrices_ReturnsCorrectPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 60m, 62m, 300, 100);

            PricingContext context = new PricingContext(market);

            Assert.Equal(61.5m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_NullContext_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => model.Calculate(null!));
        }

        [Fact]
        public void Calculate_MissingBid_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, 101m, 0, 300);

            PricingContext context = new PricingContext(market);

            Assert.Throws<ArgumentException>(() => model.Calculate(context));
        }

        [Fact]
        public void Calculate_MissingAsk_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, null, 500, 0);

            PricingContext context = new PricingContext(market);

            Assert.Throws<ArgumentException>(() => model.Calculate(context));
        }

        [Fact]
        public void Calculate_EmptyMarket_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, null, 0, 0);

            PricingContext context = new PricingContext(market);

            Assert.Throws<ArgumentException>(() => model.Calculate(context));
        }

        [Fact]
        public void Calculate_LargeQuantities_DoesNotOverflow()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m,
                int.MaxValue, int.MaxValue);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_MultipleMarketplaces_ReturnsIndependentPrices()
        {
            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 900, 100);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 99m, 101m, 100, 900);

            PricingContext context1 = new PricingContext(market1);
            PricingContext context2 = new PricingContext(market2);

            Assert.Equal(100.8m, model.Calculate(context1));
            Assert.Equal(99.2m, model.Calculate(context2));
        }
    }
}
