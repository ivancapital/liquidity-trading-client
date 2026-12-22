using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Models
{
    public enum ScriptStatus
    {
        STOPPED = 0,
        RUNNING,
        EXECUTING
    }

    public enum AlarmType
    {
        NONE = 0,
        NOTIFICATION,
        //MAIL
    }

    public enum LiquidityExchangeType
    {
        BINANCE = 0,
        OKX,
        HYPERLIQUID,
        MEXC,
        KRAKEN,
        BYBIT,
        COINBASE,
        GATE,
        BITGET,
        BINGX,
        LBANK,
        CRYPTOCOM,
        KUCOIN,
        LIGHTER,
        ASTER,
        EDGEX,
        PARADEX,
    }

    public enum LiquidityTradeType
    {
        SPOT = 0,
        CROSS_MARGIN,
        ISOLATED_MARGIN,
        FUTURES
    }

    public enum LiquidityTrendType
    {
        NEUTRAL = 0,
        UP = 1,
        DOWN = -1,
    }

    public enum LiquidityTradeDuration
    {
        SHORT = 0,
        MID = 1,
        LONG = 2,
    }

    public enum LiquiditySide
    {
        BUY = 0,
        SELL = 1,
    }

    public enum QuestionAnswer
    {
        YES = 0,
        NO = 1,
        SKIP = 2,
    }

    public enum LiquiditySignalType
    {
        STRONG_TREND = 0,
        TREND_REVERSAL = 1,
        NEUTRAL = 2,
        OTHER = 3,
    }

    public enum LiquidityMarketTrend
    {
        NEUTRAL = 0,
        UP_TREND = 1,
        STRONG_UP_TREND = 2,
        DOWN_TREND = 3,
        STRONG_DOWN_TREND = 4,
    }
}
