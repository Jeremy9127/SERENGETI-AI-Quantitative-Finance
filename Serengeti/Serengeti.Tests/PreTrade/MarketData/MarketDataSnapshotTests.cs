using System;
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Xunit;

namespace Serengeti.Tests.MarketData
{
    public class MarketDataSnapshotTests
    {
        private readonly Instrument instrument =
            new Instrument("TTE", "FR0000120271");

        private readonly DateTimeOffset timestamp =
            DateTimeOffset.UtcNow;

        [Fact]
        public void Constructor_ValidSnapshot_InitializesProperties()
        {
            MarketDataSnapshot snapshot = new MarketDataSnapshot(
                "Marketplace1", instrument, timestamp,
                99m, 101m, 500, 300);

            Assert.Equal("Marketplace1", snapshot.MarketplaceID);
            Assert.Equal(instrument, snapshot.Instrument);
            Assert.Equal(timestamp, snapshot.Timestamp);
            Assert.Equal(99m, snapshot.BestBid);
            Assert.Equal(101m, snapshot.BestAsk);
            Assert.Equal(500, snapshot.BidQuantity);
            Assert.Equal(300, snapshot.AskQuantity);
        }

        [Fact]
        public void Constructor_EqualBidAndAsk_IsValid()
        {
            MarketDataSnapshot snapshot = new MarketDataSnapshot(
                "Marketplace1", instrument, timestamp,
                100m, 100m, 500, 300);

            Assert.Equal(snapshot.BestBid, snapshot.BestAsk);
        }

        [Fact]
        public void Constructor_EmptyMarket_IsValid()
        {
            MarketDataSnapshot snapshot = new MarketDataSnapshot(
                "Marketplace1", instrument, timestamp,
                null, null, 0, 0);

            Assert.Null(snapshot.BestBid);
            Assert.Null(snapshot.BestAsk);
            Assert.Equal(0, snapshot.BidQuantity);
            Assert.Equal(0, snapshot.AskQuantity);
        }

        [Fact]
        public void Constructor_OnlyBid_IsValid()
        {
            MarketDataSnapshot snapshot = new MarketDataSnapshot(
                "Marketplace1", instrument, timestamp,
                99m, null, 500, 0);

            Assert.Equal(99m, snapshot.BestBid);
            Assert.Null(snapshot.BestAsk);
            Assert.Equal(500, snapshot.BidQuantity);
            Assert.Equal(0, snapshot.AskQuantity);
        }

        [Fact]
        public void Constructor_OnlyAsk_IsValid()
        {
            MarketDataSnapshot snapshot = new MarketDataSnapshot(
                "Marketplace1", instrument, timestamp,
                null, 101m, 0, 300);

            Assert.Null(snapshot.BestBid);
            Assert.Equal(101m, snapshot.BestAsk);
            Assert.Equal(0, snapshot.BidQuantity);
            Assert.Equal(300, snapshot.AskQuantity);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_InvalidMarketplaceId_ThrowsException(
            string? marketplaceId)
        {
            Assert.Throws<ArgumentException>(() =>
                new MarketDataSnapshot(
                    marketplaceId!, instrument, timestamp,
                    99m, 101m, 500, 300));
        }

        [Fact]
        public void Constructor_NullInstrument_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new MarketDataSnapshot(
                    "Marketplace1", null!, timestamp,
                    99m, 101m, 500, 300));
        }

        [Theory]
        [InlineData(-99, 101)]
        [InlineData(0, 101)]
        [InlineData(99, -101)]
        [InlineData(99, 0)]
        public void Constructor_InvalidPrice_ThrowsException(
            int bestBid, int bestAsk)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new MarketDataSnapshot(
                    "Marketplace1", instrument, timestamp,
                    bestBid, bestAsk, 500, 300));
        }

        [Theory]
        [InlineData(-500, 300)]
        [InlineData(500, -300)]
        [InlineData(-500, -300)]
        public void Constructor_NegativeQuantity_ThrowsException(
            int bidQuantity, int askQuantity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new MarketDataSnapshot(
                    "Marketplace1", instrument, timestamp,
                    99m, 101m, bidQuantity, askQuantity));
        }

        [Fact]
        public void Constructor_BidGreaterThanAsk_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                new MarketDataSnapshot(
                    "Marketplace1", instrument, timestamp,
                    102m, 101m, 500, 300));
        }

        [Theory]
        [InlineData(null, 101, 500, 300)]
        [InlineData(99, null, 500, 300)]
        [InlineData(null, null, 500, 300)]
        public void Constructor_MissingPriceWithPositiveQuantity_ThrowsException(
            int? bestBid, int? bestAsk,
            int bidQuantity, int askQuantity)
        {
            Assert.Throws<ArgumentException>(() =>
                new MarketDataSnapshot(
                    "Marketplace1", instrument, timestamp,
                    bestBid, bestAsk, bidQuantity, askQuantity));
        }

        [Theory]
        [InlineData(99, 101, 0, 300)]
        [InlineData(99, 101, 500, 0)]
        [InlineData(99, 101, 0, 0)]
        public void Constructor_PriceWithZeroQuantity_ThrowsException(
            int bestBid, int bestAsk,
            int bidQuantity, int askQuantity)
        {
            Assert.Throws<ArgumentException>(() =>
                new MarketDataSnapshot(
                    "Marketplace1", instrument, timestamp,
                    bestBid, bestAsk, bidQuantity, askQuantity));
        }
    }
}