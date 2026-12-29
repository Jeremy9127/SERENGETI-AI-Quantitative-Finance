using Serengeti.Core.Bank1Core;
using Serengeti.Core.MarketAccess;
using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;


namespace Serengeti.Connectivity.Simulation
{
    public sealed class SimulatedMarketGateway: IMarketGateway
    {
        public string MarketplaceID { get; }
        public bool IsConnected { get; private set; }

        private readonly HashSet<string> _subscriptions;

        public SimulatedMarketGateway(string marketplaceId)
        {
            if (string.IsNullOrWhiteSpace(marketplaceId))
            {
                throw new ArgumentException("Invalid marketplaceid", nameof(marketplaceId));
            }
            MarketplaceID = marketplaceId;
            IsConnected = false;
            _subscriptions = new HashSet<string>();
        }
        public Task ConnectAsync(CancellationToken cancellationToken) 
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (IsConnected)
            {
                return Task.CompletedTask;
            }
            IsConnected = true;
            return Task.CompletedTask;
        }

        public Task DisconnectAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IsConnected = false;
            _subscriptions.Clear();
            return Task.CompletedTask;
        }

        public Task SubscribeAsync(Instrument instrument, CancellationToken cancellationToken) 
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            if (!IsConnected)
            {
                throw new InvalidOperationException("You need to etablished marketplace connection ");
            }
            
            if(instrument == null)
            {
                throw new ArgumentNullException(nameof(instrument));
            }

            _subscriptions.Add(instrument.Isin);
            return Task.CompletedTask;
        }

        public Task UnsubscribeAsync(Instrument instrument, CancellationToken cancellationToken)
        {

            cancellationToken.ThrowIfCancellationRequested();

            if (!IsConnected)
            {
                throw new InvalidOperationException("None marketplace connection ");
            }

            if (instrument == null)
            {
                throw new ArgumentNullException(nameof(instrument));
            }

            _subscriptions.Remove(instrument.Isin);
            return Task.CompletedTask;
        }

        public event Action<MarketDataSnapshot>? MarketDataReceived;
        


        public void PublishMarketData(MarketDataSnapshot market) 
        {
            if (market == null)
            {
                throw new ArgumentNullException(nameof(market));
            }
            if (!IsConnected)
            {
                throw new InvalidOperationException(nameof(market));
            }
            if(market.MarketplaceID != MarketplaceID)
            {
                throw new ArgumentException("You need the same marketplace ");
            }
            if (_subscriptions.Contains(market.Instrument.Isin))
            {
                MarketDataReceived?.Invoke(market);
            }

        }
    }
}
