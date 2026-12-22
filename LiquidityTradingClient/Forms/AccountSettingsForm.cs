
using LiquidityTradingClient.Components;
using LiquidityTradingClient.Global;
using LiquidityTradingClient.Helpers;
using LiquidityTradingClient.Models;
using LiquidityTradingClient.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LiquidityTradingClient.Forms
{
    public partial class AccountSettingsForm : Form
    {
        private int _count = 0;

        public AccountSettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            InitExchangeComboBox();

            RefreshAccountList();
        }

        private void InitExchangeComboBox()
        {
            Array exchangeTypes = Enum.GetValues(typeof(LiquidityExchangeType));
            foreach (int exchange in exchangeTypes)
            {
                var item = comboBoxExchange.Items.Add((LiquidityExchangeType)exchange);
            }

            comboBoxExchange.SelectedIndex = 0;
            comboBoxExchange.Select();
        }

        private void RefreshAccountList()
        {
            listViewAccount.Items.Clear();

            foreach (var account in AppSettings.ClientAccounts)
            {
                var item = listViewAccount.Items.Add(new ListViewItem(new string[]
                {
                    account.Exchange.ToString(),
                    $"{account.SessionKey.Substring(0, 6)}******",
                    account.SessionKey == AppSettings.ActiveSessionKey ? "Activated": ""
                }));
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (textBoxAPIKey.Text == "")
            {
                textBoxAPIKey.Focus();
                return;
            }

            buttonStart.Enabled = false;
            buttonClose.Enabled = false;
            var exchangeType = (LiquidityExchangeType)comboBoxExchange.SelectedIndex;

            var task = Task.Run(async () =>
            {
                try
                {
                    var exchange = Constants.ConvertExchangeTypeToString(exchangeType);
                    var sessionKey = await LiquidityTradingService.StartService(
                        exchange, textBoxAPIKey.Text, textBoxAPISecret.Text, textBoxAPIPass.Text);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (AppSettings.GetClientAccount(sessionKey) == null)
                        {
                            var oldAccount = AppSettings.GetClientAccountByExchange(exchangeType);
                            if (checkBoxReplace.Checked && oldAccount != null)
                            {
                                oldAccount.SessionKey = sessionKey;
                            }
                            else
                            {
                                ClientAccount newAccount = new ClientAccount();
                                newAccount.Exchange = exchangeType;
                                newAccount.SessionKey = sessionKey;

                                AppSettings.ClientAccounts.Add(newAccount);
                            }

                            AppSettings.SaveSettings();
                        }

                        var account = AppSettings.GetClientAccount(sessionKey);
                        ActivateAccount(account);

                        MainForm.GetInstance().ShowAlert($"Starting Service Success!");
                        buttonStart.Enabled = true;
                        buttonClose.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().ShowAlert($"Starting service failed!\r\n{e.Message}", SoundType.NOTIFICATION);
                        buttonStart.Enabled = true;
                        buttonClose.Enabled = true;
                    }));
                }
            });
        }

        private void comboBoxExchange_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxExchange.SelectedIndex)
            {
                case 0: // binance
                    textBoxAPISecret.Enabled = true;
                    textBoxAPIPass.Enabled = false;
                    break;
                case 1: // okx
                    textBoxAPISecret.Enabled = true;
                    textBoxAPIPass.Enabled = true;
                    break;
                case 2: // hyperliquid
                    textBoxAPISecret.Enabled = false;
                    textBoxAPIPass.Enabled = false;
                    break;
                default:
                    textBoxAPISecret.Enabled = true;
                    textBoxAPIPass.Enabled = true;
                    break;
            }
        }

        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            if (listViewAccount.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one in the account list.", "WARNING");
                return;
            }

            var index = listViewAccount.SelectedItems[0].Index;
            if (AppSettings.ActiveSessionKey != AppSettings.ClientAccounts[index].SessionKey)
            {
                ActivateAccount(AppSettings.ClientAccounts[index]);
            }
        }

        private void ActivateAccount(ClientAccount account)
        {
            AppSettings.ActiveSessionKey = account.SessionKey;
            DataCenter.ActiveAccount = account;

            MainForm.GetInstance().LoadSymbolData();
            MainForm.GetInstance().GetDiscoveryPane().RefreshDiscoveryScriptList();
            MainForm.GetInstance().GetAutoTradePane().RefreshExecutionScriptList();

            RefreshAccountList();
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listViewAccount.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one in the account list.", "WARNING");
                return;
            }

            buttonRemove.Enabled = false;
            var index = listViewAccount.SelectedItems[0].Index;
            var sessionKey = AppSettings.ClientAccounts[index].SessionKey;

            var task = Task.Run(async () =>
            {
                try
                {
                    var result = await LiquidityTradingService.StopService(sessionKey);

                    BeginInvoke(new MethodInvoker(delegate
                    {
                        AppSettings.ClientAccounts.RemoveAt(index);
                        if (AppSettings.ClientAccounts.Count > 0)
                        {
                            ActivateAccount(AppSettings.ClientAccounts[0]);
                        }
                        else
                        {
                            AppSettings.ActiveSessionKey = null;
                            RefreshAccountList();
                        }

                        buttonRemove.Enabled = true;
                    }));
                }
                catch (Exception e)
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        MainForm.GetInstance().ShowAlert($"Stopping session failed!\r\n{e.Message}", SoundType.NOTIFICATION);
                        buttonRemove.Enabled = true;
                    }));
                }
            });
        }

        private void buttonImport_Click(object sender, EventArgs e)
        {
            // show openfile dialog
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "LiquidityTrading Key Files (*.mtk)|*.mtk|All files (*.*)|*.*";
            dialog.Multiselect = false;

            // open dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string password = PasswordInput.Show("Input", "Enter decrypt password:");
                string jsonString = File.ReadAllText(dialog.FileName);
                string encoded = Utils.Decrypt(jsonString, password);
                var credential = JsonConvert.DeserializeObject<JObject>(encoded);

                textBoxAPIKey.Text = credential["APIKey"].ToString();
                textBoxAPISecret.Text = credential["APISecret"]?.ToString() ?? string.Empty;
                textBoxAPIPass.Text = credential["APIPass"]?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Invalid key file or encrypt password! {ex.Message}", "Error");
            }
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            JObject credential = new JObject();

            credential["APIKey"] = textBoxAPIKey.Text;
            credential["APISecret"] = textBoxAPISecret.Text;
            credential["APIPass"] = textBoxAPIPass.Text;

            string password = PasswordInput.Show("Input", "Enter encrypt password:");
            string encrypted = Utils.Encrypt(credential.ToString(), password);

            // show savefile dialog
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "LiquidityTrading Key Files (*.mtk)|*.mtk|All files (*.*)|*.*";
            dialog.FileName = "LiquidityTradingKey.mtk";

            // open dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var filePath = Path.GetDirectoryName(dialog.FileName);
                File.WriteAllText(dialog.FileName, encrypted);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error! {ex.Message}", "Error");
            }
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            var selectedText = "";

            if (textBoxAPIKey.SelectedText.Length > 0)
                selectedText = textBoxAPIKey.Text;
            else if (textBoxAPISecret.SelectedText.Length > 0)
                selectedText = textBoxAPISecret.Text;
            else if (textBoxAPIPass.SelectedText.Length > 0)
                selectedText = textBoxAPIPass.Text;

            if (selectedText == "")
            {
                _count = 0;

                Clipboard.Clear();
                return;
            }

            int length = selectedText == "" ? 21 : selectedText.Length / 3;
            string text = "";
            if (_count == 1)
                text = selectedText.Substring(length, length);
            else if (_count == 3)
                text = selectedText.Substring(0, length);
            else if (_count == 5)
                text = selectedText.Substring(length * 2);
            else
                text = Utils.RandomHex(length);

            Clipboard.SetText(text);
            _count++;
        }
    }
}
