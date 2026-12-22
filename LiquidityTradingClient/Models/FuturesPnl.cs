using LiquidityTradingClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Models
{
    public class FuturesPnl
    {
        public decimal Today { get; set; }
        public decimal Recent7Days { get; set; }
        public decimal Recent30Days { get; set; }
        public decimal Recent60Days { get; set; }
        public decimal Recent90Days { get; set; }
        public decimal Recent180Days { get; set; }
        public decimal Recent365Days { get; set; }
        public decimal AllTime { get; set; }
    }
}
