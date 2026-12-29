using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Quic;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Serengeti.Core.Bank1Core;

namespace Serengeti.Core.PreTrade.MarketData
{
    public sealed class MarketDataHandler
    {
        private readonly Dictionary<(string MarketplaceID, string Isin),MarketDataSnapshot> _snapshots;
        public MarketDataHandler()
        {
            _snapshots = new Dictionary<(string MarketplaceID, string Isin), MarketDataSnapshot>();
        }

        public void UpdateMarketData(MarketDataSnapshot market)
        {
            if(market == null)
            {
                throw new ArgumentNullException(nameof(market));
            }
            
            (string MarketplaceID, string Isin) key = ( market.MarketplaceID, market.Instrument.Isin );

            

            if (!_snapshots.ContainsKey(key))
            {
                _snapshots[key] = market;
            }

            else
            {
                MarketDataSnapshot oldMarket = _snapshots[key];
                if (market.Timestamp >= oldMarket.Timestamp)
                {
                    _snapshots[key] = market;
                }
            }
        }

        public MarketDataSnapshot? GetLatestSnapshot(string marketplaceId, Instrument instrument)
        {
            if (string.IsNullOrWhiteSpace(marketplaceId))
            {
                throw new ArgumentException("Null or white spacemarketplaceId", nameof(marketplaceId));
            }
            
            if(instrument == null)
            {
                throw new ArgumentNullException(nameof(instrument));
            }

            var key = (marketplaceId, instrument.Isin);
            if (!_snapshots.ContainsKey(key))
            {
                return null;
            }
            else
            {
                return _snapshots[key];
            }

        }


        public IReadOnlyCollection<MarketDataSnapshot> GetAllSnapshots()
        {
            return _snapshots
            .Values
            .ToList(); 
        }

        public void Clear()
        {
            _snapshots.Clear();
        }
    }

}
