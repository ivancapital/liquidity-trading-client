using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class ClientAccount
    {
        public LiquidityExchangeType Exchange { get; set; }
        public string SessionKey { get; set; }

        public List<string> FavoritesSymbols = new List<string>();

        public List<string> MarkedSymbols = new List<string>();

        public List<DiscoveryScript> DiscoveryScripts = new List<DiscoveryScript>();

        public List<ExecutiveScript> ExecutionScripts = new List<ExecutiveScript>();
    }
}
