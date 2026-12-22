using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Forms
{
    public partial class ExecutionScriptForm : Form
    {
        ExecutiveScript _script;
        string _scriptId = "";

        public ExecutionScriptForm(ExecutiveScript script)
        {
            InitializeComponent();

            _script = script;
        }

        public ExecutiveScript GetExecutionScript()
        {
            return _script;
        }

        public string GetScriptId()
        {
            return _scriptId;
        }

        private void ScriptForm_Load(object sender, EventArgs e)
        {
            InitSymbolListBox();
            InitValueListBox();
            InitFunctionListBox();
            InitPositionListBox();
            InitTimeframeListBox();
            InitLogLevelListBox();
            InitOrderSideListBox();
            InitOrderTypeListBox();
            InitTradeTypeListBox();
            InitExecutiveFunctionListBox();
            InitScriptTextBox();
            InitAlarmTypeComboBox();
            InitTradeTypeComboBox();

            textBoxId.Text = _script == null ? $"New_Script{DataCenter.ActiveAccount?.ExecutionScripts.Count + 1}" : _script.Id;
            textBoxCheckInterval.Text = _script == null ? "60" : _script.Interval.ToString();
            textBoxMaxErrorCount.Text = _script == null ? "0" : _script.MaxErrorCount.ToString();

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
                if (_script != null && _script.Symbols.Contains(listBoxSymbol.Items[i]))
                    listBoxSymbol.SetSelected(i, true);
            }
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

            richTextBoxExecutionScript.Focus();
        }

        private void InitTradeTypeComboBox()
        {
            Array tradeTypes = Enum.GetValues(typeof(LiquidityTradeType));

            int index = 0, selectedIndex = 0;
            var tradeType = _script == null ? Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES) : _script.TradeType;
            foreach (int type in tradeTypes)
            {
                var item = comboBoxTradeType.Items.Add((LiquidityTradeType)type);

                if (Constants.ConvertTradeTypeToString((LiquidityTradeType)type) == tradeType)
                    selectedIndex = index;

                index++;
            }

            comboBoxTradeType.SelectedIndex = selectedIndex;
            comboBoxTradeType.Select();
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
            listBoxValue.Items.Add("order_book_ask_quantity(start_price=0, end_price=0, diff=0, trade_type, symbol=null)");
            listBoxValue.Items.Add("order_book_bid_quantity(start_price=0, end_price=0, diff=0, trade_type, symbol=null)");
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

        private void InitLogLevelListBox()
        {
            listBoxLogLevel.Items.Add("debug");
            listBoxLogLevel.Items.Add("info");
            listBoxLogLevel.Items.Add("warning");
            listBoxLogLevel.Items.Add("error");
        }

        private void InitOrderSideListBox()
        {
            listBoxOrderSide.Items.Add("buy");
            listBoxOrderSide.Items.Add("sell");
        }

        private void InitOrderTypeListBox()
        {
            listBoxOrderType.Items.Add("market");
            listBoxOrderType.Items.Add("limit");
            listBoxOrderType.Items.Add("stop");
            listBoxOrderType.Items.Add("take_profit");
            listBoxOrderType.Items.Add("stop_market");
            listBoxOrderType.Items.Add("take_profit_market");
            listBoxOrderType.Items.Add("trailing_stop_market");
        }

        private void InitTradeTypeListBox()
        {
            listBoxTradeType.Items.Add("spot");
            listBoxTradeType.Items.Add("futures");
        }

        private void InitExecutiveFunctionListBox()
        {
            listBoxExecutiveFunction.Items.Add("execute_order(symbol=null, order_side, order_type, price, quantity, tp_price=0, sl_price=0, isolated=false)");
            listBoxExecutiveFunction.Items.Add("cancel_order(symbol=null, side=null, entryPrice=0, quantity=0, isAlgo=false)");
            listBoxExecutiveFunction.Items.Add("close_positions(symbols=null, side=null, quantity=0, total_tp=null, total_sl=null)");
            listBoxExecutiveFunction.Items.Add("enable_script(enabled=false, script_id=null)");
            listBoxExecutiveFunction.Items.Add("delay(milliseconds)");
            listBoxExecutiveFunction.Items.Add("merge_symbols(symbol1, symbol2, ...)");
            listBoxExecutiveFunction.Items.Add("set_symbols(symbols, script_id=null)");
            listBoxExecutiveFunction.Items.Add("add_symbols(symbols, script_id=null)");
            listBoxExecutiveFunction.Items.Add("remove_symbols(symbols, script_id=null)");
            listBoxExecutiveFunction.Items.Add("add_log(message, ..., log_level=info)");
            listBoxExecutiveFunction.Items.Add("send_telegram_message(chat_id, message)");
            listBoxExecutiveFunction.Items.Add("concat_string(string1, string2, ...)");
            listBoxExecutiveFunction.Items.Add("to_upper(string)");
            listBoxExecutiveFunction.Items.Add("to_lower(string)");
        }

        private void InitScriptTextBox()
        {
            richTextBoxExecutionScript.Text = _script == null ? "" : _script.ExecutionScript;
        }

        private void InsertFunctionIntoTextBox(string fullName)
        {
            var functionName = fullName.Substring(0, fullName.IndexOf('('));

            var prefix = richTextBoxExecutionScript.Text.Substring(0, richTextBoxExecutionScript.SelectionStart);
            var surffix = richTextBoxExecutionScript.Text.Substring(richTextBoxExecutionScript.SelectionStart);
            var function = $"{functionName}()";

            richTextBoxExecutionScript.Text = prefix + function + surffix;
            richTextBoxExecutionScript.SelectionStart = prefix.Length + function.Length - 1;
            richTextBoxExecutionScript.Focus();
        }

        private void InsertValueIntoTextBox(string value)
        {
            var prefix = richTextBoxExecutionScript.Text.Substring(0, richTextBoxExecutionScript.SelectionStart);
            var surffix = richTextBoxExecutionScript.Text.Substring(richTextBoxExecutionScript.SelectionStart);

            richTextBoxExecutionScript.Text = prefix + value + surffix;
            richTextBoxExecutionScript.SelectionStart = prefix.Length + value.Length;
            richTextBoxExecutionScript.Focus();
        }

        private void listBoxValues_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxValue.SelectedItem == null)
                return;

            var fullName = listBoxValue.SelectedItem.ToString();
            InsertFunctionIntoTextBox(fullName);
        }

        private void listBoxIndicator_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxIndicator.SelectedItem == null)
                return;

            var fullName = listBoxIndicator.SelectedItem.ToString();
            InsertFunctionIntoTextBox(fullName);
        }

        private void listBoxTimeframe_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxTimeframe.SelectedItem == null)
                return;

            var value = listBoxTimeframe.SelectedItem.ToString();
            InsertValueIntoTextBox(value);
        }

        private void listBoxLogLevel_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxLogLevel.SelectedItem == null)
                return;

            var value = listBoxLogLevel.SelectedItem.ToString();
            InsertValueIntoTextBox(value);
        }

        private void listBoxOrderSide_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxOrderSide.SelectedItem == null)
                return;

            var value = listBoxOrderSide.SelectedItem.ToString();
            InsertValueIntoTextBox(value);
        }

        private void listBoxOrderType_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxOrderType.SelectedItem == null)
                return;

            var value = listBoxOrderType.SelectedItem.ToString();
            InsertValueIntoTextBox(value);
        }

        private void listBoxTradeType_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxTradeType.SelectedItem == null)
                return;

            var value = listBoxTradeType.SelectedItem.ToString();
            InsertValueIntoTextBox(value);
        }

        private void listBoxExecutiveFunction_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxExecutiveFunction.SelectedItem == null)
                return;

            var fullName = listBoxExecutiveFunction.SelectedItem.ToString();
            InsertFunctionIntoTextBox(fullName);
        }

        private void listBoxPosition_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxPosition.SelectedItem == null)
                return;

            var fullName = listBoxPosition.SelectedItem.ToString();
            InsertFunctionIntoTextBox(fullName);
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (!CheckValidation())
            {
                DialogResult = DialogResult.None;
                return;
            }

            if (_script == null)
            {
                _script = new ExecutiveScript();
                _script.Id = textBoxId.Text;
            }

            _script.Exchange = Constants.ConvertExchangeTypeToString(DataCenter.ActiveAccount.Exchange);
            _script.TradeType = comboBoxTradeType.Text.ToLower();
            _scriptId = textBoxId.Text;
            _script.ExecutionScript = richTextBoxExecutionScript.Text;
            _script.Interval = double.Parse(textBoxCheckInterval.Text);
            _script.MaxErrorCount = int.Parse(textBoxMaxErrorCount.Text);
            _script.AlarmType = (AlarmType)comboBoxAlarmType.SelectedIndex;

            _script.Symbols.Clear();

            if (listBoxSymbol.SelectedItems.Count == 0)
            {
                MessageBox.Show("You haven't selected any symbol.", "WARNING");
            }
            else
            {
                foreach (var item in listBoxSymbol.SelectedItems)
                    _script.Symbols.Add(item.ToString());
            }
        }

        private bool CheckValidation()
        {
            if (richTextBoxExecutionScript.Text == "")
            {
                richTextBoxExecutionScript.Focus();
                return false;
            }

            if (textBoxId.Text == "")
            {
                textBoxId.Focus();
                return false;
            }

            if (textBoxId.Text.Contains(" "))
            {
                MessageBox.Show("Script id cannot contains space character.", "ERROR");
                return false;
            }

            var script = DataCenter.ActiveAccount.ExecutionScripts.Find(s => s.Id == textBoxId.Text);
            if ((_script == null && script != null) || (script != null && script != _script))
            {
                MessageBox.Show("Dupulicated script id!", "Error");
                return false;
            }

            return true;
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

        private void ExecutionScriptForm_Resize(object sender, EventArgs e)
        {
            ResizeComponents();
        }

        private void ResizeComponents()
        {
            richTextBoxExecutionScript.Width = Width - listBoxSymbol.Right - 40;
            richTextBoxExecutionScript.Height = Height - panelBottom.Height - 130;
            panelBottom.Width = Width - listBoxSymbol.Width - 40;
            panelBottom.Top = richTextBoxExecutionScript.Top + richTextBoxExecutionScript.Height;
            buttonManual.Left = Width - buttonManual.Width - 40;
            buttonShowTradePane.Left = buttonManual.Left - buttonShowTradePane.Width - 5;
            buttonCancel.Left = panelBottom.Width - buttonCancel.Width - 10;
            buttonOK.Left = buttonCancel.Left - buttonOK.Width - 5;
            listBoxValue.Height = Height - listBoxValue.Top - 95;
            listBoxExecutiveFunction.Width = panelBottom.Width - listBoxExecutiveFunction.Left - 10;
        }

        private void buttonShowTradePane_Click(object sender, EventArgs e)
        {
            MainForm.GetInstance().GetTabControl().SelectedIndex = 3;
        }
    }
}
