using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidityTradingClient.Models
{
    public class LiquidityTradePlan
    {
        public string Name { get; set; }
        public MarketAnalysis MarketAnalysis { get; set; }
        public LiquiditySignalType SignalType { get; set; }
        public LiquidityTradeDuration TradeDuration { get; set; }
        public LiquiditySide Side { get; set; }
        public decimal EntryPrice { get; set; }
        public decimal TakeProfit { get; set; }
        public decimal StopLoss { get; set; }
        public decimal PositionSize { get; set; }
        public string Comment { get; set; }
        public TradeReview TradeReview { get; set; }
    }

    public class MarketAnalysis
    {
        public LiquidityTrendType MarketCycle { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType LiqHeatmap { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType LiqOrderBook { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType LiqPeakBar { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType NetLongShort { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType BBDeviation { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType SimilarCase { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType NewsEvents { get; set; } = LiquidityTrendType.NEUTRAL;
        public LiquidityTrendType WhalesIntent { get; set; } = LiquidityTrendType.NEUTRAL;
    }

    public class TradeReview
    {
        public decimal TradeScore { get; set; }
        public decimal IdealTradeSize { get; set; }

    }

    public class ReviewQuestion
    {
        public string Header { get; set; }
        public string Question { get; set; }
        public decimal Weight { get; set; } = 0;
        public Boolean Important { get; set; } = false;
        public QuestionAnswer Answer { get; set; } = QuestionAnswer.SKIP;
    }
}
