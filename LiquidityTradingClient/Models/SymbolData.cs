using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class SymbolData
    {
        public string Id { get; set; }
        public decimal Price { get; set; }
        public decimal NotionalValue { get; set; }
        public int Days { get; set; }
    }
}
