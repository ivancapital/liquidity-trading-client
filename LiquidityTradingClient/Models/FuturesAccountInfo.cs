using LiquidityTradingClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Models
{
    public class FuturesAccountInfo
    {
        public decimal TotalInitialMargin { get; set; }
        public decimal TotalMaintMargin { get; set; }
        public decimal TotalWalletBalance { get; set; }
        public decimal TotalUnrealizedProfit { get; set; }
        public decimal TotalMarginBalance { get; set; }
        public decimal TotalPositionInitialMargin { get; set; }
        public decimal TotalOpenOrderInitialMargin { get; set; }
        public decimal TotalCrossWalletBalance { get; set; }
        public decimal TotalCrossUnPnl { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal MaxWithdrawAmount { get; set; }
    }
}
