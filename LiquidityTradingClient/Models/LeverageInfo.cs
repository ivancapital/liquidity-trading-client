using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class LeverageInfo
    {
        public int Bracket { get; set; }
        public int InitialLeverage { get; set; }
        public int NotionalCap { get; set; }
        public decimal NotionalFloor { get; set; }
        public decimal MaintMarginRatio { get; set; }
        public decimal Cum { get; set; }
    }
}
