using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Binance.Net;
using Binance.Net.Clients;
using Binance.Net.Enums;
using Binance.Net.Interfaces;
using Binance.Net.Objects.Models.Futures;

using LiquidityTradingClient.Global;

namespace LiquidityTradingClient.Services
{
    public delegate void TickHandler(IBinanceTick tick);

    public class BinanceService
    {
        static BinanceRestClient _client;

        public static void Initialize()
        {
            _client = new BinanceRestClient();
        }

        public static async Task<BinanceFuturesOpenInterest> GetOpenInterest(string symbol)
        {
            try
            {
                return (await _client.UsdFuturesApi.ExchangeData.GetOpenInterestAsync(symbol)).Data;
            }
            catch (Exception e)
            {
                Console.Out.WriteLine(e.Message);
            }

            return null;
        }

        public static async Task<int> GetDays(string symbol)
        {
            try
            {
                return (await _client.UsdFuturesApi.ExchangeData.GetKlinesAsync(symbol, KlineInterval.OneDay)).Data.Count();
            }
            catch (Exception e)
            {
                Console.Out.WriteLine(e.Message);
            }

            return 0;
        }
    }
}
