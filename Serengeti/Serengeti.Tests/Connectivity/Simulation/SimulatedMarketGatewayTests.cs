using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Connectivity.Simulation;

namespace Serengeti.Tests.Connectivity.Simulation
{
    public class SimulatedMarketGatewayTests
    {
        private readonly Instrument instrument =
            new Instrument("TTE", "FR0000120271");

        private readonly Instrument instrument2 =
            new Instrument("LVMH", "FR0000121014");

        private readonly CancellationToken token =
            CancellationToken.None;

        private readonly DateTimeOffset timestamp =
            DateTimeOffset.UtcNow;

        [Fact]
        public void Constructor_ValidMarketplace_InitializesProperties()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            Assert.Equal("Market1", gateway.MarketplaceID);
            Assert.False(gateway.IsConnected);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_InvalidMarketplace_ThrowsArgumentException(
            string? marketplaceId)
        {
            Assert.Throws<ArgumentException>(() =>
                new SimulatedMarketGateway(marketplaceId!));
        }

        [Fact]
        public async Task ConnectAsync_ValidConnection_SetsIsConnected()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.ConnectAsync(token);

            Assert.True(gateway.IsConnected);
        }

        [Fact]
        public async Task ConnectAsync_AlreadyConnected_RemainsConnected()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.ConnectAsync(token);
            await gateway.ConnectAsync(token);

            Assert.True(gateway.IsConnected);
        }

        [Fact]
        public async Task DisconnectAsync_ConnectedGateway_Disconnects()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.ConnectAsync(token);
            await gateway.DisconnectAsync(token);

            Assert.False(gateway.IsConnected);
        }

        [Fact]
        public async Task DisconnectAsync_AlreadyDisconnected_RemainsDisconnected()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.DisconnectAsync(token);

            Assert.False(gateway.IsConnected);
        }

        [Fact]
        public async Task SubscribeAsync_DisconnectedGateway_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                gateway.SubscribeAsync(instrument, token));
        }

        [Fact]
        public async Task SubscribeAsync_NullInstrument_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.ConnectAsync(token);

            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                gateway.SubscribeAsync(null!, token));
        }

        [Fact]
        public async Task UnsubscribeAsync_DisconnectedGateway_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                gateway.UnsubscribeAsync(instrument, token));
        }

        [Fact]
        public async Task UnsubscribeAsync_NullInstrument_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.ConnectAsync(token);

            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                gateway.UnsubscribeAsync(null!, token));
        }

        [Fact]
        public async Task PublishMarketData_SubscribedInstrument_RaisesEvent()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot? receivedMarket = null;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedMarket = snapshot;
            };

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            Assert.Same(market, receivedMarket);
        }

        [Fact]
        public async Task PublishMarketData_UnsubscribedInstrument_IgnoresSnapshot()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument2, timestamp,
                99m, 101m, 500, 300);

            int receivedCount = 0;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedCount++;
            };

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            Assert.Equal(0, receivedCount);
        }

        [Fact]
        public async Task PublishMarketData_DuplicateSubscription_RaisesEventOnce()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            int receivedCount = 0;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedCount++;
            };

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);
            await gateway.SubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            Assert.Equal(1, receivedCount);

            await gateway.UnsubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            Assert.Equal(1, receivedCount);
        }

        [Fact]
        public async Task UnsubscribeAsync_SubscribedInstrument_StopsMarketData()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            int receivedCount = 0;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedCount++;
            };

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            await gateway.UnsubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            Assert.Equal(1, receivedCount);
        }

        [Fact]
        public async Task UnsubscribeAsync_UnknownInstrument_DoesNotThrow()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            await gateway.ConnectAsync(token);

            await gateway.UnsubscribeAsync(instrument, token);

            Assert.True(gateway.IsConnected);
        }

        [Fact]
        public async Task DisconnectAsync_ClearsSubscriptions()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            int receivedCount = 0;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedCount++;
            };

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            await gateway.DisconnectAsync(token);
            await gateway.ConnectAsync(token);

            gateway.PublishMarketData(market);

            Assert.Equal(0, receivedCount);
        }

        [Fact]
        public void PublishMarketData_NullMarket_ThrowsArgumentNullException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            Assert.Throws<ArgumentNullException>(() =>
                gateway.PublishMarketData(null!));
        }

        [Fact]
        public void PublishMarketData_DisconnectedGateway_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            Assert.Throws<InvalidOperationException>(() =>
                gateway.PublishMarketData(market));
        }

        [Fact]
        public async Task PublishMarketData_WrongMarketplace_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market2", instrument, timestamp,
                99m, 101m, 500, 300);

            await gateway.ConnectAsync(token);

            Assert.Throws<ArgumentException>(() =>
                gateway.PublishMarketData(market));
        }

        [Fact]
        public async Task PublishMarketData_NoEventSubscriber_DoesNotThrow()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            gateway.PublishMarketData(market);

            Assert.True(gateway.IsConnected);
        }

        [Fact]
        public async Task ConnectAsync_CancelledToken_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            CancellationToken cancelledToken =
                new CancellationToken(true);

            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                gateway.ConnectAsync(cancelledToken));

            Assert.False(gateway.IsConnected);
        }

        [Fact]
        public async Task DisconnectAsync_CancelledToken_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            CancellationToken cancelledToken =
                new CancellationToken(true);

            await gateway.ConnectAsync(token);

            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                gateway.DisconnectAsync(cancelledToken));

            Assert.True(gateway.IsConnected);
        }

        [Fact]
        public async Task SubscribeAsync_CancelledToken_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            CancellationToken cancelledToken =
                new CancellationToken(true);

            await gateway.ConnectAsync(token);

            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                gateway.SubscribeAsync(instrument, cancelledToken));

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            int receivedCount = 0;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedCount++;
            };

            gateway.PublishMarketData(market);

            Assert.Equal(0, receivedCount);
        }

        [Fact]
        public async Task UnsubscribeAsync_CancelledToken_ThrowsException()
        {
            SimulatedMarketGateway gateway =
                new SimulatedMarketGateway("Market1");

            CancellationToken cancelledToken =
                new CancellationToken(true);

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                gateway.UnsubscribeAsync(instrument, cancelledToken));

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            int receivedCount = 0;

            gateway.MarketDataReceived += snapshot =>
            {
                receivedCount++;
            };

            gateway.PublishMarketData(market);

            Assert.Equal(1, receivedCount);
        }

        [Fact]
        public async Task MultipleMarketplaces_MaintainIndependentSubscriptions()
        {
            SimulatedMarketGateway gateway1 =
                new SimulatedMarketGateway("Market1");

            SimulatedMarketGateway gateway2 =
                new SimulatedMarketGateway("Market2");

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp,
                99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp,
                100m, 102m, 300, 500);

            int receivedCount1 = 0;
            int receivedCount2 = 0;

            gateway1.MarketDataReceived += snapshot =>
            {
                receivedCount1++;
            };

            gateway2.MarketDataReceived += snapshot =>
            {
                receivedCount2++;
            };

            await gateway1.ConnectAsync(token);
            await gateway2.ConnectAsync(token);

            await gateway1.SubscribeAsync(instrument, token);

            gateway1.PublishMarketData(market1);
            gateway2.PublishMarketData(market2);

            Assert.Equal(1, receivedCount1);
            Assert.Equal(0, receivedCount2);

            await gateway2.SubscribeAsync(instrument, token);

            gateway2.PublishMarketData(market2);

            Assert.Equal(1, receivedCount1);
            Assert.Equal(1, receivedCount2);
        }
    }
}