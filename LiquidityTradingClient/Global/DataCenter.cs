using Binance.Net.Objects.Models.Spot;
using LiquidityTradingClient.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Global
{
    public class DataCenter
    {
        public static Dictionary<string, SymbolData> Symbols = new Dictionary<string, SymbolData>();
        public static ClientAccount ActiveAccount = null;

        public static void SetSymbols(JObject symbols)
        {
            Symbols.Clear();

            foreach (var symbol in symbols)
            {
                decimal.TryParse(symbol.Value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal price);

                Symbols.Add(symbol.Key, new SymbolData()
                {
                    Id = symbol.Key,
                    Price = price,
                    NotionalValue = 0,
                    Days = 0,
                });
            }

            if (ActiveAccount == null)
                return;

            for (int i = ActiveAccount.FavoritesSymbols.Count - 1; i >=0; i--)
            {
                if (!Symbols.ContainsKey(ActiveAccount.FavoritesSymbols[i]))
                    ActiveAccount.FavoritesSymbols.RemoveAt(i);
            }

            foreach (var script in ActiveAccount.DiscoveryScripts)
            {
                for (int i = script.AppliedSymbols.Count - 1; i >=0;i--)
                {
                    if (!Symbols.ContainsKey(script.AppliedSymbols[i]))
                        script.AppliedSymbols.RemoveAt(i);
                }
            }

            foreach (var script in ActiveAccount.ExecutionScripts)
            {
                for (int i = script.Symbols.Count - 1; i >= 0; i--)
                {
                    if (!Symbols.ContainsKey(script.Symbols[i]))
                        script.Symbols.RemoveAt(i);
                }
            }
        }

        public static int GetExecutionScriptIndex(string id)
        {
            for (int i = 0; i < ActiveAccount.ExecutionScripts.Count; i++)
            {
                if (ActiveAccount.ExecutionScripts[i].Id == id)
                    return i;
            }

            return -1;
        }

        public static void MergeExecutionScripts(List<ExecutiveScript> scripts)
        {
            for (int i = 0; i < ActiveAccount.ExecutionScripts.Count; i++)
                ActiveAccount.ExecutionScripts[i].Running = false;

            foreach (var script in scripts)
            {
                var index = GetExecutionScriptIndex(script.Id);

                if (index != -1)
                {
                    ActiveAccount.ExecutionScripts[index].Running = script.Running;
                    ActiveAccount.ExecutionScripts[index].ErrorCount = script.ErrorCount;
                    ActiveAccount.ExecutionScripts[index].Trades = script.Trades;
                    ActiveAccount.ExecutionScripts[index].Logs = script.Logs;
                    script.AlarmType = ActiveAccount.ExecutionScripts[index].AlarmType;
                }
                else
                    ActiveAccount.ExecutionScripts.Add(script);
            }
        }

        public static void SetSymbolData(string symbol, decimal notionalValue, int days)
        {
            if (!Symbols.ContainsKey(symbol))
                return;

            Symbols[symbol].NotionalValue = notionalValue;
            Symbols[symbol].Days = days;
        }

        public static void SetAllPrices(JObject prices)
        {
            foreach (var price in prices)
            {
                if (!Symbols.ContainsKey(price.Key))
                    continue;

                Symbols[price.Key].Price = decimal.Parse(price.Value.ToString());
            }
        }

        public static SymbolData GetSymbolData(string symbol)
        {
            return Symbols.ContainsKey(symbol) ? Symbols[symbol] : null;
        }

        public static string GetMainAsset()
        {
            return ActiveAccount == null ? "USDT":
                ActiveAccount.Exchange == LiquidityExchangeType.HYPERLIQUID ? "USDC" : "USDT";
        }

        public static string GetDefaultSymbol()
        {
            if (ActiveAccount == null)
                return "BTCUSDT";

            switch (ActiveAccount.Exchange)
            {
                case LiquidityExchangeType.BINANCE: return "BTCUSDT";
                case LiquidityExchangeType.HYPERLIQUID: return "BTC/USDC";
                default: return "BTCUSDT";
            }
        }
    }
}
