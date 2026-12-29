using System;
using Xunit;
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;

namespace Serengeti.Tests.PreTrade.Pricing
{
    public class PricingContextTests
    {
        private readonly Instrument instrument =
            new Instrument("TTE", "FR0000120271");

        private readonly Instrument instrument2 =
            new Instrument("LVMH", "FR0000121014");

        private readonly DateTimeOffset timestamp =
            DateTimeOffset.UtcNow;

        [Fact]
        public void Constructor_ValidInputs_InitializesProperties()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            ReferencePrice reference = new ReferencePrice(
                instrument, 102m, timestamp);

            PricingContext context = new PricingContext(
                market, reference);

            Assert.Same(market, context.Market);
            Assert.Same(reference, context.Reference);
        }

        [Fact]
        public void Constructor_NullMarket_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new PricingContext(null!));
        }

        [Fact]
        public void Constructor_WithoutReference_IsValid()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            PricingContext context = new PricingContext(market);

            Assert.Same(market, context.Market);
            Assert.Null(context.Reference);
        }

        [Fact]
        public void Constructor_NullReference_IsValid()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            PricingContext context = new PricingContext(
                market, null);

            Assert.Null(context.Reference);
        }

        [Fact]
        public void Constructor_DifferentIsin_ThrowsArgumentException()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            ReferencePrice reference = new ReferencePrice(
                instrument2, 600m, timestamp);

            Assert.Throws<ArgumentException>(() =>
                new PricingContext(market, reference));
        }

        [Fact]
        public void Constructor_SameIsinDifferentInstances_IsValid()
        {
            Instrument sameInstrument = new Instrument(
                "TTE", "FR0000120271");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            ReferencePrice reference = new ReferencePrice(
                sameInstrument, 102m, timestamp);

            PricingContext context = new PricingContext(
                market, reference);

            Assert.Same(reference, context.Reference);
        }

        [Fact]
        public void Constructor_EmptyMarketWithReference_IsValid()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                null, null, 0, 0);

            ReferencePrice reference = new ReferencePrice(
                instrument, 100m, timestamp);

            PricingContext context = new PricingContext(
                market, reference);

            Assert.Null(context.Market.BestBid);
            Assert.Null(context.Market.BestAsk);
            Assert.Same(reference, context.Reference);
        }

        [Fact]
        public void Constructor_DifferentTimestamps_IsValid()
        {
            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            ReferencePrice reference = new ReferencePrice(
                instrument, 100m, timestamp.AddSeconds(-5));

            PricingContext context = new PricingContext(
                market, reference);

            Assert.Same(market, context.Market);
            Assert.Same(reference, context.Reference);
        }
    }
}