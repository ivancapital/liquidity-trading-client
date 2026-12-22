using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LiquidityTradingClient.Components;
using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Services;

namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    public partial class TradePane : UserControl
    {
        Dictionary<int, bool> _sorts1 = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts2 = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts3 = new Dictionary<int, bool>();

        List<Position> _positions = new List<Position>();

        int _tabIndex = 0;
        int _timer = 0;

        int _onPositionRequest = 0, _onOpenOrderRequest = 0;
        bool _enableAllRequests = true;

        string _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES);
        string _isolatedSymbol = "";

        public TradePane()
        {
            InitializeComponent();
        }

        public FuturesPanel GetFuturesPanel()
        {
            return futuresPanel;
        }

        public SpotPanel GetSpotPanel()
        {
            return spotPanel;
        }

        public IsolatedMarginPanel GetMarginPanel()
        {
            return isolatedMarginPanel;
        }

        public List<Position> GetPositionList()
        {
            return _positions;
        }

        public Panel GetListPanel()
        {
            return panelLeft;
        }

        public Panel GetTradePanel()
        {
            return panelRight;
        }

        private void TradePane_Load(object sender, EventArgs e)
        {
        }

        public void EnableAllRequests(bool enabled)
        {
            _enableAllRequests = enabled;

            EnableTimer(enabled);
            BackColor = enabled ? Color.FromArgb(249, 249, 249) : Color.LightCoral;
            MainForm.GetInstance().SetRequestStatus(enabled);

            buttonEnableRequest.BackColor = enabled ? Color.FromArgb(249, 249, 249) : Color.Green;
        }

        public void RefreshPositionData()
        {
            if (_tabIndex != 0)
                return;

            if (Interlocked.Exchange(ref _onPositionRequest, 1) == 1)
                return;

            var task = Task.Run(async () =>
            {
                try
                {
                    _positions = await LiquidityTradingService.GetPositionList(AppSettings.ActiveSessionKey, _tradeType);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshPositionList(_positions);
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().ShowAlert($"[Futures Position Data] {e.Message}");
                        EnableAllRequests(false);
                    }));
                }

                Volatile.Write(ref _onPositionRequest, 0);
            });
        }

        private string GetScriptNamesBySymbol(string symbol)
        {
            var names = "";
            foreach (var script in DataCenter.ActiveAccount.ExecutionScripts)
            {
                if (script.Running && script.Symbols.Contains(symbol))
                    names = names == "" ? script.Id : $"{names} / {script.Id}";
            }

            return names;
        }

        private void RefreshPositionList(List<Position> positions)
        {
            if (positions == null)
                return;

            int count = listViewPosition.Items.Count;

            for (int i = 0; i < positions.Count; i++)
            {
                var position = positions[i];
                var unit = position.Side.ToLower() == "buy" ? -1 : 1;
                ListViewItem item;

                if (i <= count - 1)
                {
                    listViewPosition.Items[i].SubItems[0].Text = i.ToString();
                    listViewPosition.Items[i].SubItems[1].Text = position.Symbol;
                    listViewPosition.Items[i].SubItems[2].Text = position.Size.ToString();
                    listViewPosition.Items[i].SubItems[3].Text = position.EntryPrice.ToString();
                    listViewPosition.Items[i].SubItems[4].Text = position.MarketPrice.ToString();
                    listViewPosition.Items[i].SubItems[5].Text = position.LiquidationPrice.ToString();
                    listViewPosition.Items[i].SubItems[6].Text = (position.Size * position.EntryPrice).ToString("0.0");
                    listViewPosition.Items[i].SubItems[7].Text = position.UnRealizedProfit.ToString("0.00");
                    listViewPosition.Items[i].SubItems[8].Text = GetScriptNamesBySymbol(position.Symbol);

                    item = listViewPosition.Items[i];
                }
                else
                {
                    item = listViewPosition.Items.Add(new ListViewItem(new string[]
                    {
                        i.ToString(),
                        position.Symbol,
                        position.Size.ToString(),
                        position.EntryPrice.ToString(),
                        position.MarketPrice.ToString(),
                        "",
                        (position.Size * position.EntryPrice).ToString("0.0"),
                        position.UnRealizedProfit.ToString("0.00"),
                        ""
                    }));
                }

                item.UseItemStyleForSubItems = false;
                item.SubItems[2].ForeColor = position.Side == "BUY" ? Color.Green : Color.Red;
                item.SubItems[7].ForeColor = position.UnRealizedProfit >= 0 ? Color.Green : Color.Red;
            }

            for (int i = count - 1; i >= positions.Count; i--)
                listViewPosition.Items.RemoveAt(i);
        }

        public void RefreshOpenOrderData()
        {
            if (DataCenter.ActiveAccount == null || (DataCenter.ActiveAccount.Exchange == LiquidityExchangeType.HYPERLIQUID && _tabIndex != 0))
                return;

            if (Interlocked.Exchange(ref _onOpenOrderRequest, 1) == 1)
                return;

            var task = Task.Run(async () =>
            {
                try
                {
                    var symbol = _tabIndex == 2 ? _isolatedSymbol : "";
                    var openOrders = await LiquidityTradingService.GetOpenOrderList(AppSettings.ActiveSessionKey, _tradeType, symbol);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshOpenOrderList(openOrders);
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        EnableAllRequests(false);
                        MainForm.GetInstance().ShowAlert($"[Futures Open Orders] {e.Message}");
                    }));
                }

                Volatile.Write(ref _onOpenOrderRequest, 0);
            });
        }

        private void RefreshOpenOrderList(List<OpenOrder> openOrders)
        {
            var sorted = openOrders.OrderByDescending(o => o.Price == 0 ? o.StopPrice : o.Price).ToList();
            int count = listViewOpenOrder.Items.Count;

            for (int i = 0; i < sorted.Count; i++)
            {
                var openOrder = sorted[i];
                ListViewItem item;

                if (i <= count - 1)
                {
                    listViewOpenOrder.Items[i].SubItems[0].Text = openOrder.OrderId;
                    listViewOpenOrder.Items[i].SubItems[1].Text = openOrder.Symbol;
                    listViewOpenOrder.Items[i].SubItems[2].Text = openOrder.Type;
                    listViewOpenOrder.Items[i].SubItems[3].Text = openOrder.Side;
                    listViewOpenOrder.Items[i].SubItems[4].Text = openOrder.Type == "LIMIT" ? openOrder.Price.ToString() : openOrder.StopPrice.ToString();
                    listViewOpenOrder.Items[i].SubItems[5].Text = openOrder.OriginalSize.ToString();
                    listViewOpenOrder.Items[i].SubItems[6].Text = openOrder.FilledSize.ToString();
                    listViewOpenOrder.Items[i].SubItems[7].Text = "";

                    item = listViewOpenOrder.Items[i];
                }
                else
                {
                    item = listViewOpenOrder.Items.Add(new ListViewItem(new string[]
                    {
                        openOrder.OrderId,
                        openOrder.Symbol,
                        openOrder.Type,
                        openOrder.Side,
                        openOrder.Price == 0 ? openOrder.StopPrice.ToString() : openOrder.Price.ToString(),
                        openOrder.OriginalSize.ToString(),
                        openOrder.FilledSize.ToString(),
                        ""
                    }));
                }

                item.UseItemStyleForSubItems = false;
                item.SubItems[3].ForeColor = openOrder.Side == "BUY" ? Color.Green : Color.Red;
            }

            for (int i = count - 1; i >= sorted.Count; i--)
                listViewOpenOrder.Items.RemoveAt(i);
        }

        public void RefreshTradeHistoryData()
        {
            if (_tabIndex != 0)
                return;

            buttonTradeHistoryRefresh.Enabled = false;

            var task = Task.Run(async () =>
            {
                try
                {
                    var trades = await LiquidityTradingService.GetTradeHistory(AppSettings.ActiveSessionKey, 200);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        RefreshTradeHistoryList(trades);
                        buttonTradeHistoryRefresh.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        buttonTradeHistoryRefresh.Enabled = true;

                        EnableAllRequests(false);
                        MainForm.GetInstance().ShowAlert($"[Futures Trade History] {e.Message}");
                    }));
                }
            });
        }

        private void RefreshTradeHistoryList(List<TradeHistory> trades)
        {
            trades.Sort((a, b) => a.Time.CompareTo(b.Time));

            listViewTradeHistory.Items.Clear();

            for (int i = trades.Count - 1; i >= 0; i--)
            {
                var trade = trades[i];

                var item = listViewTradeHistory.Items.Add(new ListViewItem(new string[]
                {
                    trade.Id,
                    trade.Symbol,
                    trade.Side,
                    trade.Price.ToString(),
                    trade.Size.ToString(),
                    trade.Profit.ToString("0.00"),
                    trade.Commission.ToString("0.00"),
                    Utils.ConvertEpochToLocalTimeString(long.Parse(trade.Time) / 1000)
                }));

                item.UseItemStyleForSubItems = false;
                item.SubItems[2].ForeColor = trade.Side == "BUY" ? Color.Green : Color.Red;
                item.SubItems[5].ForeColor = trade.Profit > 0 ? Color.Green : Color.Red;
            }
        }

        public void EnableTimer(bool enabled)
        {
            timerTrade.Enabled = enabled && _enableAllRequests;
        }

        private void timerTrade_Tick(object sender, EventArgs e)
        {
            if (!LiquidityTradingService.ServerConnected || AppSettings.ActiveSessionKey == null)
                return;

            const int MAX_TIMER_VALUE = 10000;
            const int UPDATE_POSITION_INTERVAL = 3;
            const int UPDATE_OPEN_ORDER_INTERVAL = 5;
            const int UPDATE_ACCOUNT_INFO_INTERVAL = 5;
            const int UPDATE_PRICE_INTERVAL = 30;
            const int UPDATE_TRADE_HISTORY_INTERVAL = 600;

            if (_timer == MAX_TIMER_VALUE)
                _timer = 0;

            if (_timer % UPDATE_POSITION_INTERVAL == 0)
                RefreshPositionData();

            if (_timer % UPDATE_OPEN_ORDER_INTERVAL == 0)
                RefreshOpenOrderData();

            if (_timer % UPDATE_ACCOUNT_INFO_INTERVAL == 0)
                RefreshAccountInfo();

            if (_timer % UPDATE_PRICE_INTERVAL == 0)
                RefreshAllPrices();

            if (_timer % UPDATE_TRADE_HISTORY_INTERVAL == 0)
                RefreshTradeHistoryData();

            _timer++;
        }

        private void RefreshAccountInfo()
        {
            switch (_tabIndex)
            {
                case 0:
                    futuresPanel.RefreshAccountInfo();
                    break;
                case 1:
                    spotPanel.RefreshAccountInfo();
                    break;
                case 2:
                    isolatedMarginPanel.RefreshAccountInfo();
                    break;
            }
        }

        private void RefreshAllPrices()
        {
            var task = Task.Run(async () =>
            {
                try
                {
                    var prices = await LiquidityTradingService.GetAllPrices(AppSettings.ActiveSessionKey,
                        Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES));

                    DataCenter.SetAllPrices(prices);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().GetSymbolListPane().UpdatePrices();
                    }));
                }
                catch (Exception)
                {
                }
            });
        }

        private void buttonPositionRefresh_Click(object sender, EventArgs e)
        {
            RefreshPositionData();
        }

        private void buttonOpenOrderRefresh_Click(object sender, EventArgs e)
        {
            RefreshOpenOrderData();
        }

        private void buttonOpenOrderDelete_Click(object sender, EventArgs e)
        {
            if (listViewOpenOrder.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one in open order list.");
                return;
            }

            List<(string, string, string)> items = new List<(string, string, string)>();
            foreach (ListViewItem item in listViewOpenOrder.SelectedItems)
            {
                var orderId = item.SubItems[0].Text;
                var symbol = item.SubItems[1].Text;
                var type = item.SubItems[2].Text;

                items.Add((symbol, orderId, type));
            }

            buttonOpenOrderDelete.Enabled = false;

            var task = Task.Run(async () =>
            {
                try
                {
                    foreach (var item in items)
                    {
                        var isAlgo = item.Item3 != Constants.LIMIT;
                        var result = await LiquidityTradingService.CancelOrder(
                        AppSettings.ActiveSessionKey, _tradeType, item.Item1, item.Item2, isAlgo);
                    }

                    RefreshOpenOrderData();

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        buttonOpenOrderDelete.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"Cancel Order Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        buttonOpenOrderDelete.Enabled = true;
                    }));
                }
            });
        }

        private void listViewPosition_MouseUp(object sender, MouseEventArgs e)
        {
            if (listViewPosition.SelectedItems.Count == 0)
                return;

            var symbol = listViewPosition.SelectedItems[0].SubItems[1].Text;
            foreach (ListViewItem item in listViewOpenOrder.Items)
            {
                var orderSymbol = item.SubItems[1].Text;
                var type = item.SubItems[2].Text;

                if (orderSymbol == symbol && type == Constants.TAKE_PROFIT_MARKET)
                {
                    futuresPanel.SetTP(item.SubItems[4].Text);
                }
                else if (orderSymbol == symbol && type == Constants.STOP_MARKET)
                {
                    futuresPanel.SetSL(item.SubItems[4].Text);
                }
            }

            switch (_tabIndex)
            {
                case 0:
                    futuresPanel.SetSymbol(symbol);
                    futuresPanel.UpdateTPSL();
                    break;
                case 1:
                    spotPanel.SetSymbol(symbol);
                    break;
                case 2:
                    isolatedMarginPanel.SetSymbol(symbol);
                    break;
            }

        }

        private void listViewOpenOrder_MouseUp(object sender, MouseEventArgs e)
        {
            if (listViewOpenOrder.SelectedItems.Count == 0)
                return;

            var symbol = listViewOpenOrder.SelectedItems[0].SubItems[1].Text;

            futuresPanel.SetSymbol(symbol);
        }

        private void listViewPosition_DoubleClick(object sender, EventArgs e)
        {
            if (listViewPosition.SelectedItems.Count == 0)
                return;

            var size = listViewPosition.SelectedItems[0].SubItems[2].Text;
            futuresPanel.SetSize(size);
        }

        private void listViewOpenOrder_DoubleClick(object sender, EventArgs e)
        {
            if (listViewOpenOrder.SelectedItems.Count == 0)
                return;

            var price = listViewOpenOrder.SelectedItems[0].SubItems[4].Text;
            var size = listViewOpenOrder.SelectedItems[0].SubItems[5].Text;

            futuresPanel.SetPrice(price);
            futuresPanel.SetSize(size);
        }

        public decimal GetPrice()
        {
            if (listViewPosition.SelectedItems.Count == 0)
            {
                if (listViewPosition.Items.Count == 1)
                    return decimal.Parse(listViewPosition.Items[0].SubItems[3].Text);

                return 0;
            }

            var price = listViewPosition.SelectedItems[0].SubItems[3].Text;

            return decimal.Parse(price);
        }

        public decimal GetSize()
        {
            if (listViewPosition.SelectedItems.Count == 0)
            {
                if (listViewPosition.Items.Count == 1)
                    return decimal.Parse(listViewPosition.Items[0].SubItems[2].Text);

                return 0;
            }

            var size = listViewPosition.SelectedItems[0].SubItems[2].Text;

            return decimal.Parse(size);
        }

        public string GetSymbol()
        {
            if (listViewPosition.SelectedItems.Count == 0)
            {
                if (listViewPosition.Items.Count == 1)
                    return listViewPosition.Items[0].SubItems[1].Text;

                return "";
            }

            var symbol = listViewPosition.SelectedItems[0].SubItems[1].Text;

            return symbol;
        }

        public string GetOrderSide()
        {
            if (listViewPosition.SelectedItems.Count == 0)
            {
                if (listViewPosition.Items.Count == 1)
                    return listViewPosition.Items[0].SubItems[2].ForeColor == Color.Green ? "BUY" : "SELL";

                return "";
            }

            var orderSide = listViewPosition.SelectedItems[0].SubItems[2].ForeColor == Color.Green ? "BUY" : "SELL";

            return orderSide;
        }

        private void buttonDeleteAll_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listViewOpenOrder.Items)
            {
                var orderId = item.SubItems[0].Text;
                var symbol = item.SubItems[1].Text;
                var isAlgo = item.SubItems[2].Text != Constants.LIMIT;

                var task = Task.Run(async () =>
                {
                    try
                    {
                        var result = await LiquidityTradingService.CancelOrder(
                            AppSettings.ActiveSessionKey, _tradeType, symbol, orderId, isAlgo);

                        RefreshOpenOrderData();
                    }
                    catch (Exception e)
                    {
                        BeginInvoke(new MethodInvoker(delegate
                        {
                            string message = $"Cancel All Orders Error. {e.Message}";
                            MainForm.GetInstance().ShowAlert(message, SoundType.NONE);
                        }));
                    }
                });
            }
        }

        private void listViewPosition_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts1[e.Column] = _sorts1.ContainsKey(e.Column) ? !_sorts1[e.Column] : true;
            listViewPosition.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts1[e.Column]);
        }

        private void listViewOpenOrder_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts2[e.Column] = _sorts2.ContainsKey(e.Column) ? !_sorts2[e.Column] : true;
            listViewOpenOrder.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts2[e.Column]);
        }

        public string GetTPSLOrderId(string symbol, string type)
        {
            foreach (ListViewItem item in listViewOpenOrder.Items)
            {
                var orderId = item.SubItems[0].Text;
                var orderSymbol = item.SubItems[1].Text;
                var orderType = item.SubItems[2].Text;

                if (symbol == orderSymbol && type == orderType)
                    return orderId;
            }

            return "";
        }

        public decimal GetPositionQuantity(string symbol)
        {
            foreach (ListViewItem item in listViewPosition.Items)
            {
                var orderSymbol = item.SubItems[1].Text;

                if (symbol == orderSymbol)
                    return decimal.Parse(item.SubItems[2].Text);
            }

            return 0;
        }

        private void buttonTradeHistoryRefresh_Click(object sender, EventArgs e)
        {
            RefreshTradeHistoryData();
        }

        private void listViewTradeHistory_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts3[e.Column] = _sorts3.ContainsKey(e.Column) ? !_sorts3[e.Column] : true;
            listViewTradeHistory.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts3[e.Column]);
        }

        private void TradePane_Resize(object sender, EventArgs e)
        {
            labelPatience.Left = panelOpenOrderTop.Width / 2 - labelProfit.Width - labelPatience.Width - 10;
            labelProfit.Left = labelPatience.Left + labelProfit.Width + 35;
            labelImpatience.Left = panelOpenOrderTop.Width / 2;
            labelLoss.Left = labelImpatience.Left + labelImpatience.Width - 5;
            labelStaticTradingGuide.Left = panelPositionTop.Width / 2 - labelStaticTradingGuide.Width / 2;
            labelStaticFamily.Left = panelTradeHistoryTop.Width / 2 - labelStaticFamily.Width / 2;
        }

        private void buttonEnableRequest_Click(object sender, EventArgs e)
        {
            EnableAllRequests(true);
        }

        private void tabControlTrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            _tabIndex = tabControlTrade.SelectedIndex;

            switch (_tabIndex)
            {
                case 0:
                    _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES);
                    break;
                case 1:
                    _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.SPOT);
                    break;
                case 2:
                    _tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.ISOLATED_MARGIN);
                    break;
            }

            RefreshOpenOrderData();
            RefreshAccountInfo();
        }

        public void SetIsolatedSymbol(string symbol)
        {
            _isolatedSymbol = symbol;
        }

        private void listViewTradeHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTradeHistory.SelectedItems.Count == 0)
            {
                labelTradeHistorySum.Text = "";
                return;
            }

            decimal size = 0, profit = 0, commission = 0;
            foreach (ListViewItem item in listViewTradeHistory.SelectedItems)
            {
                size += decimal.Parse(item.SubItems[4].Text);
                profit += decimal.Parse(item.SubItems[5].Text);
                commission += decimal.Parse(item.SubItems[6].Text);
            }

            labelTradeHistorySum.Text = $"Size: {size:0.00}    Profit: {profit:0.00}    Fee: {commission:0.00}    PnL: {(profit-commission):0.00}";
        }
    }
}
