using Serengeti.Core.Trade;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Linq;

namespace Serengeti.Core.PreTrade
{
    public class OrderBook
    {
        public string MarketplaceID { get; }

        public Instrument instrument { get; }

        private List<PriceLevel> _bids;
        private List<PriceLevel> _asks;

        public OrderBook(string marketplaceid, Instrument instrument)
        {
            _bids = new List<PriceLevel>();
            _asks = new List<PriceLevel>();

            if (string.IsNullOrWhiteSpace(marketplaceid))
            {
                throw new ArgumentException("MarketPlaceID needs to be not null", nameof(marketplaceid));
            }

            MarketplaceID = marketplaceid;

            if (instrument == null)
            {
                throw new ArgumentNullException(nameof(instrument), "Instrument is null");
            }

            this.instrument = instrument;
        }

        public void Update_PriceLevel(Side side, PriceLevel level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            List<PriceLevel> update;

            if (side == Side.Buy)
            {
                update = _bids;
            }
            else if (side == Side.Sell)
            {
                update = _asks;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(side));
            }

            
            int index = update.FindIndex(p => p.Price == level.Price);

            
            if (level.Quantity == 0)
            {
                if (index >= 0)
                {
                    update.RemoveAt(index);
                }
            }

            
            else if (index >= 0)
            {
                update[index] = level;
            }

            
            else
            {
                update.Add(level);
            }

            
            if (side == Side.Buy)
            {
                update.Sort((a, b) => b.Price.CompareTo(a.Price));
            }
            else
            {
                update.Sort((a, b) => a.Price.CompareTo(b.Price));
            }
        }

        public PriceLevel? BestBid()
        {
            return _bids.FirstOrDefault();
        }

        public PriceLevel? BestAsk()
        {
            return _asks.FirstOrDefault();
        }

        public int GetAvailableQuantity(Side side, decimal price)
        {
            List<PriceLevel> selected;

            if (side == Side.Buy)
            {
                selected = _bids;
            }
            else if (side == Side.Sell)
            {
                selected = _asks;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(side));
            }

            PriceLevel? level = selected.FirstOrDefault(p => p.Price == price);

            if (level == null)
            {
                return 0;
            }

            return level.Quantity;
        }
    }
}