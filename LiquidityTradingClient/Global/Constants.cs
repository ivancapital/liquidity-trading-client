using LiquidityTradingClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Global
{
    public class Constants
    {
        public static string MARKET = "MARKET";
        public static string LIMIT = "LIMIT";
        public static string TAKE_PROFIT = "TAKE_PROFIT";
        public static string STOP = "STOP";
        public static string TAKE_PROFIT_MARKET = "TAKE_PROFIT_MARKET";
        public static string STOP_MARKET = "STOP_MARKET";

        public static string ConvertExchangeTypeToString(LiquidityExchangeType type)
        {
            return type.ToString().ToLower();
        }

        public static string ConvertTradeTypeToString(LiquidityTradeType type)
        {
            return type.ToString().ToLower();
        }
    }
}
