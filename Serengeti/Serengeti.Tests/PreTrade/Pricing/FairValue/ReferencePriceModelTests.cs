
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;
using Serengeti.Core.PreTrade.Pricing.FairValue;
using Xunit;

namespace Serengeti.Tests.PreTrade.Pricing.FairValue
{
    public class ReferencePriceModelTests
    {
        private readonly Instrument instrument = new Instrument("TTE", "FR0000120271");
        private readonly DateTimeOffset timestamp = DateTimeOffset.UtcNow;
        private readonly ReferencePriceModel model = new ReferencePriceModel();

        [Fact]
        public void Calculate_ValidContext_ReturnsReferencePrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            ReferencePrice reference = new ReferencePrice(
                instrument, 102m, timestamp);

            PricingContext context = new PricingContext(market, reference);

            Assert.Equal(102m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_NullContext_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => model.Calculate(null!));
        }

        [Fact]
        public void Calculate_MissingReference_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            Assert.Throws<ArgumentException>(() => model.Calculate(context));
        }

        [Fact]
        public void Calculate_EmptyMarket_ReturnsReferencePrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, null, 0, 0);

            ReferencePrice reference = new ReferencePrice(
                instrument, 102m, timestamp);

            PricingContext context = new PricingContext(market, reference);

            Assert.Equal(102m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_MissingBid_ReturnsReferencePrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, null, 101m, 0, 300);

            ReferencePrice reference = new ReferencePrice(
                instrument, 102m, timestamp);

            PricingContext context = new PricingContext(market, reference);

            Assert.Equal(102m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_MissingAsk_ReturnsReferencePrice()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, null, 500, 0);

            ReferencePrice reference = new ReferencePrice(
                instrument, 102m, timestamp);

            PricingContext context = new PricingContext(market, reference);

            Assert.Equal(102m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_DecimalPrice_PreservesPrecision()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            ReferencePrice reference = new ReferencePrice(
                instrument, 100.12345678m, timestamp);

            PricingContext context = new PricingContext(market, reference);

            Assert.Equal(100.12345678m, model.Calculate(context));
        }

        [Fact]
        public void Calculate_MultipleMarketplaces_ReturnsReferencePrice()
        {
            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 102m, 104m, 300, 500);

            ReferencePrice reference = new ReferencePrice(
                instrument, 102m, timestamp);

            PricingContext context1 = new PricingContext(market1, reference);
            PricingContext context2 = new PricingContext(market2, reference);

            Assert.Equal(102m, model.Calculate(context1));
            Assert.Equal(102m, model.Calculate(context2));
        }
    }
}
