using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Containers.Main.TradePlan
{
    public partial class TradePlanPane : UserControl
    {
        List<LiquidityTradePlan> _tradePlans = new List<LiquidityTradePlan>();
        List<ReviewQuestion> _reviewQuestions = new List<ReviewQuestion>();
        LiquidityMarketTrend _marketTrend = LiquidityMarketTrend.NEUTRAL;

        int _selectedIndex = -1, _questionIndex = -1;

        public TradePlanPane()
        {
            InitializeComponent();
        }

        private void TradePlanPane_Load(object sender, EventArgs e)
        {
            InitSignalTypeComboBox();
        }

        private void InitSignalTypeComboBox()
        {
            Array signalTypes = Enum.GetValues(typeof(LiquiditySignalType));
            foreach (int type in signalTypes)
            {
                var item = comboBoxSignalType.Items.Add((LiquiditySignalType)type);
            }

            comboBoxSignalType.SelectedIndex = 0;
            comboBoxSignalType.Select();
        }

        private void RefreshTradePlanComboBox()
        {
            comboBoxPlan.Items.Clear();
            for (int i = 0; i < _tradePlans.Count; i++)
            {
                comboBoxPlan.Items.Add(_tradePlans[i].Name);
            }

            if (_selectedIndex >= 0)
            {
                comboBoxPlan.SelectedIndex = _selectedIndex;
                comboBoxPlan.Select();
            }
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            ResetTradePlan();

            _selectedIndex = -1;
        }

        private void ResetTradePlan()
        {
            comboBoxPlan.Text = "";
            radioButtonNeutral1.Checked = true;
            radioButtonNeutral2.Checked = true;
            radioButtonNeutral3.Checked = true;
            radioButtonNeutral4.Checked = true;
            radioButtonNeutral5.Checked = true;
            radioButtonNeutral6.Checked = true;
            radioButtonNeutral7.Checked = true;
            radioButtonNeutral8.Checked = true;
            radioButtonNeutral9.Checked = true;

            comboBoxSignalType.SelectedIndex = 0;
            comboBoxSignalType.Select();
            radioButtonShort1.Checked = true;
            radioButtonBuy.Checked = true;
            textBoxEntryPrice.Text = "";
            textBoxTP.Text = "";
            textBoxSL.Text = "";
            textBoxPositionSize.Text = "";
            richTextBoxComment.Text = "";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxEntryPrice.Text == "" || textBoxTP.Text == "" || textBoxSL.Text == "" || textBoxPositionSize.Text == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            LiquidityTradePlan plan = new LiquidityTradePlan();
            MarketAnalysis analysis = new MarketAnalysis
            {
                MarketCycle = radioButtonUp1.Checked ? LiquidityTrendType.UP : (radioButtonNeutral1.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                LiqHeatmap = radioButtonUp2.Checked ? LiquidityTrendType.UP : (radioButtonNeutral2.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                LiqOrderBook = radioButtonUp3.Checked ? LiquidityTrendType.UP : (radioButtonNeutral3.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                LiqPeakBar = radioButtonUp4.Checked ? LiquidityTrendType.UP : (radioButtonNeutral4.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                NetLongShort = radioButtonUp5.Checked ? LiquidityTrendType.UP : (radioButtonNeutral5.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                BBDeviation = radioButtonUp6.Checked ? LiquidityTrendType.UP : (radioButtonNeutral6.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                SimilarCase = radioButtonUp7.Checked ? LiquidityTrendType.UP : (radioButtonNeutral7.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                NewsEvents = radioButtonUp8.Checked ? LiquidityTrendType.UP : (radioButtonNeutral8.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN),
                WhalesIntent = radioButtonUp9.Checked ? LiquidityTrendType.UP : (radioButtonNeutral9.Checked ? LiquidityTrendType.NEUTRAL : LiquidityTrendType.DOWN)
            };

            plan.Name = comboBoxPlan.Text != "" ? comboBoxPlan.Text : $"{comboBoxSignalType.Text}_{(radioButtonBuy.Checked ? "BUY" : "SELL")}_{_tradePlans.Count + 1}";
            plan.MarketAnalysis = analysis;
            plan.SignalType = (LiquiditySignalType)comboBoxSignalType.SelectedIndex;
            plan.TradeDuration = radioButtonShort1.Checked ? LiquidityTradeDuration.SHORT : (radioButtonMid1.Checked ? LiquidityTradeDuration.MID : LiquidityTradeDuration.LONG);
            plan.Side = radioButtonBuy.Checked ? LiquiditySide.BUY : LiquiditySide.SELL;
            plan.EntryPrice = decimal.Parse(textBoxEntryPrice.Text);
            plan.TakeProfit = decimal.Parse(textBoxTP.Text);
            plan.StopLoss = decimal.Parse(textBoxSL.Text);
            plan.PositionSize = decimal.Parse(textBoxPositionSize.Text);
            plan.Comment = richTextBoxComment.Text;

            var multiplier = plan.Side == LiquiditySide.BUY ? 1 : -1;
            labelTP.Text = ((plan.TakeProfit - plan.EntryPrice) * plan.PositionSize * multiplier).ToString("0.0");
            labelSL.Text = ((plan.StopLoss - plan.EntryPrice) * plan.PositionSize * multiplier).ToString("0.0");

            if (_selectedIndex == -1)
            {
                _tradePlans.Add(plan);
                _selectedIndex = _tradePlans.Count - 1;
            }
            else
                _tradePlans[_selectedIndex] = plan;

            RefreshTradePlanComboBox();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (_selectedIndex < 0)
                return;

            _tradePlans.RemoveAt(_selectedIndex);
            _selectedIndex = _tradePlans.Count - 1;

            RefreshTradePlanComboBox();
            RefreshTradePlan();
        }

        private void comboBoxPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedIndex = comboBoxPlan.SelectedIndex;
            RefreshTradePlan();
        }

        private void RefreshTradePlan()
        {
            if (_selectedIndex < 0)
            {
                ResetTradePlan();
            }
            else
            {
                var plan = _tradePlans[_selectedIndex];

                switch (plan.MarketAnalysis.MarketCycle)
                {
                    case LiquidityTrendType.UP: radioButtonUp1.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral1.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown1.Checked = true; break;
                }

                switch (plan.MarketAnalysis.LiqHeatmap)
                {
                    case LiquidityTrendType.UP: radioButtonUp2.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral2.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown2.Checked = true; break;
                }

                switch (plan.MarketAnalysis.LiqOrderBook)
                {
                    case LiquidityTrendType.UP: radioButtonUp3.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral3.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown3.Checked = true; break;
                }

                switch (plan.MarketAnalysis.LiqPeakBar)
                {
                    case LiquidityTrendType.UP: radioButtonUp4.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral4.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown4.Checked = true; break;
                }

                switch (plan.MarketAnalysis.NetLongShort)
                {
                    case LiquidityTrendType.UP: radioButtonUp5.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral5.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown5.Checked = true; break;
                }

                switch (plan.MarketAnalysis.BBDeviation)
                {
                    case LiquidityTrendType.UP: radioButtonUp6.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral6.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown6.Checked = true; break;
                }

                switch (plan.MarketAnalysis.SimilarCase)
                {
                    case LiquidityTrendType.UP: radioButtonUp7.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral7.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown7.Checked = true; break;
                }

                switch (plan.MarketAnalysis.NewsEvents)
                {
                    case LiquidityTrendType.UP: radioButtonUp8.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral8.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown8.Checked = true; break;
                }

                switch (plan.MarketAnalysis.WhalesIntent)
                {
                    case LiquidityTrendType.UP: radioButtonUp9.Checked = true; break;
                    case LiquidityTrendType.NEUTRAL: radioButtonNeutral9.Checked = true; break;
                    case LiquidityTrendType.DOWN: radioButtonDown9.Checked = true; break;
                }

                switch (plan.TradeDuration)
                {
                    case LiquidityTradeDuration.SHORT: radioButtonShort1.Checked = true; break;
                    case LiquidityTradeDuration.MID: radioButtonMid1.Checked = true; break;
                    case LiquidityTradeDuration.LONG: radioButtonLong1.Checked = true; break;
                }

                switch (plan.Side)
                {
                    case LiquiditySide.BUY: radioButtonBuy.Checked = true; break;
                    case LiquiditySide.SELL: radioButtonSell.Checked = true; break;
                }

                comboBoxSignalType.SelectedIndex = (int)plan.SignalType;
                comboBoxSignalType.Select();

                textBoxEntryPrice.Text = plan.EntryPrice.ToString();
                textBoxTP.Text = plan.TakeProfit.ToString();
                textBoxSL.Text = plan.StopLoss.ToString();
                textBoxPositionSize.Text = plan.PositionSize.ToString();
                richTextBoxComment.Text = plan.Comment.ToString();
            }
        }

        private void buttonReview_Click(object sender, EventArgs e)
        {
            if (_selectedIndex == -1)
            {
                MessageBox.Show("Please select a trade plan!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            InitReviewQuestions();

            CalculateValues();
        }

        private void InitReviewQuestions()
        {
            var plan = _tradePlans[_selectedIndex];

            _reviewQuestions.Clear();

            _reviewQuestions.AddRange(Global.TradeReview.PreTradeQuestions);
            _reviewQuestions.AddRange(Global.TradeReview.SignalQuestions);
            _reviewQuestions.AddRange(Global.TradeReview.SizeAndTPSLQuestions);

            switch (plan.SignalType)
            {
                case LiquiditySignalType.STRONG_TREND:
                    _reviewQuestions.AddRange(Global.TradeReview.StrongTrendQuestions);
                    _reviewQuestions.AddRange(Global.TradeReview.StrongTrendNotes);
                    break;
                case LiquiditySignalType.TREND_REVERSAL:
                    _reviewQuestions.AddRange(Global.TradeReview.TrendReversalQuestions);
                    _reviewQuestions.AddRange(Global.TradeReview.TrendReversalNotes);
                    break;
                case LiquiditySignalType.NEUTRAL:
                    _reviewQuestions.AddRange(Global.TradeReview.NeutralQuestions);
                    _reviewQuestions.AddRange(Global.TradeReview.NeutralNotes);
                    break;
            }

            _reviewQuestions.AddRange(Global.TradeReview.PositionManagement);

            _questionIndex = 0;

            foreach (var question in _reviewQuestions)
                question.Answer = QuestionAnswer.SKIP;

            RefreshQuestion();
        }

        private void RefreshQuestion()
        {
            if (_questionIndex < 0 || _questionIndex >= _reviewQuestions.Count)
                return;

            var question = _reviewQuestions[_questionIndex];

            labelQuestionNumber.Text = $"Question {_questionIndex + 1} of {_reviewQuestions.Count}";
            labelHeader.Text = $"{question.Header} {(question.Important ? "(Important)" : "")}";
            labelQuestion.Text = question.Question;
            labelQuestion.ForeColor = question.Important ? Color.OrangeRed : Color.Black;
            labelAnswer.Text = question.Answer == QuestionAnswer.SKIP ? "" : question.Answer.ToString();
        }

        private Color GetTrendColor(LiquidityMarketTrend trend)
        {
            switch (trend)
            {
                case LiquidityMarketTrend.UP_TREND:
                case LiquidityMarketTrend.STRONG_UP_TREND:
                    return Color.LimeGreen;
                case LiquidityMarketTrend.DOWN_TREND:
                case LiquidityMarketTrend.STRONG_DOWN_TREND:
                    return Color.OrangeRed;
                default:
                    return Color.Black;
            }
        }

        private void CalculateValues()
        {
            // calculate market trend
            var plan = _tradePlans[_selectedIndex];

            int indicator = 0;

            indicator += (int)plan.MarketAnalysis.MarketCycle * 2;
            indicator += (int)plan.MarketAnalysis.LiqHeatmap * 4;
            indicator += (int)plan.MarketAnalysis.LiqOrderBook * 4;
            indicator += (int)plan.MarketAnalysis.LiqPeakBar * 3;
            indicator += (int)plan.MarketAnalysis.NetLongShort * 3;
            indicator += (int)plan.MarketAnalysis.BBDeviation * 2;
            indicator += (int)plan.MarketAnalysis.SimilarCase * 4;
            indicator += (int)plan.MarketAnalysis.NewsEvents * 2;
            indicator += (int)plan.MarketAnalysis.WhalesIntent * 2;

            if (indicator >= 8 && indicator < 15)
                _marketTrend = LiquidityMarketTrend.UP_TREND;
            else if (indicator >= 15)
                _marketTrend = LiquidityMarketTrend.STRONG_UP_TREND;
            else if (indicator <= -8 && indicator > -15)
                _marketTrend = LiquidityMarketTrend.DOWN_TREND;
            else if (indicator <= -15)
                _marketTrend = LiquidityMarketTrend.STRONG_DOWN_TREND;
            else
                _marketTrend = LiquidityMarketTrend.NEUTRAL;

            var multiplier = plan.Side == LiquiditySide.BUY ? 1 : -1;
            labelMarketTrend.Text = _marketTrend.ToString();
            labelMarketTrend.ForeColor = GetTrendColor(_marketTrend);
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (_questionIndex == 0)
                return;

            _questionIndex--;

            RefreshQuestion();
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (_questionIndex == _reviewQuestions.Count - 1)
                return;

            _questionIndex++;

            RefreshQuestion();
        }

        private void buttonYes_Click(object sender, EventArgs e)
        {
            if (_questionIndex < 0 || _questionIndex >= _reviewQuestions.Count)
                return;

            _reviewQuestions[_questionIndex].Answer = QuestionAnswer.YES;

            if (_questionIndex < _reviewQuestions.Count - 1)
                _questionIndex++;
            
            RefreshQuestion();
        }

        private void buttonNo_Click(object sender, EventArgs e)
        {
            if (_questionIndex < 0 || _questionIndex >= _reviewQuestions.Count)
                return;

            _reviewQuestions[_questionIndex].Answer = QuestionAnswer.NO;

            if (_questionIndex < _reviewQuestions.Count - 1)
                _questionIndex++;
            
            RefreshQuestion();
        }

        private void buttonSkip_Click(object sender, EventArgs e)
        {
            if (_questionIndex < 0 || _questionIndex >= _reviewQuestions.Count)
                return;

            _reviewQuestions[_questionIndex].Answer = QuestionAnswer.SKIP;

            if (_questionIndex < _reviewQuestions.Count - 1)
                _questionIndex++;
            
            RefreshQuestion();
        }

        private string GetTradeComment(decimal score, int warnings)
        {
            if (warnings >= 2)
                return "DO NOT TRADE";

            if (score >= 90)
                return "Trade with a large position size.";

            if (score >= 75)
                return "Trade with a normal position size.";
            
            if (score >= 60)
                return "Trade with a small position size.";
            
            return "DO NOT TRADE";
        }

        private Color GetTradeScoreColor(decimal score, int warnings)
        {
            if (warnings >= 2)
                return Color.OrangeRed;

            if (score >= 90)
                return Color.ForestGreen;
            if (score >= 75)
                return Color.DarkOrange;
            if (score >= 60)
                return Color.Gold;

            return Color.OrangeRed;
        }

        private void buttonEvaluate_Click(object sender, EventArgs e)
        {
            decimal score = 0, sum = 0;
            int warnings = 0, totalWarnings = 0;

            foreach (var question in _reviewQuestions)
            {
                if (question.Important)
                    totalWarnings++;

                if (question.Answer != QuestionAnswer.SKIP)
                    sum += question.Weight;

                if (question.Answer == QuestionAnswer.YES)
                    score += question.Weight;
                else if (question.Important)
                    warnings++;
            }

            score = sum == 0 ? 0 : score / sum * 100;
            Color scoreColor = GetTradeScoreColor(score, warnings);

            labelTradingComment.Text = GetTradeComment(score, warnings);
            labelTradingComment.ForeColor = scoreColor;
            labelTradingScore.Text = $"{score.ToString("0")}  (Warnings: {warnings}/{totalWarnings})";
            labelTradingScore.ForeColor = scoreColor;
        }
    }
}