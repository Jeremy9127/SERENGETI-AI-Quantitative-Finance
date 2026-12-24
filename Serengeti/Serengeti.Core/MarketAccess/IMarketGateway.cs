using Serengeti.Core.Bank1Core;
using Serengeti.Core.PreTrade.MarketData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.MarketAccess
{
    public interface IMarketGateway
    {
        public string MarketplaceID { get; }
        public bool IsConnected { get; }

        public Task ConnectAsync(CancellationToken cancellationtoken);
        public Task DisconnectAsync(CancellationToken cancellationtoken);
        public Task SubscribeAsync(Instrument instrument, CancellationToken cancellationtoken);
        public Task UnsubscribeAsync(Instrument instrument, CancellationToken cancellationtoken);

        public event Action<MarketDataSnapshot> MarketDataReceived;


         
    } 
}
