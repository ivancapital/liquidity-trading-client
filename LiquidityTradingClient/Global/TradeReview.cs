using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Global
{
    public class TradeReview
    {
        public static List<ReviewQuestion> PreTradeQuestions = new List<ReviewQuestion>()
        {
            new () {
                Header = "Pre-Trade Check",
                Question = "Have you kept enough funds in reserve?",
                Weight = 3,
            },
            new ()
            {
                Header = "Pre-Trade Check",
                Question = "Are you using isolated margin rather than cross margin?",
                Weight = 1,
            },
            new ()
            {
                Header = "Pre-Trade Check",
                Question = "Is your leverage below 50x?",
                Weight = 1,
            },
            new ()
            {
                Header = "Pre-Trade Check",
                Question = "Are you taking time to observe the next market move instead of re-entering immediately after trade?",
                Weight = 1,
            },
        };

        public static List<ReviewQuestion> SignalQuestions = new List<ReviewQuestion>()
        {
            new () {
                Header = "Signal Check",
                Question = "Are you avoiding high-volatility periods, or using a smaller position size with wider TP/SL levels instead of frequent short-term trades?",
                Weight = 2,
                Important = true,
            },
            new () {
                Header = "Signal Check",
                Question = "After the second or third consecutive pump or dump, avoid rushing into a trade. Leave the market, take a break, and wait patiently until the market settles and the next move becomes clearer.\r\nThis is a high-risk period when many losses occur.",
                Weight = 2,
                Important = true,
            },
            new ()
            {
                Header = "Signal Check",
                Question = "Are you only taking high-confidence, confirmed setups and avoiding decisions based on uncertainty, speculation, or emotion?",
                Weight = 3,
            },
            new () {
                Header = "Signal Check",
                Question = "Are you considering multiple indicators and factors rather than relying on just one?",
                Weight = 2,
            },
            new () {
                Header = "Signal Check",
                Question = "Is the Bollinger Band Deviation(M15/H1/H4) favorable for entry?",
                Weight = 2,
            },
            new () {
                Header = "Signal Check",
                Question = "Is the liquidity deviation favorable for entry?",
                Weight = 5,
                Important = true,
            }
        };

        public static List<ReviewQuestion> SizeAndTPSLQuestions = new List<ReviewQuestion>()
        {
            new () {
                Header = "Size and TP/SL Check",
                Question = "Is the TP price ahead of the resistance liquidity wall?",
                Weight = 2,
            },
            new ()
            {
                Header = "Size and TP/SL Check",
                Question = "Is the SL price behind the support liquidity wall?",
                Weight = 5,
                Important = true,
            },
            new () {
                Header = "Size and TP/SL Check",
                Question = "Is the SL amount within the maximum allowed limit?",
                Weight = 5,
                Important = true,
            },
            new () {
                Header = "Size and TP/SL Check",
                Question = "Are you setting your TP and SL according to your trading timeframe and the current market cycle?",
                Weight = 2,
                Important = true,
            },
            new () {
                Header = "Size and TP/SL Check",
                Question = "Are you setting your TP and SL based on the current pushing strength and newly formed support liquidity?",
                Weight = 3,
                Important = true,
            },
            new () {
                Header = "Size and TP/SL Check",
                Question = "Are the TP/SL levels set with sufficient distance from key liquidity zones to allow some extra room?",
                Weight = 2,
                Important = true,
            },
            new () {
                Header = "Size and TP/SL Check",
                Question = "Are you keeping long-term and short-term positions separate, using smaller position sizes, wider SL levels, and larger TP targets for long-term trades?\r\n\r\nKeep your SL levels consistent, and don't be greedy.",
                Weight = 2,
            },
            new () {
                Header = "Size and TP/SL Check",
                Question = "Are you determining the position size tier based on the following factors?\r\n\r\n• Strong support liquidity near the current price.\r\n• Strong order book liquidity support.\r\n• Favorable BB Deviation.\r\n• Trade direction aligned with the mid-term trend.\r\n• Number of consecutive pumps or dumps (first, second, third, etc.)\r\n• Reached a local top/bottom.",
                Weight = 3,
            }
        };

        public static List<ReviewQuestion> StrongTrendQuestions = new List<ReviewQuestion>()
        {
            new () {
                Header = "Strong Trending (Up/Down) Trade (Trading Idea)",
                Question = "Uptrend: Enter on temporary price pullbacks rather than chasing strong upward movements.\r\n\r\nDowntrend: After the initial dump, consider entering if no strong reversal or bounce signals appear and the price continues to consolidate for an extended period.",
                Weight = 0,
            },
            new ()
            {
                Header = "Signal Check",
                Question = "Is the signal supported by a newly formed strong liquidity wall?",
                Weight = 5,
                Important = true,
            },
            new () {
                Header = "Signal Check",
                Question = "Are you sure it's a temporary bounce rather than a trend reversal, with strong trend signals still present and no clear reversal signals?",
                Weight = 5,
                Important = true,
            },
            new () {
                Header = "Position Size",
                Question = "Are you using a smaller position size with wider SL and larger TP for long-term trades?",
                Weight = 3,
                Important = true,
            }
        };

        public static List<ReviewQuestion> StrongTrendNotes = new List<ReviewQuestion>()
        {
            new () {
                Header = "Strong Trending (Up/Down) Trade Note",
                Question = "• This trading opportunity occurs very rarely.\r\n\r\n• Do not increase the trading size.\r\n\r\n• If you already have an open position, avoid closing it too early. Wait for trend reversal confirmation and use split-TP levels to secure profits.\r\n\r\n• If the trend is particularly strong and still in its early stages, consider a long- or mid-term trade.\r\n\r\n• When reversal signals appear, especially after the second or third consecutive pump or dump, avoid rushing into a trade. Leave the market, take a break, and wait patiently until the market settles and the next move becomes clearer.\r\nThis is a high-risk period when many losses occur.",
                Weight = 0,
            },
        };

        public static List<ReviewQuestion> TrendReversalQuestions = new List<ReviewQuestion>()
        {
            new () {
                Header = "Trend Reversal Trade (Trading Idea)",
                Question = "When the price reaches a strong resistance wall in a regular trend (not a strong trend), enter in the opposite direction once opposing liquidity becomes stronger than supporting liquidity.",
                Weight = 0,
            },
            new ()
            {
                Header = "Signal Check",
                Question = "Has opposing liquidity become stronger than supporting liquidity?",
                Weight = 5,
                Important = true,
            },
            new () {
                Header = "Signal Check",
                Question = "Is the price consolidating, with weakening trading volume and no new liquidity walls forming?",
                Weight = 3,
            },
            new () {
                Header = "Signal Check",
                Question = "Has there been no significant increase in aggregated spot cumulative volume?",
                Weight = 1,
            },
        };

        public static List<ReviewQuestion> TrendReversalNotes = new List<ReviewQuestion>()
        {
            new () {
                Header = "Trend Reversal Trade Note",
                Question = "• When the price approaches or reaches a strong resistance/liquidity wall, patiently wait for at least 15–30 minutes and observe the price reaction before entering a trade.\r\n\r\n• In a downtrend reversal, if volume strength is very strong, wait patiently until the price enters a short consolidation phase. Conversely, in an uptrend reversal, if volume strength is very strong or a significant decrease in net longs is observed, do not exit too early; wait patiently until all targeted liquidity levels have been swept.",
                Weight = 0,
            },
            new () {
                Header = "Trend Reversal Trade Note",
                Question = "• If the price moves upward in a short period due to spot buying rather than whale activity in the futures market (no strong liquidity support walls), it is likely to reverse quickly toward the initial price level before the uptrend began.\r\n\r\n• Downtrend reversals usually develop after several consecutive dumps and consolidation periods, while uptrend reversals often happen quickly, with little or no consolidation.\r\nSimply put, uptrend reversals are generally faster and shorter-lived than downtrend reversals.",
                Weight = 0,
            },
        };

        public static List<ReviewQuestion> NeutralQuestions = new List<ReviewQuestion>()
        {
            new () {
                Header = "Neutral Trade (Trading Idea)",
                Question = "Enter a trade when price approaches resistance gradually with weak momentum, not strong impulsive candles.",
                Weight = 0,
            },
            new ()
            {
                Header = "Signal Check",
                Question = "Is volume strength weakening, with the market entering a consolidation phase after a pump or dump?",
                Weight = 5,
                Important = true,
            }
        };

        public static List<ReviewQuestion> NeutralNotes = new List<ReviewQuestion>()
        {
            new () {
                Header = "Neutral Trade Note",
                Question = "• Enter only when the Bollinger Bands deviation is favorable; otherwise, enter with a smaller position size.\r\n\r\n• If your entry price becomes unfavorable and moves away from the key support/resistance zone, consider adjusting your position by partially closing and re-entering at a more favorable price during the consolidation phase.\r\n\r\n• Never increase your position size at an unfavorable entry price.\r\n\r\n• Do not set the TP/SL too close to key liquidity zones and leave some extra room.",
                Weight = 0,
            }
        };

        public static List<ReviewQuestion> PositionManagement = new List<ReviewQuestion>()
        {
            new () {
                Header = "Position Management",
                Question = "Patiently hold your position according to your trading plan (don’t close out of emotion) and monitor market movement.\r\n\r\n• If reanalysis doesn't confirm your trade direction, close the position without hesitation even if it means taking a loss.\r\n• Focus on maintaining trading discipline rather than chasing earnings targets.",
                Weight = 0,
                Important = true,
            }
        };
    }
}
