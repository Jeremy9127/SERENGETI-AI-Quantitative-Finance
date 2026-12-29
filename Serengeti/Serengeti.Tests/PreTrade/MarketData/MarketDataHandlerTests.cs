using System;
using System.Collections.Generic;
using Xunit;
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;

namespace Serengeti.Tests.PreTrade.MarketData
{
    public class MarketDataHandlerTests
    {
        private readonly Instrument instrument =
            new Instrument("TTE", "FR0000120271");

        private readonly Instrument instrument2 =
            new Instrument("LVMH", "FR0000121014");

        private readonly DateTimeOffset timestamp =
            DateTimeOffset.UtcNow;

        [Fact]
        public void Constructor_InitializesEmptyDictionary()
        {
            MarketDataHandler handler = new MarketDataHandler();

            Assert.Empty(handler.GetAllSnapshots());
        }

        [Fact]
        public void UpdateMarketData_NewSnapshot_AddsSnapshot()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            handler.UpdateMarketData(market);

            Assert.Single(handler.GetAllSnapshots());

            Assert.Same(market,
                handler.GetLatestSnapshot("Market1", instrument));
        }

        [Fact]
        public void UpdateMarketData_NullSnapshot_ThrowsException()
        {
            MarketDataHandler handler = new MarketDataHandler();

            Assert.Throws<ArgumentNullException>(() =>
                handler.UpdateMarketData(null!));
        }

        [Fact]
        public void UpdateMarketData_NewerSnapshot_ReplacesOldSnapshot()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot oldMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot newMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp.AddSeconds(5),
                100m, 102m, 600, 400);

            handler.UpdateMarketData(oldMarket);
            handler.UpdateMarketData(newMarket);

            Assert.Single(handler.GetAllSnapshots());

            Assert.Same(newMarket,
                handler.GetLatestSnapshot("Market1", instrument));
        }

        [Fact]
        public void UpdateMarketData_OlderSnapshot_IsIgnored()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot newMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                100m, 102m, 600, 400);

            MarketDataSnapshot oldMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp.AddSeconds(-5),
                99m, 101m, 500, 300);

            handler.UpdateMarketData(newMarket);
            handler.UpdateMarketData(oldMarket);

            Assert.Single(handler.GetAllSnapshots());

            Assert.Same(newMarket,
                handler.GetLatestSnapshot("Market1", instrument));
        }

        [Fact]
        public void UpdateMarketData_SameTimestamp_ReplacesSnapshot()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                100m, 102m, 600, 400);

            handler.UpdateMarketData(market1);
            handler.UpdateMarketData(market2);

            Assert.Single(handler.GetAllSnapshots());

            Assert.Same(market2,
                handler.GetLatestSnapshot("Market1", instrument));
        }

        [Fact]
        public void UpdateMarketData_SameInstrumentDifferentMarketplaces()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp,
                102m, 104m, 600, 400);

            handler.UpdateMarketData(market1);
            handler.UpdateMarketData(market2);

            Assert.Equal(2, handler.GetAllSnapshots().Count);

            Assert.Same(market1,
                handler.GetLatestSnapshot("Market1", instrument));

            Assert.Same(market2,
                handler.GetLatestSnapshot("Market2", instrument));
        }

        [Fact]
        public void UpdateMarketData_DifferentInstrumentsSameMarketplace()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market1", instrument2, timestamp,
                600m, 602m, 200, 300);

            handler.UpdateMarketData(market1);
            handler.UpdateMarketData(market2);

            Assert.Equal(2, handler.GetAllSnapshots().Count);

            Assert.Same(market1,
                handler.GetLatestSnapshot("Market1", instrument));

            Assert.Same(market2,
                handler.GetLatestSnapshot("Market1", instrument2));
        }

        [Fact]
        public void UpdateMarketData_SameIsinDifferentInstrumentInstances()
        {
            MarketDataHandler handler = new MarketDataHandler();

            Instrument sameInstrument = new Instrument(
                "TTE", "FR0000120271");

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market1", sameInstrument, timestamp.AddSeconds(5),
                100m, 102m, 600, 400);

            handler.UpdateMarketData(market1);
            handler.UpdateMarketData(market2);

            Assert.Single(handler.GetAllSnapshots());

            Assert.Same(market2,
                handler.GetLatestSnapshot("Market1", instrument));
        }

        [Fact]
        public void GetLatestSnapshot_EmptyDictionary_ReturnsNull()
        {
            MarketDataHandler handler = new MarketDataHandler();

            Assert.Null(
                handler.GetLatestSnapshot("Market1", instrument));
        }

        [Fact]
        public void GetLatestSnapshot_UnknownMarketplace_ReturnsNull()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            handler.UpdateMarketData(market);

            Assert.Null(
                handler.GetLatestSnapshot("Market2", instrument));
        }

        [Fact]
        public void GetLatestSnapshot_UnknownInstrument_ReturnsNull()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            handler.UpdateMarketData(market);

            Assert.Null(
                handler.GetLatestSnapshot("Market1", instrument2));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void GetLatestSnapshot_InvalidMarketplace_ThrowsException(
            string? marketplaceId)
        {
            MarketDataHandler handler = new MarketDataHandler();

            Assert.Throws<ArgumentException>(() =>
                handler.GetLatestSnapshot(marketplaceId!, instrument));
        }

        [Fact]
        public void GetLatestSnapshot_NullInstrument_ThrowsException()
        {
            MarketDataHandler handler = new MarketDataHandler();

            Assert.Throws<ArgumentNullException>(() =>
                handler.GetLatestSnapshot("Market1", null!));
        }

        [Fact]
        public void GetAllSnapshots_ReturnsAllStoredSnapshots()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp,
                102m, 104m, 600, 400);

            MarketDataSnapshot market3 = new MarketDataSnapshot(
                "Market1", instrument2, timestamp,
                600m, 602m, 200, 300);

            handler.UpdateMarketData(market1);
            handler.UpdateMarketData(market2);
            handler.UpdateMarketData(market3);

            IReadOnlyCollection<MarketDataSnapshot> snapshots =
                handler.GetAllSnapshots();

            Assert.Equal(3, snapshots.Count);
            Assert.Contains(market1, snapshots);
            Assert.Contains(market2, snapshots);
            Assert.Contains(market3, snapshots);
        }

        [Fact]
        public void GetAllSnapshots_ReturnsIndependentCollection()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            handler.UpdateMarketData(market);

            IReadOnlyCollection<MarketDataSnapshot> snapshots =
                handler.GetAllSnapshots();

            handler.Clear();

            Assert.Single(snapshots);
            Assert.Empty(handler.GetAllSnapshots());
        }

        [Fact]
        public void Clear_RemovesAllSnapshots()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp,
                102m, 104m, 600, 400);

            handler.UpdateMarketData(market1);
            handler.UpdateMarketData(market2);

            handler.Clear();

            Assert.Empty(handler.GetAllSnapshots());

            Assert.Null(
                handler.GetLatestSnapshot("Market1", instrument));

            Assert.Null(
                handler.GetLatestSnapshot("Market2", instrument));
        }

        [Fact]
        public void Clear_EmptyDictionary_DoesNotThrow()
        {
            MarketDataHandler handler = new MarketDataHandler();

            handler.Clear();

            Assert.Empty(handler.GetAllSnapshots());
        }

        [Fact]
        public void UpdateMarketData_AfterClear_AddsNewSnapshot()
        {
            MarketDataHandler handler = new MarketDataHandler();

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            handler.UpdateMarketData(market);
            handler.Clear();
            handler.UpdateMarketData(market);

            Assert.Single(handler.GetAllSnapshots());

            Assert.Same(market,
                handler.GetLatestSnapshot("Market1", instrument));
        }
    }
}