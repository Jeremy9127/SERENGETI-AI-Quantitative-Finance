using System;
using System.Collections.Generic;
using Serengeti.Core.Bank1Core;
using System.Text;

namespace Serengeti.Core.PreTrade.MarketData
{
    public sealed class MarketDataSnapshot
    {
        public string MarketplaceID { get; }
        public Instrument Instrument { get; }
        public DateTimeOffset Timestamp { get; }
        public decimal? BestBid { get; }
        public decimal? BestAsk { get; }
        public int BidQuantity { get; }
        public int AskQuantity { get; }

        public MarketDataSnapshot(string marketplaceId, Instrument instrument, 
            DateTimeOffset timestamp, decimal? bestBid, decimal? bestAsk,
            int bidQuantity, int askQuantity)
        {
            if (string.IsNullOrWhiteSpace(marketplaceId))
            {
                throw new ArgumentException("marketplaceId is invalid", nameof(marketplaceId));
            }
            if (instrument == null)
            {
                throw new ArgumentNullException(nameof(instrument));
            }
            if (bestBid <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bestBid));
            }
            if (bestAsk <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bestAsk));
            }
            if (bidQuantity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bidQuantity));
            }
            if(askQuantity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(askQuantity));
            }
            if (bestBid > bestAsk)
            {
                throw new ArgumentException("bestbid cannot be bigger than bestask ");
            }
            if (bestBid == null && bidQuantity > 0)
            {
                throw new ArgumentException("imposible quantity");
            }
            if (bestBid != null && bidQuantity == 0)
            {
                throw new ArgumentException("impossible bestbid");
            }
            if (bestAsk == null && askQuantity > 0)
            {
                throw new ArgumentException("impossible quantity");
            }
            if (bestAsk != null && askQuantity == 0)
            {
                throw new ArgumentException("impossible bestask");
            }

            MarketplaceID = marketplaceId;
            Instrument = instrument;
            Timestamp = timestamp;
            BestBid = bestBid;
            BestAsk = bestAsk;
            BidQuantity = bidQuantity;
            AskQuantity = askQuantity;

        }
    }
}
