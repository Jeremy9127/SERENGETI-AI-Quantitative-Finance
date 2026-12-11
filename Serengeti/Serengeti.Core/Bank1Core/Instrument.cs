using System;
using System.Collections.Generic;
using System.Text;

namespace Serengeti.Core.Bank1Core
{
    public class Instrument
    {
        public string Symbol { get; }
        public string Isin { get; }

        public Instrument(string symbol, string isin)
        {
            Symbol = symbol;
            Isin = isin; 
        }
    }
}
