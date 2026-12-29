
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;
using Serengeti.Core.PreTrade.Pricing.FairValue;
using Xunit;

namespace Serengeti.Tests.Pricing.FairValue
{
    public class MidPriceModelTests
    {
        private readonly Instrument instrument = new Instrument("TTE", "FR0000120271");
        private readonly DateTimeOffset timestamp = DateTimeOffset.UtcNow;
        private readonly MidPriceModel model = new MidPriceModel();

        [Fact]
        public void Calculate_ValidMarket_ReturnsMidPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99.8m, 100.2m, 500, 300);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_WideSpread_ReturnsMidPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 95m, 105m, 500, 300);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_LockedMarket_ReturnsMidPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 100m, 100m, 500, 300);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_UnbalancedQuantities_ReturnsMidPrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 900, 100);

            PricingContext context = new PricingContext(market);

            Assert.Equal(100m, model.Calculate(context));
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
        public void Calculate_MultipleMarkets_ReturnsCorrectMidPrices()
        {
            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 101m, 103m, 500, 300);

            PricingContext context1 = new PricingContext(market1);
            PricingContext context2 = new PricingContext(market2);

            Assert.Equal(100m, model.Calculate(context1));
            Assert.Equal(102m, model.Calculate(context2));
        }
    }
}
