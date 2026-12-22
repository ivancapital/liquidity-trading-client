using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Services;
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

namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    public partial class SpotPanel : UserControl
    {
        string _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.SPOT);
        SpotAccountInfo _spotAccount;

        int _onAccountRequest = 0;

        public SpotPanel()
        {
            InitializeComponent();
        }

        private void SpotPanel_Load(object sender, EventArgs e)
        {
            comboBoxTransferType.SelectedIndex = 0;
            comboBoxTransferType.Select();

            comboBoxNetwork.SelectedIndex = 0;
            comboBoxNetwork.Select();

            comboBoxTransferAsset.SelectedIndex = 0;
            comboBoxTransferAsset.Select();

            var index = DataCenter.ActiveAccount == null || DataCenter.ActiveAccount.Exchange != LiquidityExchangeType.HYPERLIQUID ? 0 : 1;

            comboBoxWithdrawAsset.SelectedIndex = index;
            comboBoxWithdrawAsset.Select();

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

        private void ExecuteOrder(bool isBuy)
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

            buttonSell.Enabled = false;
            buttonBuy.Enabled = false;

            var symbol = comboBoxSymbol.Text;
            var orderSide = isBuy ? "BUY" : "SELL";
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

        private void checkBoxUSDT_CheckedChanged(object sender, EventArgs e)
        {
            textBoxSize.Enabled = !checkBoxUSDT.Checked;
            textBoxAmount.Enabled = checkBoxUSDT.Checked;
        }

        private void textBoxAmount_TextChanged(object sender, EventArgs e)
        {
            var symbol = comboBoxSymbol.Text;
            var symbolData = DataCenter.GetSymbolData(symbol);
            var price = symbolData != null ? symbolData.Price : 0;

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
                    var result = await LiquidityTradingService.TransferFund(
                        AppSettings.ActiveSessionKey, transferType, asset, amount);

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
            if (Interlocked.Exchange(ref _onAccountRequest, 1) == 1)
                return;

            var spotAsset = comboBoxSpotAsset.Text;

            var task = Task.Run(async () =>
            {
                try
                {
                    var spotAccount = await LiquidityTradingService.GetAccountInfo(AppSettings.ActiveSessionKey, spotAsset);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (spotAccount == null)
                            return;
                        UpdateAccountInfo(spotAccount);
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().GetManualTradePane().EnableAllRequests(false);
                        MainForm.GetInstance().ShowAlert($"[Spot Account Info] {e.Message}");
                    }));
                }

                Volatile.Write(ref _onAccountRequest, 0);
            });
        }

        private void UpdateAccountInfo(SpotAccountInfo spotAccount)
        {
            _spotAccount = spotAccount;
            labelSpotBalance.Text = _spotAccount.Free.ToString("0.########");
        }

        private void buttonWithdraw_Click(object sender, EventArgs e)
        {
            if (comboBoxWithdrawAsset.Text == "")
            {
                comboBoxWithdrawAsset.Focus();
                return;
            }

            if (comboBoxAddress.Text == "")
            {
                comboBoxAddress.Focus();
                return;
            }

            if (textBoxWithdrawAmount.Text == "")
            {
                textBoxWithdrawAmount.Focus();
                return;
            }

            buttonWithdraw.Enabled = false;

            var asset = comboBoxWithdrawAsset.Text;
            var network = comboBoxNetwork.Text;
            var address = comboBoxAddress.Text;
            var amount = decimal.Parse(textBoxWithdrawAmount.Text);

            var task = Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.WithdrawFund(
                        AppSettings.ActiveSessionKey, asset, network, address, amount);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshAccountInfo();

                        buttonWithdraw.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Withdraw Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonWithdraw.Enabled = true;
                    }));
                }
            });
        }

        private void buttonMaxTransferAmount_Click(object sender, EventArgs e)
        {
            var free = Utils.FloorDecimal(_spotAccount.Free, 6);
            textBoxWithdrawAmount.Text = free.ToString("");
        }

        private void comboBoxSpotAsset_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAccountInfo();
        }
    }
}
