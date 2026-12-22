using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class Position
    {
        public string Symbol { get; set; }
        public decimal Size { get; set; }
        public decimal Amount { get; set; }
        public string Side { get; set; }
        public decimal EntryPrice { get; set; }
        public decimal MarketPrice { get; set; }
        public decimal LiquidationPrice { get; set; }
        public decimal UnRealizedProfit { get; set; }
        public decimal MaxNotionalValue { get; set; }
        public int Leverage { get; set; }
        public long UpdateTime { get; set; }
    }
}
