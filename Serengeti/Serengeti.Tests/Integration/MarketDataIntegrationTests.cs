
using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using Serengeti.Core.PreTrade.Pricing;
using Serengeti.Core.PreTrade.Pricing.FairValue;
using Serengeti.Connectivity.Simulation;
using Xunit;

namespace Serengeti.Tests.Integration
{
    public class MarketDataIntegrationTests
    {
        private readonly Instrument instrument = new Instrument("TTE", "FR0000120271");
        private readonly Instrument instrument2 = new Instrument("LVMH", "FR0000121014");
        private readonly DateTimeOffset timestamp = DateTimeOffset.UtcNow;
        private readonly CancellationToken token = CancellationToken.None;

        [Fact]
        public async Task Gateway_PublishesSnapshot_HandlerStoresSnapshot()
        {
            SimulatedMarketGateway gateway = new SimulatedMarketGateway("Market1");
            MarketDataHandler handler = new MarketDataHandler();

            gateway.MarketDataReceived += handler.UpdateMarketData;

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            gateway.PublishMarketData(market);

            MarketDataSnapshot? snapshot = handler.GetLatestSnapshot("Market1", instrument);

            Assert.NotNull(snapshot);
            Assert.Same(market, snapshot);
        }

        [Fact]
        public async Task TwoGateways_HandlerStoresIndependentSnapshots()
        {
            SimulatedMarketGateway gateway1 = new SimulatedMarketGateway("Market1");
            SimulatedMarketGateway gateway2 = new SimulatedMarketGateway("Market2");

            MarketDataHandler handler = new MarketDataHandler();

            gateway1.MarketDataReceived += handler.UpdateMarketData;
            gateway2.MarketDataReceived += handler.UpdateMarketData;

            await gateway1.ConnectAsync(token);
            await gateway2.ConnectAsync(token);

            await gateway1.SubscribeAsync(instrument, token);
            await gateway2.SubscribeAsync(instrument, token);

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 102m, 104m, 300, 500);

            gateway1.PublishMarketData(market1);
            gateway2.PublishMarketData(market2);

            MarketDataSnapshot? snapshot1 = handler.GetLatestSnapshot("Market1", instrument);
            MarketDataSnapshot? snapshot2 = handler.GetLatestSnapshot("Market2", instrument);

            Assert.NotNull(snapshot1);
            Assert.NotNull(snapshot2);

            Assert.Same(market1, snapshot1);
            Assert.Same(market2, snapshot2);

            Assert.Equal(2, handler.GetAllSnapshots().Count);
        }

        [Fact]
        public async Task Gateway_PublishesNewerSnapshot_HandlerUpdatesSnapshot()
        {
            SimulatedMarketGateway gateway = new SimulatedMarketGateway("Market1");
            MarketDataHandler handler = new MarketDataHandler();

            gateway.MarketDataReceived += handler.UpdateMarketData;

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            MarketDataSnapshot oldMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            MarketDataSnapshot newMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp.AddSeconds(1),
                100m, 102m, 600, 400);

            gateway.PublishMarketData(oldMarket);
            gateway.PublishMarketData(newMarket);

            MarketDataSnapshot? snapshot = handler.GetLatestSnapshot("Market1", instrument);

            Assert.NotNull(snapshot);
            Assert.Same(newMarket, snapshot);
        }

        [Fact]
        public async Task Gateway_PublishesOlderSnapshot_HandlerIgnoresSnapshot()
        {
            SimulatedMarketGateway gateway = new SimulatedMarketGateway("Market1");
            MarketDataHandler handler = new MarketDataHandler();

            gateway.MarketDataReceived += handler.UpdateMarketData;

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            MarketDataSnapshot newMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 100m, 102m, 600, 400);

            MarketDataSnapshot oldMarket = new MarketDataSnapshot(
                "Market1", instrument, timestamp.AddSeconds(-1),
                99m, 101m, 500, 300);

            gateway.PublishMarketData(newMarket);
            gateway.PublishMarketData(oldMarket);

            MarketDataSnapshot? snapshot = handler.GetLatestSnapshot("Market1", instrument);

            Assert.NotNull(snapshot);
            Assert.Same(newMarket, snapshot);
        }

        [Fact]
        public async Task Gateway_UnsubscribedInstrument_HandlerReceivesNothing()
        {
            SimulatedMarketGateway gateway = new SimulatedMarketGateway("Market1");
            MarketDataHandler handler = new MarketDataHandler();

            gateway.MarketDataReceived += handler.UpdateMarketData;

            await gateway.ConnectAsync(token);
            await gateway.SubscribeAsync(instrument, token);

            MarketDataSnapshot market = new MarketDataSnapshot(
                "Market1", instrument2, timestamp, 600m, 602m, 500, 300);

            gateway.PublishMarketData(market);

            MarketDataSnapshot? snapshot = handler.GetLatestSnapshot("Market1", instrument2);

            Assert.Null(snapshot);
            Assert.Empty(handler.GetAllSnapshots());
        }

        [Fact]
        public async Task MarketDataPipeline_CalculatesCorrectFairValues()
        {
            SimulatedMarketGateway gateway1 = new SimulatedMarketGateway("Market1");
            SimulatedMarketGateway gateway2 = new SimulatedMarketGateway("Market2");

            MarketDataHandler handler = new MarketDataHandler();

            MidPriceModel midPriceModel = new MidPriceModel();
            MicropriceModel micropriceModel = new MicropriceModel();

            gateway1.MarketDataReceived += handler.UpdateMarketData;
            gateway2.MarketDataReceived += handler.UpdateMarketData;

            await gateway1.ConnectAsync(token);
            await gateway2.ConnectAsync(token);

            await gateway1.SubscribeAsync(instrument, token);
            await gateway2.SubscribeAsync(instrument, token);

            MarketDataSnapshot market1 = new MarketDataSnapshot(
                "Market1", instrument, timestamp, 99m, 101m, 500, 300);

            MarketDataSnapshot market2 = new MarketDataSnapshot(
                "Market2", instrument, timestamp, 102m, 104m, 500, 300);

            gateway1.PublishMarketData(market1);
            gateway2.PublishMarketData(market2);

            MarketDataSnapshot? snapshot1 = handler.GetLatestSnapshot("Market1", instrument);
            MarketDataSnapshot? snapshot2 = handler.GetLatestSnapshot("Market2", instrument);

            Assert.NotNull(snapshot1);
            Assert.NotNull(snapshot2);

            PricingContext context1 = new PricingContext(snapshot1);
            PricingContext context2 = new PricingContext(snapshot2);

            decimal midPrice1 = midPriceModel.Calculate(context1);
            decimal midPrice2 = midPriceModel.Calculate(context2);

            decimal microPrice1 = micropriceModel.Calculate(context1);
            decimal microPrice2 = micropriceModel.Calculate(context2);

            Assert.Equal(100m, midPrice1);
            Assert.Equal(103m, midPrice2);

            Assert.Equal(100.25m, microPrice1);
            Assert.Equal(103.25m, microPrice2);
        }
    }
}
