using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class TradeHistory
    {
        public string Id { get; set; }
        public string OrderId { get; set; }
        public string Symbol { get; set; }
        public string Side { get; set; }
        public decimal Price { get; set; }
        public decimal Size { get; set; }
        public decimal QuoteSize { get; set; }
        public decimal Profit { get; set; }
        public decimal Commission { get; set; }
        public string Time { get; set; }
    }
}
