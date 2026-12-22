using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Services;

namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    public partial class FuturesPanel : UserControl
    {
        Dictionary<string, List<LeverageInfo>> _leverages = new Dictionary<string, List<LeverageInfo>>();
        FuturesAccountInfo _futuresAccount = null;
        SpotAccountInfo _spotAccount = null;

        int _onAccountRequest = 0;
        int _errorCount = 0;

        string _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES);
        decimal _lastBalance = 0;

        public FuturesPanel()
        {
            InitializeComponent();
        }

        private void FuturesPanel_Load(object sender, EventArgs e)
        {
            comboBoxTradingSize.SelectedIndex = 0;
            comboBoxTradingSize.Select();

            comboBoxTransferType.SelectedIndex = 0;
            comboBoxTransferType.Select();

            var index = DataCenter.ActiveAccount == null || DataCenter.ActiveAccount.Exchange != LiquidityExchangeType.HYPERLIQUID ? 0 : 1;

            comboBoxTransferAsset.SelectedIndex = index;
            comboBoxTransferAsset.Select();

            comboBoxSpotAsset.SelectedIndex = index;
            comboBoxSpotAsset.Select();
        }

        public void RefreshSymbolComboBox()
        {
            comboBoxSymbol.Items.Clear();

            int selIndex = 0, index = 0;
            foreach (var symbol in DataCenter.Symbols)
            {
                comboBoxSymbol.Items.Add(symbol.Value.Id);
                if (symbol.Value.Id == DataCenter.GetDefaultSymbol())
                    selIndex = index;
                else
                    index++;
            }

            comboBoxSymbol.SelectedIndex = selIndex;
            comboBoxSymbol.Select();
        }

        public void SetSymbol(string symbol)
        {
            comboBoxSymbol.Text = symbol;
        }

        public void SetPrice(string price)
        {
            textBoxPrice.Text = price;
        }

        public void SetSize(string size)
        {
            textBoxSize.Text = size;
        }

        public void SetTP(string tp)
        {
            textBoxTakeProfit.Text = tp;
        }

        public void SetSL(string sl)
        {
            textBoxStopLoss.Text = sl;
        }

        private void radioLimit_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPrice.Enabled = true;
        }

        private void radioMarket_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPrice.Enabled = false;
        }

        private void radioButtonStopLimit_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPrice.Enabled = true;
        }

        private void buttonLong_Click(object sender, EventArgs e)
        {
            ExecuteOrder(true);
        }

        private void buttonShort_Click(object sender, EventArgs e)
        {
            ExecuteOrder(false);
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            var tradePane = MainForm.GetInstance().GetManualTradePane();
            var symbol = tradePane.GetSymbol();

            if (symbol == "")
            {
                MessageBox.Show("Please select one in the position list.", "WARNING");
                return;
            }

            if (textBoxSize.Text == "")
            {
                MessageBox.Show("Please input quantity.", "WARNING");
                textBoxSize.Focus();
                return;
            }

            if (MessageBox.Show("Are you sure to close the position?", "WARNING", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            var orderSide = tradePane.GetOrderSide() == "BUY" ? "SELL" : "BUY";
            var orderType = "MARKET";
            var price = 0;
            decimal inputQuantity = 0;

            decimal.TryParse(textBoxSize.Text, out inputQuantity);
            var quantity = Math.Min(tradePane.GetSize(), inputQuantity);

            buttonClose.Enabled = false;

            var task = Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.ExecuteOrder(
                        AppSettings.ActiveSessionKey, _tradeType, symbol,
                        orderSide, orderType, price, quantity);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        var tradePane = MainForm.GetInstance().GetManualTradePane();

                        tradePane.RefreshPositionData();
                        tradePane.RefreshOpenOrderData();

                        buttonClose.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"CloseOrder Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonClose.Enabled = true;
                    }));
                }
            });
        }

        private void ExecuteOrder(bool isLong)
        {
            if (!radioMarket.Checked && textBoxPrice.Text == "")
            {
                textBoxPrice.Focus();
                return;
            }

            if (textBoxSize.Text == "")
            {
                textBoxSize.Focus();
                return;
            }

            if (comboBoxSymbol.Text == "")
            {
                comboBoxSymbol.Focus();
                return;
            }

            buttonShort.Enabled = false;
            buttonLong.Enabled = false;

            var symbol = comboBoxSymbol.Text;
            var orderSide = isLong ? "BUY" : "SELL";
            var orderType = radioLimit.Checked ? "LIMIT" : radioMarket.Checked ? "MARKET" : "STOP_MARKET";
            var price = radioMarket.Checked ? 0 : decimal.Parse(textBoxPrice.Text);
            var quantity = decimal.Parse(textBoxSize.Text);

            var task = Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.ExecuteOrder(
                        AppSettings.ActiveSessionKey, _tradeType, symbol,
                        orderSide, orderType, price, quantity);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        var tradePane = MainForm.GetInstance().GetManualTradePane();

                        tradePane.RefreshPositionData();
                        tradePane.RefreshOpenOrderData();

                        buttonShort.Enabled = true;
                        buttonLong.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"ExecuteOrder Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonShort.Enabled = true;
                        buttonLong.Enabled = true;
                    }));
                }
            });
        }

        private void button25Percent_Click(object sender, EventArgs e)
        {
            var size = MainForm.GetInstance().GetManualTradePane().GetSize();
            if (size == 0)
                return;

            textBoxSize.Text = (size / 4).ToString();
        }

        private void button50Percent_Click(object sender, EventArgs e)
        {
            var size = MainForm.GetInstance().GetManualTradePane().GetSize();
            if (size == 0)
                return;

            textBoxSize.Text = (size / 4 * 2).ToString();
        }

        private void button75Percent_Click(object sender, EventArgs e)
        {
            var size = MainForm.GetInstance().GetManualTradePane().GetSize();
            if (size == 0)
                return;

            textBoxSize.Text = (size / 4 * 3).ToString();
        }

        private void button100Percent_Click(object sender, EventArgs e)
        {
            var size = MainForm.GetInstance().GetManualTradePane().GetSize();
            if (size == 0)
                return;

            textBoxSize.Text = size.ToString();
        }

        private void buttonTPSLOrder_Click(object sender, EventArgs e)
        {
            var tradePane = MainForm.GetInstance().GetManualTradePane();
            var symbol = tradePane.GetSymbol();

            if (symbol == "")
            {
                MessageBox.Show("Please select one in the position list.", "WARNING");
                return;
            }

            var takeProfit = textBoxTakeProfit.Text == "" ? 0 : decimal.Parse(textBoxTakeProfit.Text);
            var stopLoss = textBoxStopLoss.Text == "" ? 0 : decimal.Parse(textBoxStopLoss.Text);
            var quantity = textBoxSize.Text == "" ? tradePane.GetPositionQuantity(symbol) : decimal.Parse(textBoxSize.Text);
            var orderSide = tradePane.GetOrderSide() == "BUY" ? "SELL" : "BUY";

            if (checkBoxTakeProfit.Checked && takeProfit != 0)
            {
                var orderType = checkBoxTPSLMarket.Checked ? Constants.TAKE_PROFIT_MARKET : Constants.TAKE_PROFIT;
                ExecuteTPSLOrder(symbol, orderSide, orderType, takeProfit, quantity);
            }

            if (checkBoxStopLoss.Checked && stopLoss != 0)
            {
                var orderType = checkBoxTPSLMarket.Checked ? Constants.STOP_MARKET : Constants.STOP;
                ExecuteTPSLOrder(symbol, orderSide, orderType, stopLoss, quantity);
            }
        }

        private void ExecuteTPSLOrder(string symbol, string orderSide, string orderType, decimal price, decimal quantity)
        {
            buttonTPSLOrder.Enabled = false;

            var tradePane = MainForm.GetInstance().GetManualTradePane();
            var orderId = tradePane.GetTPSLOrderId(symbol, orderType);

            var task = Task.Run(async () =>
            {
                try
                {
                    if (DataCenter.ActiveAccount.Exchange != LiquidityExchangeType.MEXC && 
                        orderId != "" && (orderType == Constants.TAKE_PROFIT_MARKET || orderType == Constants.STOP_MARKET))
                    {
                        var result = await LiquidityTradingService.CancelOrder(
                            AppSettings.ActiveSessionKey, _tradeType, symbol, orderId, true);
                    }

                    decimal size = orderType == Constants.TAKE_PROFIT_MARKET || orderType == Constants.STOP_MARKET ? 0.0m : quantity;
                    var orderResponse = await LiquidityTradingService.ExecuteOrder(
                        AppSettings.ActiveSessionKey, _tradeType, symbol, orderSide, orderType, price, size);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        var tradePane = MainForm.GetInstance().GetManualTradePane();
                        tradePane.RefreshOpenOrderData();

                        buttonTPSLOrder.Enabled = true;
                        checkBoxTPSLMarket.Checked = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"ExecuteTPSLOrder Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonTPSLOrder.Enabled = true;
                        checkBoxTPSLMarket.Checked = true;
                    }));
                }
            });
        }

        private void checkBoxTakeProfit_CheckedChanged(object sender, EventArgs e)
        {
            textBoxTakeProfit.Enabled = checkBoxTakeProfit.Checked;
            buttonTPSLOrder.Enabled = checkBoxTakeProfit.Checked || checkBoxStopLoss.Checked;
        }

        private void checkBoxStopLoss_CheckedChanged(object sender, EventArgs e)
        {
            textBoxStopLoss.Enabled = checkBoxStopLoss.Checked;
            buttonTPSLOrder.Enabled = checkBoxTakeProfit.Checked || checkBoxStopLoss.Checked;
        }

        private void textBoxTakeProfit_TextChanged(object sender, EventArgs e)
        {
            UpdateTPSL();
        }

        private void textBoxStopLoss_TextChanged(object sender, EventArgs e)
        {
            UpdateTPSL();
        }

        public void UpdateTPSL()
        {
            decimal tpPrice, slPrice;
            decimal.TryParse(textBoxTakeProfit.Text, out tpPrice);
            decimal.TryParse(textBoxStopLoss.Text, out slPrice);

            var tradePane = MainForm.GetInstance().GetManualTradePane();
            var price = tradePane.GetPrice();
            var size = tradePane.GetSize();
            var orderSide = tradePane.GetOrderSide();

            if (tpPrice == 0 || price == 0)
            {
                labelTakeProfit.Text = "";
            }
            else
            {
                var tp = orderSide == "BUY" ? (tpPrice - price) * size : (price - tpPrice) * size;

                labelTakeProfit.Text = tp.ToString("0.0");
                labelTakeProfit.ForeColor = tp >= 0 ? Color.Green : Color.Red;
            }

            if (slPrice == 0 || price == 0)
            {
                labelStopLoss.Text = "";
            }
            else
            {
                var sl = orderSide == "BUY" ? (slPrice - price) * size : (price - slPrice) * size;

                labelStopLoss.Text = sl.ToString("0.0");
                labelStopLoss.ForeColor = sl >= 0 ? Color.Green : Color.Red;
            }
        }

        private void checkBoxUSDT_CheckedChanged(object sender, EventArgs e)
        {
            textBoxSize.Enabled = !checkBoxUSDT.Checked;
            textBoxAmount.Enabled = checkBoxUSDT.Checked;
        }

        private void textBoxAmount_TextChanged(object sender, EventArgs e)
        {
            var symbol = comboBoxSymbol.Text;
            var price = DataCenter.GetSymbolData(symbol).Price;

            try
            {
                decimal amount;
                decimal.TryParse(textBoxAmount.Text, out amount);
                decimal size = amount / price;

                textBoxSize.Text = size.ToString("0.00");
            }
            catch (Exception)
            {
            }
        }

        private void buttonTransfer_Click(object sender, EventArgs e)
        {
            if (comboBoxTransferAsset.Text == "")
            {
                comboBoxTransferAsset.Focus();
                return;
            }

            if (textBoxTransferAmount.Text == "")
            {
                textBoxTransferAmount.Focus();
                return;
            }

            buttonTransfer.Enabled = false;

            var transferType = comboBoxTransferType.Text;
            var asset = comboBoxTransferAsset.Text;
            var amount = decimal.Parse(textBoxTransferAmount.Text);

            var task = Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.TransferFund(AppSettings.ActiveSessionKey, transferType, asset, amount);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshAccountInfo();
                        buttonTransfer.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Transfer Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonTransfer.Enabled = true;
                    }));
                }
            });
        }

        private void buttonSetLeverage_Click(object sender, EventArgs e)
        {
            var leverage = comboBoxLeverage.Text;
            var symbol = comboBoxSymbol.Text;

            if (leverage == "" || symbol == "")
                return;

            buttonSetLeverage.Enabled = false;

            Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.SetLeverage(AppSettings.ActiveSessionKey, symbol, leverage);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        buttonSetLeverage.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"SetLeverage Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);
                    }));
                }
            });
        }

        private void UpdateLeverageInfo(string symbol)
        {
            var index = 0;
            var leverages = _leverages[symbol];

            var tradePane = MainForm.GetInstance().GetManualTradePane();
            var positions = tradePane.GetPositionList();

            foreach (var position in positions)
            {
                if (position.Symbol == symbol)
                {
                    for (int i = 0; i < _leverages[symbol].Count; i++)
                    {
                        if (_leverages[symbol][i].InitialLeverage == position.Leverage)
                        {
                            index = i;
                            break;
                        }
                    }
                }
            }

            comboBoxLeverage.Items.Clear();
            foreach (var leverage in _leverages[symbol])
                comboBoxLeverage.Items.Add(leverage.InitialLeverage);

            comboBoxLeverage.Text = _leverages[symbol][index].InitialLeverage.ToString();
            labelNotionalCap.Text = $"NotionalCap : {_leverages[symbol][index].NotionalCap}";
        }

        private void comboBoxSymbol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (AppSettings.ActiveSessionKey == null || DataCenter.ActiveAccount.Exchange != LiquidityExchangeType.BINANCE)
                return;

            var symbol = comboBoxSymbol.Text;

            if (_leverages.ContainsKey(symbol))
            {
                UpdateLeverageInfo(symbol);
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.GetLeverageInfo(AppSettings.ActiveSessionKey, symbol);
                    _leverages[symbol] = result;

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        UpdateLeverageInfo(symbol);
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"GetLeverageInfo Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);
                    }));
                }
            });
        }

        private void comboBoxLeverage_SelectedIndexChanged(object sender, EventArgs e)
        {
            var index = comboBoxLeverage.SelectedIndex;
            var symbol = comboBoxSymbol.Text;

            try
            {
                comboBoxLeverage.Text = _leverages[symbol][index].InitialLeverage.ToString();
                labelNotionalCap.Text = $"NotionalCap : {_leverages[symbol][index].NotionalCap}";
            }
            catch
            {
            }
        }

        private void textBoxTradingCapital_TextChanged(object sender, EventArgs e)
        {
            CalculatePositionSize();
        }

        private void textBoxMinSLPO_TextChanged(object sender, EventArgs e)
        {
            CalculatePositionSize();
        }

        private void textBoxTPRatio_TextChanged(object sender, EventArgs e)
        {
            CalculatePositionSize();
        }

        private void textBoxSLRatio_TextChanged(object sender, EventArgs e)
        {
            CalculatePositionSize();
        }

        private void CalculatePositionSize()
        {
            if (textBoxTradingCapital.Text == "" || textBoxMinSLPO.Text == "" || textBoxSLRatio.Text == "")
                return;

            var tradingCaptial = double.Parse(textBoxTradingCapital.Text);
            var minSLPO = double.Parse(textBoxMinSLPO.Text);
            var slRatio = double.Parse(textBoxSLRatio.Text);

            var maxSL = tradingCaptial / slRatio;
            var positionSize = maxSL / minSLPO;

            labelMaxSLValue.Text = maxSL.ToString("0");
            labelPositionSize.Text = positionSize.ToString("0.00");
        }

        public void UpdateTradingCapital(decimal tradingCapital)
        {
            textBoxTradingCapital.Text = tradingCapital.ToString("0");
        }

        private void comboBoxTradingSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTradingSize.SelectedIndex == 0)
                textBoxSLRatio.Text = "10";
            else if (comboBoxTradingSize.SelectedIndex == 1)
                textBoxSLRatio.Text = "5";
            if (comboBoxTradingSize.SelectedIndex == 2)
                textBoxSLRatio.Text = "3";
        }

        public void RefreshAccountInfo()
        {
            if (Interlocked.Exchange(ref _onAccountRequest, 1) == 1)
                return;

            var futuresAsset = DataCenter.GetMainAsset();
            var spotAsset = comboBoxSpotAsset.Text;

            if (spotAsset == "")
                spotAsset = futuresAsset;

            var task = Task.Run(async () =>
            {
                try
                {
                    var response = await LiquidityTradingService.GetAccountDetails(AppSettings.ActiveSessionKey, _tradeType, "");
                    var futuresAccount = JsonConvert.DeserializeObject<FuturesAccountInfo>(response);
                    var spotAccount = await LiquidityTradingService.GetAccountInfo(AppSettings.ActiveSessionKey, spotAsset);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        UpdateAccountInfo(futuresAccount, spotAccount);
                    }));

                    _errorCount = 0;
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (_errorCount > 2)
                        {
                            MainForm.GetInstance().GetManualTradePane().EnableAllRequests(false);
                            MainForm.GetInstance().ShowAlert($"[RefreshAccountInfo] {e.Message}");
                        }
                        else
                        {
                            _errorCount++;
                        }
                    }));
                }

                Volatile.Write(ref _onAccountRequest, 0);
            });
        }

        private void UpdateAccountInfo(FuturesAccountInfo futuresAccount, SpotAccountInfo spotAccount)
        {
            if (spotAccount != null)
            {
                _spotAccount = spotAccount;
                var free = Utils.FloorDecimal(_spotAccount.Free, 6);
                labelSpotBalance.Text = free.ToString();
            }

            if (futuresAccount == null)
            {
                labelBalance.Text = "Error in fetching futrues account";
                return;
            }

            var marginRatio = futuresAccount.TotalMarginBalance == 0 ? 0 : futuresAccount.TotalMaintMargin / futuresAccount.TotalMarginBalance * 100;

            labelBalance.Text = futuresAccount.TotalWalletBalance.ToString("0.00");
            labelUnRealizedPNL.Text = futuresAccount.TotalCrossUnPnl.ToString("0.00");
            labelMarginBalance.Text = futuresAccount.TotalMarginBalance.ToString("0.00");
            labelUnRealizedPNL.ForeColor = futuresAccount.TotalCrossUnPnl >= 0 ? Color.Green : Color.Red;
            labelMarginRatio.Text = marginRatio.ToString("0.00");
            labelMarginRatio.ForeColor = GetMarginRatioColor(marginRatio);

            _futuresAccount = futuresAccount;

            if (futuresAccount.TotalWalletBalance != _lastBalance)
            {
                _lastBalance = futuresAccount.TotalWalletBalance;
                UpdateTradingCapital(_lastBalance);
            }
        }

        private Color GetMarginRatioColor(decimal marginRatio)
        {
            if (marginRatio < 20)
                return Color.Green;
            else if (marginRatio < 40)
                return Color.DarkOrange;

            return Color.Red;
        }

        private void buttonMaxTransferAmount_Click(object sender, EventArgs e)
        {
            if (_spotAccount == null || _futuresAccount == null)
                return;

            var asset = comboBoxTransferAsset.Text;

            if (comboBoxTransferType.SelectedIndex == 0)
            {
                var free = Utils.FloorDecimal(_spotAccount.Free, 6);
                textBoxTransferAmount.Text = free.ToString();
            }    
            else
            {
                textBoxTransferAmount.Text = _futuresAccount.AvailableBalance.ToString();
            }
        }

        private void comboBoxSpotAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAccountInfo();
        }

        private void buttonFuturesPnl_Click(object sender, EventArgs e)
        {
            buttonFuturesPnl.Enabled = false;

            var task = Task.Run(async () =>
            {
                try
                {
                    var response = await LiquidityTradingService.GetAccountFuturesPnl(AppSettings.ActiveSessionKey);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Today =                  {response.Today.ToString("0.00")}\r\nRecent7Days =      {response.Recent7Days.ToString("0.00")}\r\nRecent30Days =    {response.Recent30Days.ToString("0.00")}\r\nRecent60Days =    {response.Recent60Days.ToString("0.00")}\r\nRecent90Days =    {response.Recent90Days.ToString("0.00")}\r\nRecent180Days =  {response.Recent180Days.ToString("0.00")}\r\nRecent365Days =  {response.Recent365Days.ToString("0.00")}\r\n\r\nAllTime =                {response.AllTime.ToString("0.00")}";
                        MessageBox.Show(message, "Information");

                        buttonFuturesPnl.Enabled = true;
                    }));
                }
                catch (Exception)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        buttonFuturesPnl.Enabled = true;
                    }));
                }
            });
        }
    }
}
