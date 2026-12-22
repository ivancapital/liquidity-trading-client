
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Binance.Net.Enums;
using CryptoExchange.Net.CommonObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Services;

namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    public partial class IsolatedMarginPanel : UserControl
    {
        JObject _marginAccount;
        SpotAccountInfo _spotAccount;

        string _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.ISOLATED_MARGIN);
        string _symbol = "";
        string _base = "";
        string _quote = "";
        bool _symbolEnabled = false;

        public IsolatedMarginPanel()
        {
            InitializeComponent();
        }

        private void OrderPanel_Load(object sender, EventArgs e)
        {
            comboBoxOrderType.SelectedIndex = 0;
            comboBoxOrderType.Select();

            comboBoxTransferType.SelectedIndex = 0;
            comboBoxTransferType.Select();

            var index = DataCenter.ActiveAccount == null || DataCenter.ActiveAccount.Exchange != LiquidityExchangeType.HYPERLIQUID ? 0 : 1;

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
            var amount = textBoxTransferAmount.Text;
            var transFrom = comboBoxTransferType.SelectedIndex == 0 ? "SPOT" : "ISOLATED_MARGIN";
            var transTo = comboBoxTransferType.SelectedIndex == 0 ? "ISOLATED_MARGIN" : "SPOT";

            var task = Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.IsolatedMarginTransfer(
                        AppSettings.ActiveSessionKey, asset, _symbol, transFrom, transTo, amount);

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

        public void RefreshAccountInfo()
        {
            if (DataCenter.ActiveAccount == null || DataCenter.ActiveAccount.Exchange == LiquidityExchangeType.HYPERLIQUID)
                return;

            RefreshMarginAccountInfo();
            RefreshSpotAccountInfo();
        }

        private void RefreshSpotAccountInfo()
        {
            var spotAsset = comboBoxSpotAsset.Text;

            var task = Task.Run(async () =>
            {
                try
                {
                    _spotAccount = await LiquidityTradingService.GetAccountInfo(AppSettings.ActiveSessionKey, spotAsset);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        labelSpotBalance.Text = _spotAccount.Free.ToString("G");
                    }));
                }
                catch (Exception)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().GetManualTradePane().EnableAllRequests(false);
                    }));
                }
            });
        }

        private void comboBoxSymbol_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSymbol(comboBoxSymbol.Text);
        }

        private void UpdateSymbol(string symbol)
        {
            if (symbol == _symbol)
                return;

            _symbol = symbol;
            _quote = _symbol.EndsWith("USDT") ? "USDT" : _symbol.EndsWith("USDC") ? "USDC" : "";
            _base = _symbol.Substring(0, _symbol.Length - _quote.Length);

            labelStaticBaseAsset.Text = $"Total {_base}";
            labelStaticQuoteAsset.Text = $"Total {_quote}";

            MainForm.GetInstance().GetManualTradePane().SetIsolatedSymbol(_symbol);
            RefreshMarginAccountInfo();

            comboBoxTransferAsset.Items.Clear();
            comboBoxTransferAsset.Items.Add(_quote);
            comboBoxTransferAsset.Items.Add(_base);
            comboBoxTransferAsset.SelectedIndex = 0;
            comboBoxTransferAsset.Select();
        }

        private void RefreshMarginAccountInfo()
        {
            if (DataCenter.ActiveAccount == null || 
                DataCenter.ActiveAccount.Exchange == LiquidityExchangeType.HYPERLIQUID ||
                DataCenter.ActiveAccount.Exchange == LiquidityExchangeType.MEXC)
                return;

            if (_symbol == "")
                return;

            var task = Task.Run(async () =>
            {
                try
                {
                    var response = await LiquidityTradingService.GetAccountDetails(AppSettings.ActiveSessionKey, _tradeType, _symbol);
                    _marginAccount = JsonConvert.DeserializeObject<JObject>(response);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        UpdateMarginAccountInfo(_marginAccount);
                    }));
                }
                catch (Exception)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().GetManualTradePane().EnableAllRequests(false);
                    }));
                }
            });
        }

        private Color GetMarginLevelColor(decimal marginLevel)
        {
            if (marginLevel < 1.5m)
                return Color.Red;

            if (marginLevel < 3)
                return Color.DarkOrange;

            return Color.Green;
        }

        private void UpdateMarginAccountInfo(JObject jObject)
        {
            if (jObject == null)
                return;
            labelTotalBaseAsset.Text = ((decimal)jObject["baseTotalAsset"]).ToString("0.00");
            labelBaseBorrowed.Text = ((decimal)jObject["baseBorrowed"]).ToString("0.00");
            labelBaseFree.Text = ((decimal)jObject["baseFree"]).ToString("0.00");
            labelTotalQuoteAsset.Text = ((decimal)jObject["quoteTotalAsset"]).ToString("0.00");
            labelQuoteBorrowed.Text = ((decimal)jObject["quoteBorrowed"]).ToString("0.00");
            labelQuoteFree.Text = ((decimal)jObject["quoteFree"]).ToString("0.00");
            labelLiquidatePrice.Text = ((decimal)jObject["liquidatePrice"]).ToString();

            var marginLevel = (decimal)jObject["marginLevel"];
            labelMarginLevel.Text = $"{marginLevel.ToString("0.00")}";
            labelMarginLevel.ForeColor = GetMarginLevelColor(marginLevel);

            _symbolEnabled = (bool)jObject["enabled"] == true;
            buttonEnableSymbol.Text = _symbolEnabled ? "Disable" : "Enable";
        }

        private void buttonEnableSymbol_Click(object sender, EventArgs e)
        {
            buttonEnableSymbol.Enabled = false;

            var task = Task.Run(async () =>
            {
                try
                {
                    var response = _symbolEnabled ?
                        await LiquidityTradingService.DisableMarginAccount(AppSettings.ActiveSessionKey, _symbol) :
                        await LiquidityTradingService.CreateMarginAccount(AppSettings.ActiveSessionKey, _base, _quote);
                    var jObject = JsonConvert.DeserializeObject<JObject>(response);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        _symbolEnabled = !_symbolEnabled;
                        buttonEnableSymbol.Text = _symbolEnabled ? "Disable" : "Enable";
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Enable Symbol Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonEnableSymbol.Enabled = true;
                    }));
                }
            });
        }

        private void buttonBorrowBase_Click(object sender, EventArgs e)
        {
            buttonBorrowBase.Enabled = false;

            BorrowAsset(_base);
        }

        private void buttonBorrowQuote_Click(object sender, EventArgs e)
        {
            buttonBorrowQuote.Enabled = false;

            BorrowAsset(_quote);
        }

        private void BorrowAsset(string asset)
        {
            var task = Task.Run(async () =>
            {
                try
                {
                    var jsonString = await LiquidityTradingService.MarginMaxBorrow(AppSettings.ActiveSessionKey, _symbol, asset);
                    var jObject = JsonConvert.DeserializeObject<JObject>(jsonString);
                    var amount = jObject["amount"].ToString();

                    if (decimal.Parse(amount) > 0)
                    {
                        var response = await LiquidityTradingService.MarginBorrow(AppSettings.ActiveSessionKey, _symbol, asset, amount);
                    }

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshMarginAccountInfo();

                        buttonBorrowBase.Enabled = true;
                        buttonBorrowQuote.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Borrow Asset Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonBorrowBase.Enabled = true;
                        buttonBorrowQuote.Enabled = true;
                    }));
                }
            });
        }

        private void buttonRepayAll_Click(object sender, EventArgs e)
        {
            buttonRepayAll.Enabled = false;

            var task = Task.Run(async () =>
            {
                try
                {
                    var repayAmount = Math.Min((decimal)_marginAccount["baseBorrowed"], (decimal)_marginAccount["baseFree"]);
                    if (repayAmount > 0)
                    {
                        var response = await LiquidityTradingService.MarginRepay(
                            AppSettings.ActiveSessionKey, _symbol, _base, repayAmount.ToString());
                    }

                    repayAmount = Math.Min((decimal)_marginAccount["quoteBorrowed"], (decimal)_marginAccount["quoteFree"]);
                    if (repayAmount > 0)
                    {
                        var response = await LiquidityTradingService.MarginRepay(
                            AppSettings.ActiveSessionKey, _symbol, _quote, repayAmount.ToString());
                    }

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshMarginAccountInfo();

                        buttonRepayAll.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Repay Asset Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonRepayAll.Enabled = true;
                    }));
                }
            });
        }

        private void buttonBuy_Click(object sender, EventArgs e)
        {
            ExecuteOrder(true);
        }

        private void buttonSell_Click(object sender, EventArgs e)
        {
            ExecuteOrder(false);
        }
        
        private void ExecuteOrder(bool isBuy)
        {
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

            buttonSell.Enabled = false;
            buttonBuy.Enabled = false;

            var symbol = comboBoxSymbol.Text;
            var orderSide = isBuy ? "BUY" : "SELL";
            var orderType = comboBoxOrderType.Text;
            var price = orderType == "MARKET" ? 0 : decimal.Parse(textBoxPrice.Text);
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

                        tradePane.RefreshOpenOrderData();

                        buttonSell.Enabled = true;
                        buttonBuy.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"ExecuteOrder Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonSell.Enabled = true;
                        buttonBuy.Enabled = true;
                    }));
                }
            });
        }

        private void buttonMaxTransferAmount_Click(object sender, EventArgs e)
        {
            var asset = comboBoxTransferAsset.Text;

            if (comboBoxTransferType.SelectedIndex == 0)
                textBoxTransferAmount.Text = _spotAccount.Free.ToString();
            else
            {
                if (asset == _base)
                    textBoxTransferAmount.Text = _marginAccount["baseFree"].ToString();
                else if (asset == _quote)
                    textBoxTransferAmount.Text = _marginAccount["quoteFree"].ToString();
            }
        }

        private void buttonMaxSellSize_Click(object sender, EventArgs e)
        {
            textBoxSize.Text = _marginAccount["baseFree"].ToString();
        }

        private void buttonMaxBuySize_Click(object sender, EventArgs e)
        {
            var symbolData = DataCenter.GetSymbolData(_symbol);
            if (symbolData == null)
                return;

            decimal size = (decimal)_marginAccount["quoteFree"] / symbolData.Price;
            textBoxSize.Text = size.ToString("0.00");
        }
    }
}
