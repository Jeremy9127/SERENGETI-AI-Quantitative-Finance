using System;
using Xunit;
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;

namespace Serengeti.Tests.PreTrade.MarketData
{
    public class ReferencePriceTests
    {
        private readonly Instrument instrument =
            new Instrument("TTE", "FR0000120271");

        private readonly DateTimeOffset timestamp =
            DateTimeOffset.UtcNow;

        [Fact]
        public void Constructor_ValidInputs_InitializesProperties()
        {
            ReferencePrice reference = new ReferencePrice(
                instrument, 100m, timestamp);

            Assert.Same(instrument, reference.Instrument);
            Assert.Equal(100m, reference.Price);
            Assert.Equal(timestamp, reference.Timestamp);
        }

        [Fact]
        public void Constructor_NullInstrument_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ReferencePrice(null!, 100m, timestamp));
        }

        [Fact]
        public void Constructor_NegativePrice_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ReferencePrice(instrument, -100m, timestamp));
        }

        [Fact]
        public void Constructor_ZeroPrice_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ReferencePrice(instrument, 0m, timestamp));
        }

        [Fact]
        public void Constructor_DecimalPrice_PreservesPrecision()
        {
            ReferencePrice reference = new ReferencePrice(
                instrument, 100.123456m, timestamp);

            Assert.Equal(100.123456m, reference.Price);
        }

        [Fact]
        public void Constructor_SmallPositivePrice_IsValid()
        {
            ReferencePrice reference = new ReferencePrice(
                instrument, 0.0001m, timestamp);

            Assert.Equal(0.0001m, reference.Price);
        }

        [Fact]
        public void Constructor_DifferentTimestamps_PreservesTimestamps()
        {
            DateTimeOffset timestamp2 = timestamp.AddSeconds(5);

            ReferencePrice reference1 = new ReferencePrice(
                instrument, 100m, timestamp);

            ReferencePrice reference2 = new ReferencePrice(
                instrument, 102m, timestamp2);

            Assert.Equal(timestamp, reference1.Timestamp);
            Assert.Equal(timestamp2, reference2.Timestamp);

            Assert.True(reference2.Timestamp > reference1.Timestamp);
        }

        [Fact]
        public void Constructor_DifferentInstruments_StoresIndependentPrices()
        {
            Instrument instrument2 =
                new Instrument("LVMH", "FR0000121014");

            ReferencePrice reference1 = new ReferencePrice(
                instrument, 100m, timestamp);

            ReferencePrice reference2 = new ReferencePrice(
                instrument2, 600m, timestamp);

            Assert.Same(instrument, reference1.Instrument);
            Assert.Same(instrument2, reference2.Instrument);

            Assert.Equal(100m, reference1.Price);
            Assert.Equal(600m, reference2.Price);
        }
    }
}