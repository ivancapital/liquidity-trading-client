using System;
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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LiquidityTradingClient.Containers.Main.AutoTrade
{
    public partial class AutoTradePane : UserControl
    {
        Dictionary<int, bool> _sorts = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts2 = new Dictionary<int, bool>();
        Dictionary<int, bool> _sorts3 = new Dictionary<int, bool>();

        int _lastShowLogIndex = -1;

        public AutoTradePane()
        {
            InitializeComponent();
        }

        private void AutoTradePane_Load(object sender, EventArgs e)
        {
            RefreshExecutionScriptList();
        }

        public void OnScriptUpdated(ExecutiveScript script)
        {
            var updateIndex = -1;

            if (_lastShowLogIndex != -1 && DataCenter.ActiveAccount.ExecutionScripts[_lastShowLogIndex].Id == script.Id)
                updateIndex = _lastShowLogIndex;

            var index = DataCenter.GetExecutionScriptIndex(script.Id);
            DataCenter.ActiveAccount.ExecutionScripts[index] = script;

            BeginInvoke(new MethodInvoker(delegate
            {
                RefreshExecutionScriptList();
                RefreshLogListView(updateIndex);

                if (script.AlarmType == AlarmType.NOTIFICATION)
                {
                    var message = $"[{script.Id}] Script has been updated from server. Please check out the log.";
                    MainForm.GetInstance().ShowAlert(message, SoundType.NOTIFICATION, 1000);
                }
            }));
        }

        public void SyncScriptListWithServer(int updateLogIndex = -1)
        {
            var task = Task.Run(async () =>
            {
                try
                {
                    var scripts = await LiquidityTradingService.GetAllScripts(AppSettings.ActiveSessionKey);
                    DataCenter.MergeExecutionScripts(scripts);
                }
                catch (Exception e)
                {
                    MainForm.GetInstance().ShowAlert($"Syncing scripts failed!\r\n{e.Message}", SoundType.NONE);
                }

                BeginInvoke(new MethodInvoker(delegate
                {
                    RefreshExecutionScriptList();
                    RefreshLogListView(updateLogIndex);
                }));
            });
        }

        public void RefreshExecutionScriptList()
        {
            if (DataCenter.ActiveAccount == null)
                return;

            List<string> idList = new List<string>();

            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                idList.Add(listViewScript.Items[listViewScript.SelectedIndices[i]].SubItems[2].Text);

            listViewScript.Items.Clear(); ;

            for (int i = 0; i < DataCenter.ActiveAccount.ExecutionScripts.Count; i++)
            {
                var script = DataCenter.ActiveAccount.ExecutionScripts[i];

                var item = listViewScript.Items.Add(new ListViewItem(new string[]
                {
                    i.ToString(),
                    (i+1).ToString(),
                    script.Id,
                    script.Running ? ScriptStatus.RUNNING.ToString() : ScriptStatus.STOPPED.ToString(),
                    string.Join(' ', script.Symbols),
                    script.Symbols.Count.ToString(),
                    script.Exchange.ToUpper(),
                    script.TradeType.ToUpper(),
                    $"{script.ErrorCount} / {script.MaxErrorCount}",
                    script.Interval.ToString(),
                    script.Logs.Count > 0 ? script.Logs.Last().Time : "",
                    script.Trades.Count.ToString()
                }));

                item.UseItemStyleForSubItems = false;
                item.SubItems[3].ForeColor = script.Running ? Color.Green : Color.Red;

                if (idList.Contains(script.Id))
                    item.Selected = true;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            ExecutionScriptForm scriptForm = new ExecutionScriptForm(null);

            if (scriptForm.ShowDialog() == DialogResult.OK)
            {
                DataCenter.ActiveAccount.ExecutionScripts.Add(scriptForm.GetExecutionScript());
                AppSettings.SaveSettings();

                RefreshExecutionScriptList();
            }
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

            var index = GetScriptIndexBySelIndex(0);
            var script = DataCenter.ActiveAccount.ExecutionScripts[index];

            ExecutionScriptForm scriptForm = new ExecutionScriptForm(script);

            if (scriptForm.ShowDialog() == DialogResult.OK)
            {
                // update script id if changed
                var newId = scriptForm.GetScriptId();
                if (script.Id != newId)
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            var response = await LiquidityTradingService.RemoveScript(AppSettings.ActiveSessionKey, script.Id);
                        }
                        catch (Exception e)
                        {
                            var message = $"Remove Script Error! error=${e.Message}";
                            MessageBox.Show(message);
                        }
                    });

                    script.Id = scriptForm.GetScriptId();
                }

                // rerun script if running
                if (script.Running)
                {
                    if (MessageBox.Show("Your script has been updated. It will rerun strategy.",
                        "Warning", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        Task.Run(async () =>
                        {
                            try
                            {
                                var response = await LiquidityTradingService.RunScript(AppSettings.ActiveSessionKey, script);
                            }
                            catch (Exception e)
                            {
                                var message = $"Run Script Error! error=${e.Message}";
                                MessageBox.Show(message);
                            }
                        });
                    }
                }

                AppSettings.SaveSettings();
                RefreshExecutionScriptList();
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

            // get selected indexies
            List<int> indexList = new List<int>();
            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                indexList.Add(GetScriptIndexBySelIndex(i));

            indexList.Sort();
            indexList.Reverse();

            Task.Run(async () =>
            {
                try
                {
                    // remove selected scripts
                    foreach (var index in indexList)
                    {
                        var script = DataCenter.ActiveAccount.ExecutionScripts[index];
                        var response = await LiquidityTradingService.RemoveScript(AppSettings.ActiveSessionKey, script.Id);
                    }

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        foreach (var index in indexList)
                        {
                            DataCenter.ActiveAccount.ExecutionScripts.RemoveAt(index);
                        }

                        RefreshExecutionScriptList();
                    }));

                    AppSettings.SaveSettings();
                }
                catch (Exception e)
                {
                    var message = $"Remove Script Error! error=${e.Message}";
                    MessageBox.Show(message);
                }
            });
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item in the script list.", "WARNING");
                return;
            }

            // get selected indexies
            List<(int, int)> indexList = new List<(int, int)>();
            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                indexList.Add((listViewScript.SelectedIndices[i], GetScriptIndexBySelIndex(i)));

            Task.Run(async () =>
            {
                try
                {
                    // run selected scripts
                    foreach (var data in indexList)
                    {
                        var scriptIndex = data.Item2;
                        var script = DataCenter.ActiveAccount.ExecutionScripts[scriptIndex];
                        var response = await LiquidityTradingService.RunScript(AppSettings.ActiveSessionKey, script);

                        BeginInvoke(new MethodInvoker(delegate
                        {
                            script.Running = true;
                            script.Logs.Clear();

                            if (scriptIndex == _lastShowLogIndex)
                                RefreshLogListView(scriptIndex);

                            var index = data.Item1;
                            listViewScript.Items[index].SubItems[3].Text = ScriptStatus.RUNNING.ToString();
                            listViewScript.Items[index].SubItems[3].ForeColor = Color.Green;
                        }));
                    }

                    AppSettings.SaveSettings();
                }
                catch (Exception e)
                {
                    var message = $"Run Script Error! error=${e.Message}";
                    MessageBox.Show(message);
                }
            });
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item in the script list.", "WARNING");
                return;
            }

            // get selected indexies
            List<(int, int)> indexList = new List<(int, int)>();
            for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                indexList.Add((listViewScript.SelectedIndices[i], GetScriptIndexBySelIndex(i)));

            Task.Run(async () =>
            {
                try
                {
                    // stop selected scripts
                    foreach (var data in indexList)
                    {
                        var script = DataCenter.ActiveAccount.ExecutionScripts[data.Item2];
                        script.Running = false;

                        var response = await LiquidityTradingService.StopScript(AppSettings.ActiveSessionKey, script.Id);

                        BeginInvoke(new MethodInvoker(delegate
                        {
                            var index = data.Item1;
                            listViewScript.Items[index].SubItems[3].Text = ScriptStatus.STOPPED.ToString();
                            listViewScript.Items[index].SubItems[3].ForeColor = Color.Red;
                        }));
                    }

                    AppSettings.SaveSettings();
                }
                catch (Exception e)
                {
                    var message = $"Stop Script Error! error=${e.Message}";
                    MessageBox.Show(message);
                }
            });
        }

        private void buttonShowTrades_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            int index = GetScriptIndexBySelIndex(0);

            RefreshTradeListView(index);

            labelStaticResult.Text = "Trade History";
            listViewLog.Visible = false;
            listViewTrade.Visible = true;
        }

        private void buttonShowLogs_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            int index = GetScriptIndexBySelIndex(0);

            RefreshLogListView(index);

            labelStaticResult.Text = "Script Log";
            listViewLog.Visible = true;
            listViewTrade.Visible = false;
        }

        private void listViewScript_DoubleClick(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count == 0)
                return;

            buttonShowLogs_Click(sender, e);
        }

        private void RefreshLogListView(int scriptIndex)
        {
            if (scriptIndex < 0)
                return;

            listViewLog.Items.Clear();

            foreach (var log in DataCenter.ActiveAccount.ExecutionScripts[scriptIndex].Logs)
            {
                if (!checkBoxDebug.Checked && log.Level == "DEBUG")
                    continue;

                var item = listViewLog.Items.Add(new ListViewItem(new string[]
                {
                    log.Time == null ? "" : Utils.ConvertToLocalTimeString(log.Time),
                    log.Level,
                    log.Log
                }));

                item.UseItemStyleForSubItems = false;
                item.SubItems[1].ForeColor = log.Level == "ERROR" ? Color.Red :
                    log.Level == "WARNING" ? Color.Orange : Color.Black;
            }

            _lastShowLogIndex = scriptIndex;
        }

        private void RefreshTradeListView(int scriptIndex)
        {
            listViewTrade.Items.Clear();

            foreach (var trade in DataCenter.ActiveAccount.ExecutionScripts[scriptIndex].Trades)
            {
                listViewTrade.Items.Add(new ListViewItem(new string[]
                {
                    trade.Time,
                    trade.Id,
                    trade.OrderId,
                    trade.Symbol,
                    trade.Side,
                    trade.Price.ToString(),
                    trade.Size.ToString(),
                    trade.Profit.ToString(),
                    trade.Commission.ToString()
                }));
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            SyncScriptListWithServer();
        }

        private void listViewScript_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts[e.Column] = _sorts.ContainsKey(e.Column) ? !_sorts[e.Column] : true;
            listViewScript.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts[e.Column]);
        }

        private void listViewLog_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts2[e.Column] = _sorts2.ContainsKey(e.Column) ? !_sorts2[e.Column] : true;
            listViewLog.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts2[e.Column]);
        }

        private void listViewTrade_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            _sorts3[e.Column] = _sorts3.ContainsKey(e.Column) ? !_sorts3[e.Column] : true;
            listViewTrade.ListViewItemSorter = new ListViewItemComparer(e.Column, _sorts3[e.Column]);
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
                    ExecutiveScript script = JsonConvert.DeserializeObject<ExecutiveScript>(jsonString);

                    while (DataCenter.ActiveAccount?.ExecutionScripts.Find(s => s.Id == script.Id) != null)
                    {
                        script.Id = $"{script.Id}(2)";
                    }

                    script.Running = false;
                    DataCenter.ActiveAccount?.ExecutionScripts.Add(script);
                }

                AppSettings.SaveSettings();

                RefreshExecutionScriptList();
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
            dialog.FileName = DataCenter.ActiveAccount.ExecutionScripts[index].Id;

            // open dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var filePath = Path.GetDirectoryName(dialog.FileName);

                for (int i = 0; i < listViewScript.SelectedIndices.Count; i++)
                {
                    var scriptIndex = GetScriptIndexBySelIndex(i);
                    var script = DataCenter.ActiveAccount.ExecutionScripts[scriptIndex];
                    var jsonString = JsonConvert.SerializeObject(script);
                    var fileName = listViewScript.SelectedIndices.Count == 1 ? dialog.FileName :
                                   $"{filePath}/{script.Id}.json";

                    File.WriteAllText(fileName, jsonString);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR");
            }
        }

        private void listViewLog_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listViewLog.SelectedIndices.Count == 0)
                return;

            var message = listViewLog.Items[listViewLog.SelectedIndices[0]].SubItems[2].Text;
            Clipboard.SetText(message);
        }

        private void checkBoxDebug_CheckedChanged(object sender, EventArgs e)
        {
            if (_lastShowLogIndex != -1)
                RefreshLogListView(_lastShowLogIndex);
        }

        private void buttonCopyLog_Click(object sender, EventArgs e)
        {
            if (_lastShowLogIndex == -1)
                return;

            string fullLog = "";
            foreach (var log in DataCenter.ActiveAccount.ExecutionScripts[_lastShowLogIndex].Logs)
            {
                fullLog += $"[{Utils.ConvertToLocalTimeString(log.Time)}][{log.Level}]{log.Log}\r\n";
            }

            Clipboard.SetText(fullLog);
        }

        private void buttonVariables_Click(object sender, EventArgs e)
        {
            if (listViewScript.SelectedItems.Count != 1)
            {
                MessageBox.Show("Please select one item in the script list.", "WARNING");
                return;
            }

            var scriptIndex = GetScriptIndexBySelIndex(0);
            var script = DataCenter.ActiveAccount.ExecutionScripts[scriptIndex];

            if (!script.Running)
            {
                MessageBox.Show("You can see variables only when script is running.", "WARNING");
                return;
            }

            VariablesForm form = new VariablesForm(script.Id);
            form.ShowDialog();
        }
    }
}
