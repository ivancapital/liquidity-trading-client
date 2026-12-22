using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Models
{
    public class DiscoveryScript
    {
        public string Name { get; set; }
        public string ConditionScript { get; set; }
        public string ResultFormat { get; set; }
        public List<string> AppliedSymbols { get; set; } = new List<string>();
        public ScriptStatus Status { get; set; } = ScriptStatus.STOPPED;
        public AlarmType AlarmType { get; set; } = AlarmType.NONE;
        public int CheckIntervalSeconds { get; set; } = 60;
        public bool Discovering { get; set; } = false;
    }
}
