using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

using LiquidityTradingClient.Models;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;

namespace LiquidityTradingClient.Forms
{
    public partial class ConditionScriptForm : Form
    {
        DiscoveryScript _script;

        public ConditionScriptForm(DiscoveryScript script)
        {
            InitializeComponent();

            _script = script;
        }

        public DiscoveryScript GetDiscoveryScript()
        {
            return _script;
        }

        private void ScriptForm_Load(object sender, EventArgs e)
        {
            InitSymbolListBox();
            InitValueListBox();
            InitPositionListBox();
            InitFunctionListBox();
            InitTimeframeListBox();
            InitTradeTypeListBox();
            InitScriptTextBox();
            InitAlarmTypeComboBox();
            InitTradeTypeComboBox();

            textBoxName.Text = _script == null ? "New Script" : _script.Name;
            textBoxCheckInterval.Text = _script == null ? "60" : _script.CheckIntervalSeconds.ToString();

            ResizeComponents();
        }

        private void InitSymbolListBox()
        {
            foreach (var symbol in DataCenter.Symbols)
            {
                listBoxSymbol.Items.Add(symbol.Value.Id);
            }

            for (var i = 0; i < listBoxSymbol.Items.Count; i++)
            {
                if (_script == null || _script.AppliedSymbols.Contains(listBoxSymbol.Items[i]))
                    listBoxSymbol.SetSelected(i, true);
            }
        }

        private void InitValueListBox()
        {
            listBoxValue.Items.Add("current_symbol()");
            listBoxValue.Items.Add("current_price(symbol=null)");
            listBoxValue.Items.Add("price_change(timeframe, compare_index=1, symbol=null)");
            listBoxValue.Items.Add("open(timeframe, index=0, symbol=null)");
            listBoxValue.Items.Add("high(timeframe, index=0, symbol=null)");
            listBoxValue.Items.Add("low(timeframe, index=0, symbol=null)");
            listBoxValue.Items.Add("close(timeframe, index=0, symbol=null)");
            listBoxValue.Items.Add("volume(timeframe, index=0, symbol=null)");
            listBoxValue.Items.Add("time(timeframe, index=0, symbol=null)");
            listBoxValue.Items.Add("open_interest(timeframe, index=0, symbol=null, exchange=null)");
            listBoxValue.Items.Add("funding_rate(timeframe, index=0, symbol=null, exchange=null)");
            listBoxValue.Items.Add("net_long_change(timeframe, index=0, symbol=null, exchange=null)");
            listBoxValue.Items.Add("net_short_change(timeframe, index=0, symbol=null, exchange=null)");
            listBoxValue.Items.Add("taker_buy_volume(timeframe, index=0, symbol=null, exchange=null)");
            listBoxValue.Items.Add("taker_sell_volume(timeframe, index=0, symbol=null, exchange=null)");
            listBoxValue.Items.Add("liquidation_leverage(timeframe, start_price, end_price, index=0, cache_timeout=0, symbol, exchange)");
            listBoxValue.Items.Add("liquidation_price(timeframe, current_price, min_liquidity_volume, is_support=true, cache_timeout=0, symbol, exchange)");
            listBoxValue.Items.Add("order_book_ask_quantity(start_price=0, end_price=0, diff=0, trade_type=spot, symbol=null)");
            listBoxValue.Items.Add("order_book_bid_quantity(start_price=0, end_price=0, diff=0, trade_type=spot, symbol=null)");
            listBoxValue.Items.Add("order_book_max_price(trade_type, symbol=null)");
            listBoxValue.Items.Add("order_book_min_price(trade_type, symbol=null)");
            listBoxValue.Items.Add("max_open(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("max_high(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("max_low(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("max_close(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("min_open(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("min_high(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("min_low(timeframe, start_index=0, count=100, symbol=null)");
            listBoxValue.Items.Add("min_close(timeframe, start_index=0, count=100, symbol=null)");
        }

        private void InitPositionListBox()
        {
            listBoxPosition.Items.Add("account_info(asset=USDT, field)");
            listBoxPosition.Items.Add("// account field: balance, availableBalance, crossUnPnl");
            listBoxPosition.Items.Add("position_count(symbols=null, order_side=null)");
            listBoxPosition.Items.Add("position_pnl(symbols=null, order_side=null, no_position_error=true)");
            listBoxPosition.Items.Add("position_quantity(symbol=null, order_side=null, no_position_error=true)");
            listBoxPosition.Items.Add("position_info(symbol, field, order_side=null), no_position_error=true");
            listBoxPosition.Items.Add("// position field: size, amount, entryPrice, marketPrice, liquidationPrice, unRealizedProfit, leverage, positionSide, updateTime");
            listBoxPosition.Items.Add("open_order_info(symbol, field, order_side=null, price=0, type=null, index=-1, no_order_error=true)");
            listBoxPosition.Items.Add("// open order field: status, type, clientOrderId, price, stopPrice, originalSize, filledSize, side, updateTime");
        }

        private void InitFunctionListBox()
        {
            listBoxIndicator.Items.Add("moving_average(timeframe, period, index=0, symbol=null)");
            listBoxIndicator.Items.Add("bollinger_bands(timeframe, period, multiplier, serie_index, index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_lc_up_index(timeframe, period, multiplier, start_index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_lc_main_index(timeframe, period, start_index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_lc_down_index(timeframe, period, multiplier, start_index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_lc_height_change(timeframe, period, multiplier, start_index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_height(timeframe, period, multiplier, start_index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_height_average(timeframe, period, multiplier, start_index=0, count=24, symbol=null)");
            listBoxIndicator.Items.Add("bb_deviation(timeframe, period, multiplier, index=0, symbol=null)");
            listBoxIndicator.Items.Add("bb_min_deviation(timeframe, period, multiplier, start_index=0, count, symbol=null)");
            listBoxIndicator.Items.Add("bb_max_deviation(timeframe, period, multiplier, start_index=0, count, symbol=null)");
            listBoxIndicator.Items.Add("corelation(symbol1, symbol2=null, timeframe, start_index=0, count=500)");
        }

        private void InitTimeframeListBox()
        {
            listBoxTimeframe.Items.Add("m1");
            listBoxTimeframe.Items.Add("m5");
            listBoxTimeframe.Items.Add("m15");
            listBoxTimeframe.Items.Add("m30");
            listBoxTimeframe.Items.Add("h1");
            listBoxTimeframe.Items.Add("h2");
            listBoxTimeframe.Items.Add("h4");
            listBoxTimeframe.Items.Add("h6");
            listBoxTimeframe.Items.Add("h12");
            listBoxTimeframe.Items.Add("d1");
        }

        private void InitTradeTypeListBox()
        {
            listBoxTradeType.Items.Add("spot");
            listBoxTradeType.Items.Add("futures");

        }

        private void InitScriptTextBox()
        {
            richTextBoxConditionScript.Text = _script == null ? "" : _script.ConditionScript;
            richTextBoxResultFormat.Text = _script == null ? "{\r\n \"price\": \"current_price()\"\r\n}" : _script.ResultFormat;
        }

        private void InitTradeTypeComboBox()
        {
            Array tradeTypes = Enum.GetValues(typeof(LiquidityTradeType));

            int index = 0, selectedIndex = 0;
            var tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES);
            foreach (int type in tradeTypes)
            {
                var item = comboBoxTradeType.Items.Add((LiquidityTradeType)type);

                if (Constants.ConvertTradeTypeToString((LiquidityTradeType)type) == tradeType)
                    selectedIndex = index;

                index++;
            }

            comboBoxTradeType.SelectedIndex = selectedIndex;
            comboBoxTradeType.Select();
            comboBoxTradeType.Enabled = false;
        }

        private void InitAlarmTypeComboBox()
        {
            Array alarmTypes = Enum.GetValues(typeof(AlarmType));

            int index = 0, selectedIndex = 0;

            foreach (AlarmType type in alarmTypes)
            {
                var item = comboBoxAlarmType.Items.Add(StringHelpers.GetAlarmTypeString(type));

                if (_script != null && _script.AlarmType == type)
                    selectedIndex = index;

                index++;
            }

            comboBoxAlarmType.SelectedIndex = selectedIndex;
            comboBoxAlarmType.Select();

            richTextBoxConditionScript.Focus();
        }

        private void buttonSelectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listBoxSymbol.Items.Count; i++)
            {
                listBoxSymbol.SetSelected(i, true);
            }
        }

        private void buttonUnselectAll_Click(object sender, EventArgs e)
        {
            listBoxSymbol.ClearSelected();
        }

        private void InsertFunctionIntoScriptTextBox(string fullName)
        {
            var textBox = richTextBoxConditionScript;
            var functionName = fullName.Substring(0, fullName.IndexOf('('));

            var prefix = textBox.Text.Substring(0, textBox.SelectionStart);
            var surffix = textBox.Text.Substring(textBox.SelectionStart);
            var function = $"{functionName}()";

            textBox.Text = prefix + function + surffix;
            textBox.SelectionStart = prefix.Length + function.Length - 1;
            textBox.Focus();
        }

        private void listBoxValues_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxValue.SelectedItem == null)
                return;

            var fullName = listBoxValue.SelectedItem.ToString();
            InsertFunctionIntoScriptTextBox(fullName);
        }

        private void listBoxPosition_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxPosition.SelectedItem == null)
                return;

            var fullName = listBoxPosition.SelectedItem.ToString();
            InsertFunctionIntoScriptTextBox(fullName);
        }

        private void listBoxIndicator_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxIndicator.SelectedItem == null)
                return;

            var fullName = listBoxIndicator.SelectedItem.ToString();
            InsertFunctionIntoScriptTextBox(fullName);
        }

        private void listBoxTimeframe_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxTimeframe.SelectedItem == null)
                return;

            var fullName = listBoxTimeframe.SelectedItem.ToString();
            InsertValuesIntoScriptTextBox(fullName);
        }

        private void listBoxTradeType_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxTradeType.SelectedItem == null)
                return;

            var fullName = listBoxTradeType.SelectedItem.ToString();
            InsertValuesIntoScriptTextBox(fullName);
        }

        private void InsertValuesIntoScriptTextBox(string fullName)
        {
            var richTextBox = richTextBoxConditionScript;
            var prefix = richTextBox.Text.Substring(0, richTextBoxConditionScript.SelectionStart);
            var surffix = richTextBoxConditionScript.Text.Substring(richTextBoxConditionScript.SelectionStart);

            richTextBoxConditionScript.Text = prefix + fullName + surffix;
            richTextBoxConditionScript.SelectionStart = prefix.Length + fullName.Length;
            richTextBoxConditionScript.Focus();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (!CheckValidation())
            {
                DialogResult = DialogResult.None;
                return;
            }

            if (_script == null)
                _script = new DiscoveryScript();

            _script.ConditionScript = richTextBoxConditionScript.Text;
            _script.ResultFormat = richTextBoxResultFormat.Text;
            _script.Name = textBoxName.Text;
            _script.CheckIntervalSeconds = int.Parse(textBoxCheckInterval.Text);

            _script.AppliedSymbols.Clear();
            foreach (var item in listBoxSymbol.SelectedItems)
                _script.AppliedSymbols.Add(item.ToString());

            _script.AlarmType = (AlarmType)comboBoxAlarmType.SelectedIndex;
        }

        private bool CheckValidation()
        {
            if (richTextBoxConditionScript.Text == "")
            {
                richTextBoxConditionScript.Focus();
                return false;
            }

            if (richTextBoxResultFormat.Text == "")
            {
                richTextBoxResultFormat.Focus();
                return false;
            }

            if (textBoxName.Text == "")
            {
                textBoxName.Focus();
                return false;
            }

            var script = DataCenter.ActiveAccount.DiscoveryScripts.Find(s => s.Name == textBoxName.Text);
            if ((_script == null && script != null) || (script != null && script != _script))
            {
                MessageBox.Show("Dupulicated script name!", "Error");
                return false;
            }

            try
            {
                int.Parse(textBoxCheckInterval.Text);
            }
            catch
            {
                textBoxCheckInterval.Focus();
                return false;
            }

            if (listBoxSymbol.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one symbol.", "ERROR");
                return false;
            }

            try
            {
                JObject.Parse(richTextBoxResultFormat.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Result Format String must be valid json format string.", "ERROR");
                richTextBoxResultFormat.Focus();

                return false;
            }

            return true;
        }

        private void listBoxSymbol_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelSymbolCount.Text = $"{listBoxSymbol.SelectedItems.Count} of {listBoxSymbol.Items.Count} Symbols Selected.";
        }

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            if (textBoxSymbol.Text == "")
                return;

            var symbols = textBoxSymbol.Text.Split(',').Select(s => s.Trim().ToUpper()).ToList();
            for (var i = 0; i < listBoxSymbol.Items.Count; i++)
            {
                var item = listBoxSymbol.Items[i].ToString();
                if (symbols.Contains(item) || symbols.Find(s => item.StartsWith(s) || item.Contains(s)) != null)
                {
                    listBoxSymbol.SetSelected(i, true);
                    symbols.Remove(item);
                }
            }

            textBoxSymbol.Text = string.Join(",", symbols);
        }

        private void ConditionScriptForm_Resize(object sender, EventArgs e)
        {
            ResizeComponents();
        }

        private void ResizeComponents()
        {
            richTextBoxConditionScript.Width = Width - listBoxSymbol.Right - 40;
            richTextBoxConditionScript.Height = Height - panelBottom.Height - 120;
            richTextBoxResultFormat.Width = richTextBoxConditionScript.Width;
            panelBottom.Width = Width - listBoxSymbol.Width - 40;
            panelBottom.Top = richTextBoxConditionScript.Top + richTextBoxConditionScript.Height;
            buttonCancel.Left = panelBottom.Width - buttonCancel.Width - 10;
            buttonOK.Left = buttonCancel.Left - buttonOK.Width - 5;
            listBoxSymbol.Height = Height - listBoxSymbol.Top - 110;
            listBoxIndicator.Width = panelBottom.Width - listBoxValue.Width - listBoxTimeframe.Width - 40;
            listBoxTimeframe.Left = listBoxIndicator.Right + 20;
            labelStaticTimeframe.Left = listBoxTimeframe.Left;
            listBoxTradeType.Left = listBoxTimeframe.Left;
            labelStaticTradeType.Left = labelStaticTimeframe.Left;
            labelSymbolCount.Top = listBoxSymbol.Bottom + 5;
        }
    }
}
