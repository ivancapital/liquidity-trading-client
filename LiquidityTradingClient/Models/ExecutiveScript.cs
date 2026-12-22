using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class ExecutiveScript
    {
        public string Id { get; set; }
        public string Exchange { get; set; }
        public string TradeType { get; set; }
        public List<string> Symbols { get; set; } = new List<string>();
        public string ExecutionScript { get; set; }
        public int ErrorCount { get; set; } = 0;
        public int MaxErrorCount { get; set; } = 0;
        public double Interval { get; set; }
        public AlarmType AlarmType { get; set; } = AlarmType.NONE;
        public bool Running { get; set; }
        public List<TradeHistory> Trades { get; set; } = new List<TradeHistory>();
        public List<LogData> Logs { get; set; } = new List<LogData>();
    }

    public class ServerExecutiveScript
    {
        public string id { get; set; }
        public string exchange { get; set; }
        public string tradeType { get; set; }
        public List<string> symbols { get; set; } = new List<string>();
        public string executionScript { get; set; }
        public int errorCount { get; set; }
        public int maxErrorCount { get; set; }
        public double interval { get; set; }
        public int alarmType { get; set; }
        public bool running { get; set; }
        public List<TradeHistory> trades { get; set; } = new List<TradeHistory>();
        public List<LogData> logs { get; set; } = new List<LogData>();

        public ServerExecutiveScript(ExecutiveScript script)
        {
            id = script.Id;
            exchange = script.Exchange;
            tradeType = script.TradeType;
            symbols = script.Symbols;
            executionScript = script.ExecutionScript;
            errorCount = script.ErrorCount;
            maxErrorCount = script.MaxErrorCount;
            interval = script.Interval;
            alarmType = (int)script.AlarmType;
            running = script.Running;
        }
    }
}
