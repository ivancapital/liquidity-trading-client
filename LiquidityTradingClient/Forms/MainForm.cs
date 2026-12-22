using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LiquidityTradingClient.Containers.Main.AutoTrade;
using LiquidityTradingClient.Containers.Main.Discover;
using LiquidityTradingClient.Containers.Main.ManualTrade;
using LiquidityTradingClient.Containers.Symbol;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Services;

namespace LiquidityTradingClient.Forms
{
    public partial class MainForm : Form
    {
        private static MainForm instance_ = null;

        const int UPDATE_SYMBOL_DATA_INTERVAL = 60 * 60 * 1000; // 1 hour

        public MainForm()
        {
            InitializeComponent();
        }

        public static MainForm GetInstance()
        {
            if (instance_ == null)
            {
                return CreateInstance();
            }

            return instance_;
        }

        private static MainForm CreateInstance()
        {
            instance_ = new MainForm();
            return instance_;
        }

        public DiscoveryPane GetDiscoveryPane()
        {
            return discoveryPane;
        }

        public AutoTradePane GetAutoTradePane()
        {
            return autoTradePane;
        }

        public SymbolListPane GetSymbolListPane()
        {
            return symbolPane;
        }

        public TradePane GetManualTradePane()
        {
            return tradePane;
        }

        public TabControl GetTabControl()
        {
            return tabControlMain;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            var task = Task.Run(async () =>
            {
                await LiquidityTradingService.Initialize();
            });

            BinanceService.Initialize();

            timerUpdateSymbolData.Interval = UPDATE_SYMBOL_DATA_INTERVAL;

            if (AppSettings.ActiveSessionKey == null)
            {
                AccountSettingsForm accountSettingsForm = new AccountSettingsForm();
                accountSettingsForm.ShowDialog();
            }
            else
            {
                LoadSymbolData();
            }
        }

        public void LoadSymbolData()
        {
            if (AppSettings.ActiveSessionKey == null)
                return;

            var task = Task.Run(async () =>
            {
                try
                {
                    var prices = await LiquidityTradingService.GetAllPrices(AppSettings.ActiveSessionKey,
                        Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES));

                    DataCenter.SetSymbols(prices);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        symbolPane.RefreshAllSymbolsList();
                        symbolPane.RefreshFavoritesSymbolList();

                        tradePane.GetFuturesPanel().RefreshSymbolComboBox();
                        tradePane.GetSpotPanel().RefreshSymbolComboBox();
                        tradePane.GetMarginPanel().RefreshSymbolComboBox();

                        UpdateOpenInterestdata();

                        var account = DataCenter.ActiveAccount;
                        labelAccount.Text = $"{account.Exchange} - {account.SessionKey.Substring(0, 6)}";
                        labelAccount.Left = Width - labelAccount.Width - 20;
                    }));
                }
                catch (Exception e)
                {
                    ShowAlert($"Loading symbols failed!\r\n{e.Message}", SoundType.NONE, 1000);
                }
            });
        }

        private void UpdateOpenInterestdata()
        {
            if (DataCenter.ActiveAccount.Exchange != LiquidityExchangeType.BINANCE)
                return;

            var task = Task.Run(async () =>
            {
                try
                {
                    int requestCount = 0;
                    foreach (var item in DataCenter.Symbols)
                    {
                        var response = await BinanceService.GetOpenInterest(item.Value.Id);
                        if (response == null)
                            continue;

                        var days = await BinanceService.GetDays(item.Value.Id);

                        var notionalValueOfOI = item.Value.Price * response.OpenInterest / 1000000;
                        DataCenter.SetSymbolData(item.Value.Id, notionalValueOfOI, days);

                        if (++requestCount % 10 == 0)
                        {
                            Thread.Sleep(1000);

                            BeginInvoke(new MethodInvoker(delegate
                            {
                                symbolPane.UpdateAllSymbolsList();
                            }));
                        }
                    }

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        symbolPane.UpdateAllSymbolsList();
                        symbolPane.RefreshFavoritesSymbolList();
                    }));
                }
                catch (Exception e)
                {
                    ShowAlert($"Update open interest data failed!\r\n{e.Message}", SoundType.NONE, 1000);
                }
            });
        }

        public void ShowAlert(string message, SoundType soundType = SoundType.NONE, int timeout = 1000, bool invoke = false)
        {
            notifyIconAlert.Icon = SystemIcons.Information;
            notifyIconAlert.Visible = true;
            notifyIconAlert.BalloonTipText = message;

            if (invoke)
            {
                BeginInvoke(new MethodInvoker(delegate
                {
                    notifyIconAlert.ShowBalloonTip(timeout);
                    //SoundHelper.PlayAlertSound(soundType);
                }));
            }
            else
            {
                notifyIconAlert.ShowBalloonTip(timeout);
                //SoundHelper.PlayAlertSound(soundType);
            }
        }

        public void SetRequestStatus(bool connected)
        {
            panelRequestStatus.BackColor = connected ? Color.DarkGreen : Color.DarkRed;
        }

        public void SetServerStatus(bool connected)
        {
            if (connected && AppSettings.ActiveSessionKey != null)
            {
                autoTradePane.SyncScriptListWithServer();
            }

            BeginInvoke(new MethodInvoker(delegate
            {
                panelServerStatus.BackColor = connected ? Color.DarkGreen : Color.DarkRed;
                panelStatus.BackColor = connected ? Color.Transparent : Color.LightCoral;

                if (connected)
                {
                    tradePane.EnableAllRequests(true);
                }
            }));
        }

        private void timerUpdateSymbolData_Tick(object sender, EventArgs e)
        {
            if (!LiquidityTradingService.ServerConnected)
                return;

            LoadSymbolData();
        }

        private void comboBoxTradeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int selectedIndex = comboBoxTradeType.SelectedIndex;
            //AppSettings.TradeType = Constants.ConvertTradeTypeToString((LiquidityTradeType)selectedIndex);
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            panelLeft.Visible = Width >= Screen.PrimaryScreen.Bounds.Width / 2;
            symbolListToolStripMenuItem.Checked = panelLeft.Visible;
        }

        private void symbolListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panelLeft.Visible = !panelLeft.Visible;
            symbolListToolStripMenuItem.Checked = panelLeft.Visible;
        }

        private void listPaneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var panelList = tradePane.GetListPanel();
            var panelTrade = tradePane.GetTradePanel();

            panelList.Visible = !panelList.Visible;
            listPaneToolStripMenuItem.Checked = panelList.Visible;

            panelTrade.Dock = panelList.Visible ? DockStyle.Right : DockStyle.Fill;
        }

        private void tradePaneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var panel = tradePane.GetTradePanel();

            panel.Visible = !panel.Visible;
            tradePaneToolStripMenuItem.Checked = panel.Visible;
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountSettingsForm form = new AccountSettingsForm();
            form.ShowDialog();
        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            var index = tabControlMain.SelectedIndex;

            if (index != 0)
                mottoPanel.EnableTimer(false);

            tradePane.EnableTimer(index == 3);
        }
    }
}
