using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiquidityTradingClient.Helpers;
using Microsoft.VisualBasic.Logging;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Services;

namespace LiquidityTradingClient.Forms
{
    public partial class VariablesForm : Form
    {
        JObject _variableObject = new JObject();
        string _scriptId;
        int _selectedIndex = -1;

        public VariablesForm(string scriptId)
        {
            _scriptId = scriptId;

            InitializeComponent();
        }

        private void VariablesForm_Load(object sender, EventArgs e)
        {
            InitVariableList();
        }

        private void InitVariableList()
        {
            Task.Run(async () =>
            {
                try
                {
                    var variables = await LiquidityTradingService.GetScriptVariables(AppSettings.ActiveSessionKey, _scriptId);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        var jObject = JObject.Parse(variables);

                        foreach (var property in jObject.Properties())
                        {
                            var item = listViewVariables.Items.Add(new ListViewItem(new string[]
                            {
                                property.Name,
                                property.Value.ToString()
                            }));
                        }
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        var message = $"Get Script Variables Error! error=${e.Message}";
                        MessageBox.Show(message);
                    }));
                }
            });
        }

        private void buttonSet_Click(object sender, EventArgs e)
        {
            if (_selectedIndex == -1)
                return;

            _variableObject[labelKey.Text] = textBoxValue.Text;

            listViewVariables.Items[_selectedIndex].UseItemStyleForSubItems = false;
            listViewVariables.Items[_selectedIndex].SubItems[1].Text = textBoxValue.Text;
            listViewVariables.Items[_selectedIndex].SubItems[1].ForeColor = Color.Red;
        }

        private void listViewVariables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewVariables.SelectedIndices.Count == 0)
                return;

            _selectedIndex = listViewVariables.SelectedIndices[0];
            string key = listViewVariables.Items[_selectedIndex].SubItems[0].Text;
            string value = listViewVariables.Items[_selectedIndex].SubItems[1].Text;

            labelKey.Text = key;
            textBoxValue.Text = value;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (_variableObject.Properties().Count() == 0)
                return;

            Task.Run(async () =>
            {
                try
                {
                    var response = await LiquidityTradingService.SetScriptVariables(
                        AppSettings.ActiveSessionKey, _scriptId, _variableObject.ToString());
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        var message = $"Set Script Variables Error! error=${e.Message}";
                        MessageBox.Show(message);
                    }));
                }
            });
        }
    }
}
