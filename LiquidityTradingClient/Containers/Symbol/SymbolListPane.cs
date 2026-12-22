using CryptoExchange.Net.CommonObjects;
using LiquidityTradingClient.Components;
using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Models;

namespace LiquidityTradingClient.Containers.Symbol
{
    public partial class SymbolListPane : UserControl
    {
        Dictionary<int, bool> _sorts = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts2 = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts3 = new Dictionary<int, bool>();

        public SymbolListPane()
        {
            InitializeComponent();
        }

        private void SymbolListPane_Load(object sender, EventArgs e)
        {
            RefreshMarkedSymbolList();
        }

        public void RefreshAllSymbolsList()
        {
            listViewSymbolAll.Items.Clear();

            var index = 0;
            foreach (var symbol in DataCenter.Symbols)
            {
                var item = listViewSymbolAll.Items.Add(new ListViewItem(new string[]
                {
                    (index++).ToString(),
                    symbol.Value.Id,
                    RoundPrice(symbol.Value.Price),
                    symbol.Value.NotionalValue.ToString("0.0"),
                    symbol.Value.Days == 0 ? "" : symbol.Value.Days.ToString()
                }));
            }
        }

        public void UpdateAllSymbolsList()
        {
            foreach (ListViewItem item in listViewSymbolAll.Items)
            {
                var symbolId = item.SubItems[1].Text;
                var symbolData = DataCenter.GetSymbolData(symbolId);

                item.SubItems[3].Text = symbolData.NotionalValue.ToString("0.0");
                item.SubItems[4].Text = symbolData.Days == 0 ? "" : symbolData.Days.ToString();
            }
        }

        private void listViewSymbolAll_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts[e.Column] = _sorts.ContainsKey(e.Column) ? !_sorts[e.Column] : true;
            listViewSymbolAll.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts[e.Column]);
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateSymbolList();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxSearch.Text = "";
        }

        private void radioButtonNone_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSymbolList();
        }

        private void radioButtonStartWith_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSymbolList();
        }

        private void radioButtonEndWith_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSymbolList();
        }

        private string RoundPrice(decimal price)
        {
            return (Math.Round(price * 1000000) / 1000000).ToString();
        }

        private void UpdateSymbolList()
        {
            if (tabControlSymbol.SelectedIndex == 2)
                return;

            var index = 0;
            string searchKey = textBoxSearch.Text.ToUpper();
            List<ListViewItem> items = new List<ListViewItem>();
            var listView = GetSelectedListView();

            var symbols = tabControlSymbol.SelectedIndex == 0 ? DataCenter.Symbols.Keys.ToList() : DataCenter.ActiveAccount.FavoritesSymbols;

            foreach (var symbolId in symbols)
            {
                if (!FilterBySearchKey(symbolId, searchKey))
                    continue;

                var symbol = DataCenter.Symbols[symbolId];
                var symbolData = DataCenter.GetSymbolData(symbol.Id);

                ListViewItem row = null;

                if (tabControlSymbol.SelectedIndex == 0)
                {
                    row = new ListViewItem(new[]
                    {
                        (index++).ToString(),
                        symbol.Id,
                        RoundPrice(symbolData.Price),
                        symbolData.NotionalValue.ToString("0.0"),
                        symbolData.Days == 0 ? "" : symbolData.Days.ToString()
                    });

                }
                else if (tabControlSymbol.SelectedIndex == 1)
                {

                    row = new ListViewItem(new string[]
                    {
                        (index++).ToString(),
                        symbol.Id,
                        symbolData.NotionalValue.ToString("0.0"),
                        symbolData.Days == 0 ? "" : symbolData.Days.ToString()
                    });
                }

                items.Add(row);
            }

            listView.ListViewItemSorter = null;
            listView.BeginUpdate();

            listView.Items.Clear();
            listView.Items.AddRange(items.ToArray());

            listView.EndUpdate();
        }

        public bool FilterBySearchKey(string symbol, string searchKey)
        {
            if (radioButtonNone.Checked)
                return symbol.Contains(searchKey);
            else if (radioButtonStartWith.Checked)
                return symbol.StartsWith(searchKey);
            else if (radioButtonEndWith.Checked)
                return symbol.EndsWith(searchKey);

            return true;
        }

        private void listViewSymbolAll_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // enable/disable menus
                var enabled = listViewSymbolAll.SelectedItems.Count > 0;

                contextMenuStripSymbolList.Items["addToFavoritesToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["removeFromFavoritesToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["addToMarkedToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["removeFromMarkedToolStripMenuItem"].Enabled = false;
                contextMenuStripSymbolList.Items["setSymbolsToDiscoveryScriptToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["removeSymbolsFromDiscoveryScriptToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["addSymbolsToDiscoveryScriptToolStripMenuItem"].Enabled = enabled;

                // show menu
                contextMenuStripSymbolList.Show(Cursor.Position);
            }
        }

        public void RefreshFavoritesSymbolList()
        {
            listViewFavoritesSymbol.Items.Clear();

            if (DataCenter.ActiveAccount == null)
                return;

            var index = 0;
            foreach (var symbol in DataCenter.ActiveAccount.FavoritesSymbols)
            {
                var symbolData = DataCenter.GetSymbolData(symbol);
                var item = listViewFavoritesSymbol.Items.Add(new ListViewItem(new string[]
                {
                    (index++).ToString(),
                    symbol,
                    symbolData.NotionalValue.ToString("0.0"),
                    symbolData.Days == 0 ? "" : symbolData.Days.ToString()
                }));
            }
        }

        public void RefreshMarkedSymbolList()
        {
            if (DataCenter.ActiveAccount == null)
                return;

            listViewMarked.Items.Clear();

            var index = 0;
            foreach (var symbol in DataCenter.ActiveAccount.MarkedSymbols)
            {
                var values = symbol.Split(";");
                var item = listViewMarked.Items.Add(new ListViewItem(new string[]
                {
                    (index++).ToString(),
                    values[0],
                    values[1]
                }));
            }
        }

        private ListView GetSelectedListView()
        {
            switch (tabControlSymbol.SelectedIndex)
            {
                case 0:
                    return listViewSymbolAll;
                case 1:
                    return listViewFavoritesSymbol;
                case 2:
                    return listViewMarked;
                default:
                    return listViewSymbolAll;
            }
        }

        private void addToFavoritesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var listView = GetSelectedListView();

            for (int i = 0; i < listView.SelectedItems.Count; i++)
            {
                var symbolId = listView.SelectedItems[i].SubItems[1].Text;

                if (!DataCenter.ActiveAccount.FavoritesSymbols.Contains(symbolId))
                    DataCenter.ActiveAccount.FavoritesSymbols.Add(symbolId);
            }

            AppSettings.SaveSettings();

            RefreshFavoritesSymbolList();
        }

        private void removeFromFavoritesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var listView = GetSelectedListView();

            for (int i = 0; i < listView.SelectedItems.Count; i++)
            {
                var symbolId = listView.SelectedItems[i].SubItems[1].Text;

                DataCenter.ActiveAccount.FavoritesSymbols.Remove(symbolId);
            }

            AppSettings.SaveSettings();

            RefreshFavoritesSymbolList();
        }

        private void setSymbolsToDiscoveryScriptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var symbolListView = GetSelectedListView();

            List<string> symbols = new List<string>();
            for (int i = 0; i < symbolListView.SelectedItems.Count; i++)
            {
                var symbolId = symbolListView.SelectedItems[i].SubItems[1].Text;
                symbols.Add(symbolId);
            }

            MainForm.GetInstance().GetDiscoveryPane().SetDiscoveryScriptSymbols(symbols);
        }

        private void listViewFavoritesSymbol_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts2[e.Column] = _sorts2.ContainsKey(e.Column) ? !_sorts2[e.Column] : true;
            listViewFavoritesSymbol.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts2[e.Column]);
        }

        private void listViewSymbolAddToFavorites_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // enable/disable menus
                var enabled = listViewFavoritesSymbol.SelectedItems.Count > 0;

                contextMenuStripSymbolList.Items["addToFavoritesToolStripMenuItem"].Enabled = false;
                contextMenuStripSymbolList.Items["removeFromFavoritesToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["addToMarkedToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["removeFromMarkedToolStripMenuItem"].Enabled = false;
                contextMenuStripSymbolList.Items["setSymbolsToDiscoveryScriptToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["removeSymbolsFromDiscoveryScriptToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["addSymbolsToDiscoveryScriptToolStripMenuItem"].Enabled = enabled;

                // show menu
                contextMenuStripSymbolList.Show(Cursor.Position);
            }
        }

        private void listViewMarked_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts3[e.Column] = _sorts3.ContainsKey(e.Column) ? !_sorts3[e.Column] : true;
            listViewMarked.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts3[e.Column]);
        }

        private void listViewMarked_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // enable/disable menus
                var enabled = listViewMarked.SelectedItems.Count > 0;

                contextMenuStripSymbolList.Items["addToFavoritesToolStripMenuItem"].Enabled = false;
                contextMenuStripSymbolList.Items["removeFromFavoritesToolStripMenuItem"].Enabled = false;
                contextMenuStripSymbolList.Items["addToMarkedToolStripMenuItem"].Enabled = false;
                contextMenuStripSymbolList.Items["removeFromMarkedToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["setSymbolsToDiscoveryScriptToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["removeSymbolsFromDiscoveryScriptToolStripMenuItem"].Enabled = enabled;
                contextMenuStripSymbolList.Items["addSymbolsToDiscoveryScriptToolStripMenuItem"].Enabled = enabled;

                // show menu
                contextMenuStripSymbolList.Show(Cursor.Position);
            }
        }

        private void addToMarkedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NoteInputForm form = new NoteInputForm();
            if (form.ShowDialog() != DialogResult.OK)
                return;

            var listView = GetSelectedListView();

            for (int i = 0; i < listView.SelectedItems.Count; i++)
            {
                var symbolId = listView.SelectedItems[i].SubItems[1].Text;
                var symbol = $"{symbolId};{form.GetNote()}";

                if (!DataCenter.ActiveAccount.MarkedSymbols.Contains(symbol))
                    DataCenter.ActiveAccount.MarkedSymbols.Add(symbol);
            }

            AppSettings.SaveSettings();

            RefreshMarkedSymbolList();
        }

        private void removeFromMarkedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listViewMarked.SelectedItems.Count; i++)
            {
                var symbolId = listViewMarked.SelectedItems[i].SubItems[1].Text;
                var note = listViewMarked.SelectedItems[i].SubItems[2].Text;
                var symbol = $"{symbolId};{note}";

                if (DataCenter.ActiveAccount.MarkedSymbols.Contains(symbol))
                    DataCenter.ActiveAccount.MarkedSymbols.Remove(symbol);
            }

            AppSettings.SaveSettings();

            RefreshMarkedSymbolList();
        }

        public void UpdatePrices()
        {
            foreach (ListViewItem item in listViewSymbolAll.Items)
            {
                var symbol = item.SubItems[1].Text;

                if (!DataCenter.Symbols.ContainsKey(symbol))
                    continue;

                item.SubItems[2].Text = RoundPrice(DataCenter.Symbols[symbol].Price);
            }
        }

        private void removeSymbolsFromDiscoveryScriptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var symbolListView = GetSelectedListView();

            List<string> symbols = new List<string>();
            for (int i = 0; i < symbolListView.SelectedItems.Count; i++)
            {
                var symbolId = symbolListView.SelectedItems[i].SubItems[1].Text;
                symbols.Add(symbolId);
            }

            MainForm.GetInstance().GetDiscoveryPane().RemoveDiscoveryScriptSymbols(symbols);
        }

        private void addSymbolsToDiscoveryScriptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var symbolListView = GetSelectedListView();

            List<string> symbols = new List<string>();
            for (int i = 0; i < symbolListView.SelectedItems.Count; i++)
            {
                var symbolId = symbolListView.SelectedItems[i].SubItems[1].Text;
                symbols.Add(symbolId);
            }

            MainForm.GetInstance().GetDiscoveryPane().AddDiscoveryScriptSymbols(symbols);
        }

        private void listViewSymbolAll_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listViewSymbolAll.SelectedItems.Count == 0)
                return;

            var symbolId = listViewSymbolAll.SelectedItems[0].SubItems[1].Text;

            Clipboard.SetText(symbolId);
        }

        private void listViewFavoritesSymbol_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listViewFavoritesSymbol.SelectedItems.Count == 0)
                return;

            var symbolId = listViewFavoritesSymbol.SelectedItems[0].SubItems[1].Text;

            Clipboard.SetText(symbolId);
        }

        private void listViewMarked_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listViewMarked.SelectedItems.Count == 0)
                return;

            var symbolId = listViewMarked.SelectedItems[0].SubItems[1].Text;

            Clipboard.SetText(symbolId);
        }
    }
}
