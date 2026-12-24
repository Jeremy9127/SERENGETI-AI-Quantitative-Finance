using System;
using System.Collections.Generic;
using System.Text;
using Serengeti.Core.MarketAccess;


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


    }
}
