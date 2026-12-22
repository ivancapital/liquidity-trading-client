using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class OpenOrder
    {
        public string OrderId { get; set; }
        public string Symbol { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string ClientOrderId { get; set; }
        public decimal Price { get; set; }
        public decimal StopPrice { get; set; }
        public decimal OriginalSize { get; set; }
        public decimal FilledSize { get; set; }
        public string Side { get; set; }
        public long UpdateTime { get; set; }
    }
}
