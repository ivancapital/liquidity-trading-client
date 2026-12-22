using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Helpers
{
    public class StringHelpers
    {
        public static string GetAlarmTypeString(AlarmType type)
        {
            switch (type)
            {
                case AlarmType.NONE: return "None";
                case AlarmType.NOTIFICATION: return "Notification";
                //case AlarmType.EMAIL: return "Email";
                default: return "Unknown";
            }
        }
    }
}
