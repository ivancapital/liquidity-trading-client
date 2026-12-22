using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class SpotAccountInfo
    {
        public string Asset { get; set; }
        public decimal Free { get; set; }
        public decimal Locked { get; set; }
        public bool Enabled { get; set; }
    }
}
