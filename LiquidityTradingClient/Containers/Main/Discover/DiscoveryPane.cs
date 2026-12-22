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
using Newtonsoft.Json;

using LiquidityTradingClient.Forms;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Services;
using LiquidityTradingClient.Components;
using LiquidityTradingClient.Helpers;

namespace LiquidityTradingClient.Containers.Main.Discover
{
    public partial class DiscoveryPane : UserControl
    {
        Dictionary<int, bool> _sorts = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts2 = new Dictionary<int, bool>();
        Dictionary<string, List<(List<string>, bool)>> _discoveryResult = new Dictionary<string, List<(List<string>, bool)>>();
        Dictionary<string, Dictionary<string, string>> _discoveryHistory = new Dictionary<string, Dictionary<string, string>>();
        Dictionary<string, (int, long)> _discoveryState = new Dictionary<string, (int, long)>();

        int _timer = 0;

        public DiscoveryPane()
        {
            InitializeComponent();
        }

        private void DiscoveryPane_Load(object sender, EventArgs e)
        {
            RefreshDiscoveryScriptList();

            timerDiscovery.Interval = 1000;
            timerDiscovery.Enabled = true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            ConditionScriptForm scriptForm = new ConditionScriptForm(null);

            if (scriptForm.ShowDialog() == DialogResult.OK)
            {
                DataCenter.ActiveAccount.DiscoveryScripts.Add(scriptForm.GetDiscoveryScript());
                AppSettings.SaveSettings();

                RefreshDiscoveryScriptList();
            }
        }

        public void RefreshDiscoveryScriptList()
        {
            if (DataCenter.ActiveAccount == null)
                return;

            List<string> nameList = new List<string>();

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                nameList.Add(listViewScript.Items[listViewScript.SelectedIndices[i]].SubItems[2].Text);

            listViewScript.Items.Clear(); ;

            for (int i = 0; i < DataCenter.ActiveAccount.DiscoveryScripts.Count; i++)
            {
                var script = DataCenter.ActiveAccount.DiscoveryScripts[i];
                var status = script.Discovering ? ScriptStatus.EXECUTING : script.Status;
                var item = listViewScript.Items.Add(new ListViewItem(new string[]
                {
                    (i).ToString(),
                    (i + 1).ToString(),
                    script.Name,
                    status.ToString(),
                    script.AlarmType.ToString(),
                    script.AppliedSymbols.Count.ToString(),
                    _discoveryResult.ContainsKey(script.Name) ? _discoveryResult[script.Name].Count.ToString() : "0",
                    _discoveryHistory.ContainsKey(script.Name) ? _discoveryHistory[script.Name].Keys.Count.ToString() : "0",
                    _discoveryHistory.ContainsKey(script.Name) ? _discoveryHistory[script.Name].Values.Max() : "",
                    script.CheckIntervalSeconds.ToString(),
                    ""
                }));

                item.UseItemStyleForSubItems = false;
                item.SubItems[3].ForeColor = GetStatusColor(status);

                if (nameList.Contains(script.Name))
                    item.Selected = true;
            }
        }

        private Color GetStatusColor(ScriptStatus status)
        {
            switch (status)
            {
                case ScriptStatus.RUNNING: return Color.Green;
                case ScriptStatus.EXECUTING: return Color.Orange;
                case ScriptStatus.STOPPED: return Color.Red;
            }

            return Color.Black;
        }

        private int GetScriptIndexBySelIndex(int selIndex)
        {
            var index = listViewScript.Items[listViewScript.SelectedIndices[selIndex]].SubItems[0].Text;

            return int.Parse(index);
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count != 1)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            int index = GetScriptIndexBySelIndex(0);
            var script = DataCenter.ActiveAccount.DiscoveryScripts[index];

            ConditionScriptForm scriptForm = new ConditionScriptForm(script);

            if (scriptForm.ShowDialog() == DialogResult.OK)
            {
                AppSettings.SaveSettings();

                RefreshDiscoveryScriptList();
            }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item in the script list.", "WARNING");
                return;
            }

            if (MessageBox.Show("Are you sure to delete selected items?", "WARNING",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            // get index list to delete
            List<int> indexList = new List<int>();
            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                indexList.Add(GetScriptIndexBySelIndex(i));

            indexList.Sort();
            indexList.Reverse();

            // delete from bigger index to lower
            foreach (int index in indexList)
                DataCenter.ActiveAccount.DiscoveryScripts.RemoveAt(index);

            AppSettings.SaveSettings();

            RefreshDiscoveryScriptList();
        }

        private void UpdateStatusItem(int index, ScriptStatus status, string errorMessage = "")
        {
            listViewScript.Items[index].SubItems[3].Text = status.ToString();
            listViewScript.Items[index].SubItems[3].ForeColor = GetStatusColor(status);
            listViewScript.Items[index].SubItems[10].Text = errorMessage;
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item in the script list.", "WARNING");
                return;
            }

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
            {
                int scriptIndex = GetScriptIndexBySelIndex(i);
                int index = listViewScript.SelectedIndices[i];

                DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex].Status = ScriptStatus.RUNNING;
                UpdateStatusItem(index, ScriptStatus.RUNNING);
            }

            AppSettings.SaveSettings();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item in the script list.", "WARNING");
                return;
            }

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
            {
                int scriptIndex = GetScriptIndexBySelIndex(i);
                int index = listViewScript.SelectedIndices[i];

                DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex].Status = ScriptStatus.STOPPED;
                DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex].Discovering = false;

                UpdateStatusItem(index, ScriptStatus.STOPPED);
            }

            AppSettings.SaveSettings();
        }

        private void buttonShowResult_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            int scriptIndex = GetScriptIndexBySelIndex(0);

            RefreshResultListView(scriptIndex);

            var errorMessage = listViewScript.SelectedItems[0].SubItems[10].Text;
            if (errorMessage != "")
                Clipboard.SetText(errorMessage);
        }

        private void listViewScript_DoubleClick(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
                return;

            buttonShowResult_Click(sender, e);
        }

        private void RefreshResultListView(int scriptIndex)
        {
            try
            {
                listViewResult.Items.Clear();
                listViewResult.Columns.Clear();

                var name = DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex].Name;

                if (!_discoveryResult.ContainsKey(name))
                    return;

                var obj = JObject.Parse(DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex].ResultFormat);

                listViewResult.Columns.Add(new ColumnHeader()
                {
                    Name = "symbol",
                    Text = "symbol",
                    Width = 160,
                    TextAlign = HorizontalAlignment.Left
                });

                int index = 0;
                foreach (var item in obj.OfType<JProperty>())
                {
                    var textAlign = _discoveryResult[name].Count > 0 &&
                        _discoveryResult[name][0].Item1[index + 1].ToString().StartsWith("\"") ?
                        HorizontalAlignment.Center : HorizontalAlignment.Right;

                    var column = listViewResult.Columns.Add(new ColumnHeader()
                    {
                        Name = item.Name,
                        Text = item.Name,
                        Width = Math.Max(110, 11 * item.Name.Length),
                        TextAlign = textAlign
                    });

                    index++;
                }

                if (!_discoveryResult.ContainsKey(name))
                    return;

                foreach ((List<string>, bool) row in _discoveryResult[name])
                {
                    var item = listViewResult.Items.Add(new ListViewItem(row.Item1.ToArray()));
                    item.ForeColor = row.Item2 ? Color.DodgerBlue : Color.Black;
                }
            }
            catch (Exception e)
            {
                string message = $"RefreshResultListView Error. {e.Message}";
                MainForm.GetInstance().ShowAlert(message, SoundType.NONE);
            }
        }

        private void timerDiscovery_Tick(object sender, EventArgs e)
        {
            if (!LiquidityTradingService.ServerConnected)
                return;

            if (_timer >= 1000000)
                _timer = 0;

            for (int i = 0; i < listViewScript.Items.Count; i++)
            {
                var scriptIndex = int.Parse(listViewScript.Items[i].SubItems[0].Text);
                var script = DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex];

                if (script.Status == ScriptStatus.STOPPED || _timer % script.CheckIntervalSeconds != 0)
                    continue;

                DiscoverSymbols(scriptIndex, i);
            }

            _timer++;
        }

        private void DiscoverSymbols(int scriptIndex, int listIndex)
        {
            var script = DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex];
            var offset = _discoveryState.ContainsKey(script.Name) ? 
                Utils.GetDateNowSeconds() - _discoveryState[script.Name].Item2 : 0;
            var timeout = offset >= script.CheckIntervalSeconds * 2;

            if (script.Discovering && !timeout)
                return;

            if (timeout)
            {
                script.Discovering = false;
            }

            // update status
            _discoveryState[script.Name] = (listIndex, Utils.GetDateNowSeconds());
            UpdateStatusItem(listIndex, ScriptStatus.EXECUTING);

            Task.Run(async () =>
            {
                try
                {
                    // wait until other script discovering ends
                    bool discovering = !timeout;

                    while(discovering)
                    {
                        discovering = false;
                        foreach (var discoveryScript in DataCenter.ActiveAccount.DiscoveryScripts)
                        {
                            discovering |= discoveryScript.Name != script.Name && discoveryScript.Discovering;
                        }

                        if (discovering)
                            Thread.Sleep(1000);
                    }

                    var tradeType = Constants.ConvertTradeTypeToString(LiquidityTradeType.FUTURES);
                    var result = await LiquidityTradingService.DiscoverSymbols(AppSettings.ActiveSessionKey,
                            tradeType.ToString(), script.ConditionScript, script.ResultFormat,
                            string.Join(",", script.AppliedSymbols), script.Name);

                    script.Discovering = true;
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        string message = $"{script.Name} Discovery Error. {e.Message}";
                        MainForm.GetInstance().ShowAlert(message, SoundType.NONE);

                        script.Discovering = false;
                        script.Status = ScriptStatus.STOPPED;

                        UpdateStatusItem(listIndex, script.Status, e.Message);
                    }));
                }
            });
        }

        public void UpdateDiscoveredResult(string name, List<List<string>> results, string error = "")
        {
            if (!_discoveryState.ContainsKey(name))
                return;

            var scriptIndex = DataCenter.ActiveAccount.DiscoveryScripts.FindIndex(s => s.Name == name);
            if (scriptIndex == -1)
                return;

            // check if result has new discovery
            var oldSymbols = new List<string>();
            if (_discoveryResult.ContainsKey(name))
            {
                foreach (var row in _discoveryResult[name])
                    oldSymbols.Add(row.Item1[0]);

                _discoveryResult[name].Clear();
            }
            else
            {
                _discoveryResult[name] = new List<(List<string>, bool)>();
                _discoveryHistory[name] = new Dictionary<string, string>();
            }

            bool changed = false;
            var updatedTime = DateTime.Now.ToString("MM/dd HH:mm:ss");

            if (results != null)
            {
                for (int i = 0; i < results.Count; i++)
                {
                    var symbolName = results[i][0];
                    bool isNewSymbol = !oldSymbols.Contains(symbolName);
                    _discoveryResult[name].Add((results[i], isNewSymbol));

                    if (isNewSymbol)
                        changed = true;

                    _discoveryHistory[name][symbolName] = updatedTime;
                }
            }

            BeginInvoke(new MethodInvoker(delegate
            {
                var script = DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex];

                // update list values
                int listIndex = _discoveryState[name].Item1;

                UpdateStatusItem(listIndex, script.Status);

                listViewScript.Items[listIndex].SubItems[6].Text =
                        _discoveryResult.ContainsKey(script.Name) ? _discoveryResult[script.Name].Count.ToString() : "";
                listViewScript.Items[listIndex].SubItems[7].Text = _discoveryHistory[script.Name].Keys.Count.ToString();
                listViewScript.Items[listIndex].SubItems[8].Text = updatedTime;

                if (error != "")
                {
                    var message = $"{script.Name} Script Error {error}";
                    MainForm.GetInstance().ShowAlert(message, SoundType.NONE);
                    listViewScript.Items[listIndex].SubItems[10].Text = error;
                } 
                else if (script.AlarmType == AlarmType.NOTIFICATION && changed)
                {
                    var message = $"{script.Name} Script found {_discoveryResult[script.Name].Count} results.";
                    MainForm.GetInstance().ShowAlert(message, SoundType.NONE);
                }

                int selectedIndex = listViewScript.SelectedItems.Count > 0 ? listViewScript.SelectedIndices[0] : 0;
                if (listIndex == selectedIndex)
                    RefreshResultListView(scriptIndex);

                script.Discovering = false;
            }));
        }

        private void listViewScript_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts[e.Column] = _sorts.ContainsKey(e.Column) ? !_sorts[e.Column] : true;
            listViewScript.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts[e.Column]);
        }

        private void listViewResult_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts2[e.Column] = _sorts2.ContainsKey(e.Column) ? !_sorts2[e.Column] : true;
            listViewResult.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts2[e.Column]);
        }

        private void buttonExecute_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
            {
                int scriptIndex = GetScriptIndexBySelIndex(i);
                int listIndex = listViewScript.SelectedIndices[i];

                DiscoverSymbols(scriptIndex, listIndex);
            }
        }

        private void buttonImport_Click(object sender, EventArgs e)
        {
            // show openfile dialog
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Json Files (*.json)|*.json|All files (*.*)|*.*";
            dialog.Multiselect = true;

            // open dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                foreach (var fileName in dialog.FileNames)
                {
                    var jsonString = File.ReadAllText(fileName);
                    DiscoveryScript script = JsonConvert.DeserializeObject<DiscoveryScript>(jsonString);

                    while (DataCenter.ActiveAccount.DiscoveryScripts.Find(s => s.Name == script.Name) != null)
                    {
                        script.Name = $"{script.Name}(2)";
                    }

                    script.Status = ScriptStatus.STOPPED;
                    DataCenter.ActiveAccount.DiscoveryScripts.Add(script);
                }

                AppSettings.SaveSettings();

                RefreshDiscoveryScriptList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR");
            }
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item in the script list.", "WARNING");
                return;
            }

            // show savefile dialog
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Json Files (*.json)|*.json|All files (*.*)|*.*";
            var index = GetScriptIndexBySelIndex(0);
            dialog.FileName = DataCenter.ActiveAccount.DiscoveryScripts[index].Name;

            // open dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var filePath = Path.GetDirectoryName(dialog.FileName);

                for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                {
                    var scriptIndex = GetScriptIndexBySelIndex(i);
                    var script = DataCenter.ActiveAccount.DiscoveryScripts[scriptIndex];
                    var jsonString = JsonConvert.SerializeObject(script);
                    var fileName = listViewScript.SelectedIndices.Count == 1 ? dialog.FileName :
                                   $"{filePath}/{script.Name}.json";

                    File.WriteAllText(fileName, jsonString);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR");
            }
        }

        private void addToMarkedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NoteInputForm form = new NoteInputForm();
            if (form.ShowDialog() != DialogResult.OK)
                return;

            for (int i = 0; i < listViewResult.SelectedItems.Count; i++)
            {
                var symbolId = listViewResult.SelectedItems[i].SubItems[0].Text;
                var symbol = $"{symbolId};{form.GetNote()}";

                if (!DataCenter.ActiveAccount.MarkedSymbols.Contains(symbol))
                    DataCenter.ActiveAccount.MarkedSymbols.Add(symbol);
            }

            AppSettings.SaveSettings();

            MainForm.GetInstance().GetSymbolListPane().RefreshMarkedSymbolList();
        }

        private void listViewResult_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // enable/disable menus
                var enabled = listViewResult.SelectedItems.Count > 0;

                contextMenuStripSymbolList.Items["addToMarkedToolStripMenuItem"].Enabled = enabled;

                // show menu
                contextMenuStripSymbolList.Show(Cursor.Position);
            }
        }

        private void buttonShowHistory_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            int index = GetScriptIndexBySelIndex(0);
            var script = DataCenter.ActiveAccount.DiscoveryScripts[index];

            if (!_discoveryHistory.ContainsKey(script.Name))
                return;

            listViewResult.Items.Clear();
            listViewResult.Columns.Clear();

            // add columns
            listViewResult.Columns.Add(new ColumnHeader()
            {
                Name = "symbol",
                Text = "symbol",
                Width = 160,
                TextAlign = HorizontalAlignment.Left
            });

            listViewResult.Columns.Add(new ColumnHeader()
            {
                Name = "discoveredTime",
                Text = "Discovered Time",
                Width = 220,
                TextAlign = HorizontalAlignment.Center
            });

            // add rows
            foreach (var row in _discoveryHistory[script.Name])
            {
                listViewResult.Items.Add(new ListViewItem(new string[]
                {
                    row.Key,
                    row.Value
                }));
            }
        }

        public void SetDiscoveryScriptSymbols(List<string> symbols)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one script in the discovery script list.");
                return;
            }

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
            {
                var index = GetScriptIndexBySelIndex(i);
                var script = DataCenter.ActiveAccount.DiscoveryScripts[index];

                script.AppliedSymbols.Clear();
                script.AppliedSymbols.AddRange(symbols);
            }

            RefreshDiscoveryScriptList();
        }

        public void AddDiscoveryScriptSymbols(List<string> symbols)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one script in the discovery script list.");
                return;
            }

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
            {
                var index = GetScriptIndexBySelIndex(i);
                var script = DataCenter.ActiveAccount.DiscoveryScripts[index];

                foreach (var symbol in symbols)
                    script.AppliedSymbols.Add(symbol);
            }

            RefreshDiscoveryScriptList();
        }

        public void RemoveDiscoveryScriptSymbols(List<string> symbols)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one script in the discovery script list.");
                return;
            }

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
            {
                var index = GetScriptIndexBySelIndex(i);
                var script = DataCenter.ActiveAccount.DiscoveryScripts[index];

                foreach (var symbol in symbols)
                    script.AppliedSymbols.Remove(symbol);
            }

            RefreshDiscoveryScriptList();
        }

        private void listViewResult_DoubleClick(object sender, EventArgs e)
        {
            if (listViewResult.SelectedItems.Count == 0)
                return;

            Clipboard.SetText(listViewResult.SelectedItems[0].SubItems[0].Text);
        }
    }
}
