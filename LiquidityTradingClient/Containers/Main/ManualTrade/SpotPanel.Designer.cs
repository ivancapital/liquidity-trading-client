namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    partial class SpotPanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxOrder = new GroupBox();
            radioButtonStopLimit = new RadioButton();
            radioLimit = new RadioButton();
            radioMarket = new RadioButton();
            labelStaticPrice = new Label();
            textBoxPrice = new TextBox();
            labelSize = new Label();
            textBoxSize = new TextBox();
            buttonBuy = new Button();
            buttonSell = new Button();
            comboBoxSymbol = new ComboBox();
            textBoxAmount = new TextBox();
            checkBoxUSDT = new CheckBox();
            groupBoxTransferAndWithdraw = new GroupBox();
            buttonMaxTransferAmount = new Button();
            comboBoxSpotAsset = new ComboBox();
            labelSpotBalance = new Label();
            labelStaticSpotBalance = new Label();
            comboBoxAddress = new ComboBox();
            comboBoxTransferAsset = new ComboBox();
            comboBoxWithdrawAsset = new ComboBox();
            buttonWithdraw = new Button();
            textBoxWithdrawAmount = new TextBox();
            labelStaticAmount = new Label();
            labelAddress = new Label();
            comboBoxNetwork = new ComboBox();
            labelStaticWithdraw = new Label();
            buttonTransfer = new Button();
            textBoxTransferAmount = new TextBox();
            labelStaticTransferAsset = new Label();
            comboBoxTransferType = new ComboBox();
            labelTransferType = new Label();
            groupBoxOrder.SuspendLayout();
            groupBoxTransferAndWithdraw.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxOrder
            // 
            groupBoxOrder.Controls.Add(radioButtonStopLimit);
            groupBoxOrder.Controls.Add(radioLimit);
            groupBoxOrder.Controls.Add(radioMarket);
            groupBoxOrder.Controls.Add(labelStaticPrice);
            groupBoxOrder.Controls.Add(textBoxPrice);
            groupBoxOrder.Controls.Add(labelSize);
            groupBoxOrder.Controls.Add(textBoxSize);
            groupBoxOrder.Controls.Add(buttonBuy);
            groupBoxOrder.Controls.Add(buttonSell);
            groupBoxOrder.Controls.Add(comboBoxSymbol);
            groupBoxOrder.Controls.Add(textBoxAmount);
            groupBoxOrder.Controls.Add(checkBoxUSDT);
            groupBoxOrder.Location = new Point(6, 9);
            groupBoxOrder.Name = "groupBoxOrder";
            groupBoxOrder.Size = new Size(350, 183);
            groupBoxOrder.TabIndex = 47;
            groupBoxOrder.TabStop = false;
            groupBoxOrder.Text = "Order";
            // 
            // radioButtonStopLimit
            // 
            radioButtonStopLimit.AutoSize = true;
            radioButtonStopLimit.Enabled = false;
            radioButtonStopLimit.Location = new Point(193, 31);
            radioButtonStopLimit.Margin = new Padding(2);
            radioButtonStopLimit.Name = "radioButtonStopLimit";
            radioButtonStopLimit.Size = new Size(79, 19);
            radioButtonStopLimit.TabIndex = 4;
            radioButtonStopLimit.Text = "Stop Limit";
            radioButtonStopLimit.UseVisualStyleBackColor = true;
            radioButtonStopLimit.CheckedChanged += radioButtonStopLimit_CheckedChanged;
            // 
            // radioLimit
            // 
            radioLimit.AutoSize = true;
            radioLimit.Checked = true;
            radioLimit.Location = new Point(17, 31);
            radioLimit.Margin = new Padding(2);
            radioLimit.Name = "radioLimit";
            radioLimit.Size = new Size(52, 19);
            radioLimit.TabIndex = 2;
            radioLimit.TabStop = true;
            radioLimit.Text = "Limit";
            radioLimit.UseVisualStyleBackColor = true;
            radioLimit.CheckedChanged += radioLimit_CheckedChanged;
            // 
            // radioMarket
            // 
            radioMarket.AutoSize = true;
            radioMarket.Location = new Point(100, 31);
            radioMarket.Margin = new Padding(2);
            radioMarket.Name = "radioMarket";
            radioMarket.Size = new Size(62, 19);
            radioMarket.TabIndex = 3;
            radioMarket.Text = "Market";
            radioMarket.UseVisualStyleBackColor = true;
            radioMarket.CheckedChanged += radioMarket_CheckedChanged;
            // 
            // labelStaticPrice
            // 
            labelStaticPrice.AutoSize = true;
            labelStaticPrice.Location = new Point(14, 67);
            labelStaticPrice.Margin = new Padding(2, 0, 2, 0);
            labelStaticPrice.Name = "labelStaticPrice";
            labelStaticPrice.Size = new Size(33, 15);
            labelStaticPrice.TabIndex = 50;
            labelStaticPrice.Text = "Price";
            // 
            // textBoxPrice
            // 
            textBoxPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxPrice.Location = new Point(100, 62);
            textBoxPrice.Margin = new Padding(2);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(88, 25);
            textBoxPrice.TabIndex = 5;
            textBoxPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // labelSize
            // 
            labelSize.AutoSize = true;
            labelSize.Location = new Point(14, 97);
            labelSize.Margin = new Padding(2, 0, 2, 0);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(27, 15);
            labelSize.TabIndex = 54;
            labelSize.Text = "Size";
            // 
            // textBoxSize
            // 
            textBoxSize.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxSize.Location = new Point(100, 92);
            textBoxSize.Margin = new Padding(2);
            textBoxSize.Name = "textBoxSize";
            textBoxSize.Size = new Size(88, 25);
            textBoxSize.TabIndex = 8;
            textBoxSize.TextAlign = HorizontalAlignment.Right;
            // 
            // buttonBuy
            // 
            buttonBuy.BackColor = Color.LimeGreen;
            buttonBuy.FlatAppearance.BorderSize = 0;
            buttonBuy.FlatAppearance.MouseDownBackColor = Color.DarkOliveGreen;
            buttonBuy.FlatAppearance.MouseOverBackColor = Color.PaleGreen;
            buttonBuy.FlatStyle = FlatStyle.Flat;
            buttonBuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBuy.ForeColor = Color.White;
            buttonBuy.Location = new Point(17, 131);
            buttonBuy.Margin = new Padding(2);
            buttonBuy.Name = "buttonBuy";
            buttonBuy.Size = new Size(158, 34);
            buttonBuy.TabIndex = 14;
            buttonBuy.Text = "Buy";
            buttonBuy.UseVisualStyleBackColor = false;
            buttonBuy.Click += buttonLong_Click;
            // 
            // buttonSell
            // 
            buttonSell.BackColor = Color.LightCoral;
            buttonSell.FlatAppearance.BorderSize = 0;
            buttonSell.FlatAppearance.MouseDownBackColor = Color.Brown;
            buttonSell.FlatAppearance.MouseOverBackColor = Color.LightSalmon;
            buttonSell.FlatStyle = FlatStyle.Flat;
            buttonSell.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSell.ForeColor = Color.White;
            buttonSell.Location = new Point(175, 131);
            buttonSell.Margin = new Padding(2);
            buttonSell.Name = "buttonSell";
            buttonSell.Size = new Size(158, 34);
            buttonSell.TabIndex = 15;
            buttonSell.Text = "Sell";
            buttonSell.UseVisualStyleBackColor = false;
            buttonSell.Click += buttonShort_Click;
            // 
            // comboBoxSymbol
            // 
            comboBoxSymbol.FormattingEnabled = true;
            comboBoxSymbol.Location = new Point(193, 64);
            comboBoxSymbol.Name = "comboBoxSymbol";
            comboBoxSymbol.Size = new Size(141, 23);
            comboBoxSymbol.TabIndex = 6;
            // 
            // textBoxAmount
            // 
            textBoxAmount.Enabled = false;
            textBoxAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxAmount.Location = new Point(193, 92);
            textBoxAmount.Margin = new Padding(2);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(81, 25);
            textBoxAmount.TabIndex = 9;
            textBoxAmount.TextAlign = HorizontalAlignment.Right;
            textBoxAmount.TextChanged += textBoxAmount_TextChanged;
            // 
            // checkBoxUSDT
            // 
            checkBoxUSDT.AutoSize = true;
            checkBoxUSDT.Location = new Point(282, 98);
            checkBoxUSDT.Margin = new Padding(2);
            checkBoxUSDT.Name = "checkBoxUSDT";
            checkBoxUSDT.Size = new Size(53, 19);
            checkBoxUSDT.TabIndex = 68;
            checkBoxUSDT.Text = "USDT";
            checkBoxUSDT.UseVisualStyleBackColor = true;
            checkBoxUSDT.CheckedChanged += checkBoxUSDT_CheckedChanged;
            // 
            // groupBoxTransferAndWithdraw
            // 
            groupBoxTransferAndWithdraw.Controls.Add(buttonMaxTransferAmount);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxSpotAsset);
            groupBoxTransferAndWithdraw.Controls.Add(labelSpotBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticSpotBalance);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxAddress);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxTransferAsset);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxWithdrawAsset);
            groupBoxTransferAndWithdraw.Controls.Add(buttonWithdraw);
            groupBoxTransferAndWithdraw.Controls.Add(textBoxWithdrawAmount);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticAmount);
            groupBoxTransferAndWithdraw.Controls.Add(labelAddress);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxNetwork);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticWithdraw);
            groupBoxTransferAndWithdraw.Controls.Add(buttonTransfer);
            groupBoxTransferAndWithdraw.Controls.Add(textBoxTransferAmount);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticTransferAsset);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxTransferType);
            groupBoxTransferAndWithdraw.Controls.Add(labelTransferType);
            groupBoxTransferAndWithdraw.Location = new Point(6, 208);
            groupBoxTransferAndWithdraw.Name = "groupBoxTransferAndWithdraw";
            groupBoxTransferAndWithdraw.Size = new Size(350, 287);
            groupBoxTransferAndWithdraw.TabIndex = 49;
            groupBoxTransferAndWithdraw.TabStop = false;
            groupBoxTransferAndWithdraw.Text = "Transfer && Withdraw";
            // 
            // buttonMaxTransferAmount
            // 
            buttonMaxTransferAmount.Location = new Point(195, 192);
            buttonMaxTransferAmount.Name = "buttonMaxTransferAmount";
            buttonMaxTransferAmount.Size = new Size(54, 30);
            buttonMaxTransferAmount.TabIndex = 56;
            buttonMaxTransferAmount.Text = "Max";
            buttonMaxTransferAmount.UseVisualStyleBackColor = true;
            buttonMaxTransferAmount.Click += buttonMaxTransferAmount_Click;
            // 
            // comboBoxSpotAsset
            // 
            comboBoxSpotAsset.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxSpotAsset.FormattingEnabled = true;
            comboBoxSpotAsset.Items.AddRange(new object[] { "USDT", "USDC", "BNB", "ETH", "BTC", "TRX", "SOL", "POL" });
            comboBoxSpotAsset.Location = new Point(264, 244);
            comboBoxSpotAsset.Name = "comboBoxSpotAsset";
            comboBoxSpotAsset.Size = new Size(69, 23);
            comboBoxSpotAsset.TabIndex = 54;
            comboBoxSpotAsset.SelectedIndexChanged += comboBoxSpotAsset_SelectedIndexChanged;
            // 
            // labelSpotBalance
            // 
            labelSpotBalance.AutoSize = true;
            labelSpotBalance.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelSpotBalance.Location = new Point(126, 244);
            labelSpotBalance.Margin = new Padding(2, 0, 2, 0);
            labelSpotBalance.Name = "labelSpotBalance";
            labelSpotBalance.Size = new Size(0, 19);
            labelSpotBalance.TabIndex = 53;
            // 
            // labelStaticSpotBalance
            // 
            labelStaticSpotBalance.AutoSize = true;
            labelStaticSpotBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStaticSpotBalance.Location = new Point(12, 244);
            labelStaticSpotBalance.Margin = new Padding(2, 0, 2, 0);
            labelStaticSpotBalance.Name = "labelStaticSpotBalance";
            labelStaticSpotBalance.Size = new Size(87, 17);
            labelStaticSpotBalance.TabIndex = 52;
            labelStaticSpotBalance.Text = "Spot Balance";
            // 
            // comboBoxAddress
            // 
            comboBoxAddress.FormattingEnabled = true;
            comboBoxAddress.Items.AddRange(new object[] { "0xA35d6c7fBCF1b26A00bDb88fbc909c004Ec76b37", "0xc55a774522f1E0A05E62E53565D58Ec8d55B481A", "0xf7Efb6d6Ee36A5585445b7aFE618F8978dF8B587", "TYsYMWYdeB3S8LgeKtLnpE3DpnW9ZqcoSx", "0x048e4513ecBf7d07Ba0Bb8CdAbccBD4b3c9968Bc", "0x8608c36E43B7582b310e0076fCca571E8AFc7857", "0xA288ED5221Ff9Cfa5e79C7BbbA838fca710CEB50" });
            comboBoxAddress.Location = new Point(121, 165);
            comboBoxAddress.Name = "comboBoxAddress";
            comboBoxAddress.Size = new Size(212, 23);
            comboBoxAddress.TabIndex = 51;
            // 
            // comboBoxTransferAsset
            // 
            comboBoxTransferAsset.FormattingEnabled = true;
            comboBoxTransferAsset.Items.AddRange(new object[] { "USDT", "USDC", "BNB", "ETH", "BTC", "TRX", "SOL", "POL" });
            comboBoxTransferAsset.Location = new Point(234, 60);
            comboBoxTransferAsset.Name = "comboBoxTransferAsset";
            comboBoxTransferAsset.Size = new Size(99, 23);
            comboBoxTransferAsset.TabIndex = 2;
            // 
            // comboBoxWithdrawAsset
            // 
            comboBoxWithdrawAsset.FormattingEnabled = true;
            comboBoxWithdrawAsset.Items.AddRange(new object[] { "USDT", "USDC", "BNB", "ETH", "BTC", "TRX", "SOL", "POL" });
            comboBoxWithdrawAsset.Location = new Point(121, 134);
            comboBoxWithdrawAsset.Name = "comboBoxWithdrawAsset";
            comboBoxWithdrawAsset.Size = new Size(107, 23);
            comboBoxWithdrawAsset.TabIndex = 4;
            // 
            // buttonWithdraw
            // 
            buttonWithdraw.Location = new Point(253, 192);
            buttonWithdraw.Name = "buttonWithdraw";
            buttonWithdraw.Size = new Size(81, 30);
            buttonWithdraw.TabIndex = 8;
            buttonWithdraw.Text = "Withdraw";
            buttonWithdraw.UseVisualStyleBackColor = true;
            buttonWithdraw.Click += buttonWithdraw_Click;
            // 
            // textBoxWithdrawAmount
            // 
            textBoxWithdrawAmount.Font = new Font("Segoe UI", 9.75F);
            textBoxWithdrawAmount.Location = new Point(121, 194);
            textBoxWithdrawAmount.Margin = new Padding(2);
            textBoxWithdrawAmount.Name = "textBoxWithdrawAmount";
            textBoxWithdrawAmount.Size = new Size(70, 25);
            textBoxWithdrawAmount.TabIndex = 7;
            textBoxWithdrawAmount.TextAlign = HorizontalAlignment.Right;
            // 
            // labelStaticAmount
            // 
            labelStaticAmount.AutoSize = true;
            labelStaticAmount.Location = new Point(14, 200);
            labelStaticAmount.Margin = new Padding(2, 0, 2, 0);
            labelStaticAmount.Name = "labelStaticAmount";
            labelStaticAmount.Size = new Size(51, 15);
            labelStaticAmount.TabIndex = 50;
            labelStaticAmount.Text = "Amount";
            // 
            // labelAddress
            // 
            labelAddress.AutoSize = true;
            labelAddress.Location = new Point(14, 169);
            labelAddress.Margin = new Padding(2, 0, 2, 0);
            labelAddress.Name = "labelAddress";
            labelAddress.Size = new Size(49, 15);
            labelAddress.TabIndex = 48;
            labelAddress.Text = "Address";
            // 
            // comboBoxNetwork
            // 
            comboBoxNetwork.FormattingEnabled = true;
            comboBoxNetwork.Items.AddRange(new object[] { "BSC", "ETH", "TRX", "SOL", "ARBITRUM", "MATIC", "AVAXC", "NEAR", "EOS", "XTZ" });
            comboBoxNetwork.Location = new Point(233, 134);
            comboBoxNetwork.Name = "comboBoxNetwork";
            comboBoxNetwork.Size = new Size(100, 23);
            comboBoxNetwork.TabIndex = 5;
            // 
            // labelStaticWithdraw
            // 
            labelStaticWithdraw.AutoSize = true;
            labelStaticWithdraw.Location = new Point(14, 137);
            labelStaticWithdraw.Margin = new Padding(2, 0, 2, 0);
            labelStaticWithdraw.Name = "labelStaticWithdraw";
            labelStaticWithdraw.Size = new Size(93, 15);
            labelStaticWithdraw.TabIndex = 46;
            labelStaticWithdraw.Text = "Coin && Network";
            // 
            // buttonTransfer
            // 
            buttonTransfer.Location = new Point(120, 89);
            buttonTransfer.Name = "buttonTransfer";
            buttonTransfer.Size = new Size(214, 35);
            buttonTransfer.TabIndex = 3;
            buttonTransfer.Text = "Transfer";
            buttonTransfer.UseVisualStyleBackColor = true;
            buttonTransfer.Click += buttonTransfer_Click;
            // 
            // textBoxTransferAmount
            // 
            textBoxTransferAmount.Font = new Font("Segoe UI", 9.75F);
            textBoxTransferAmount.Location = new Point(120, 59);
            textBoxTransferAmount.Margin = new Padding(2);
            textBoxTransferAmount.Name = "textBoxTransferAmount";
            textBoxTransferAmount.Size = new Size(109, 25);
            textBoxTransferAmount.TabIndex = 1;
            textBoxTransferAmount.TextAlign = HorizontalAlignment.Right;
            // 
            // labelStaticTransferAsset
            // 
            labelStaticTransferAsset.AutoSize = true;
            labelStaticTransferAsset.Location = new Point(14, 64);
            labelStaticTransferAsset.Margin = new Padding(2, 0, 2, 0);
            labelStaticTransferAsset.Name = "labelStaticTransferAsset";
            labelStaticTransferAsset.Size = new Size(95, 15);
            labelStaticTransferAsset.TabIndex = 43;
            labelStaticTransferAsset.Text = "Amount && Asset";
            // 
            // comboBoxTransferType
            // 
            comboBoxTransferType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTransferType.FormattingEnabled = true;
            comboBoxTransferType.Items.AddRange(new object[] { "MAIN_UMFUTURE", "UMFUTURE_MAIN", "MAIN_C2C", "MAIN_CMFUTURE", "MAIN_MARGIN", "MAIN_MINING", "C2C_MAIN", "C2C_UMFUTURE", "C2C_MINING", "UMFUTURE_C2C", "UMFUTURE_MARGIN", "CMFUTURE_MAIN", "MARGIN_MAIN", "MARGIN_UMFUTURE", "MINING_MAIN", "MINING_UMFUTURE", "MINING_C2C", "FUNDING_MAIN", "FUNDING_UMFUTURE" });
            comboBoxTransferType.Location = new Point(120, 31);
            comboBoxTransferType.Name = "comboBoxTransferType";
            comboBoxTransferType.Size = new Size(214, 23);
            comboBoxTransferType.TabIndex = 0;
            // 
            // labelTransferType
            // 
            labelTransferType.AutoSize = true;
            labelTransferType.Location = new Point(13, 34);
            labelTransferType.Margin = new Padding(2, 0, 2, 0);
            labelTransferType.Name = "labelTransferType";
            labelTransferType.Size = new Size(75, 15);
            labelTransferType.TabIndex = 41;
            labelTransferType.Text = "Transfer Type";
            // 
            // SpotPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBoxTransferAndWithdraw);
            Controls.Add(groupBoxOrder);
            Margin = new Padding(2);
            Name = "SpotPanel";
            Size = new Size(365, 508);
            Load += SpotPanel_Load;
            groupBoxOrder.ResumeLayout(false);
            groupBoxOrder.PerformLayout();
            groupBoxTransferAndWithdraw.ResumeLayout(false);
            groupBoxTransferAndWithdraw.PerformLayout();
            ResumeLayout(false);
        }

        private void RadioButtonStopLimit_CheckedChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private GroupBox groupBoxOrder;
        private RadioButton radioButtonStopLimit;
        private RadioButton radioLimit;
        private RadioButton radioMarket;
        private Label labelStaticPrice;
        private TextBox textBoxPrice;
        private Label labelSize;
        private TextBox textBoxSize;
        private Button buttonBuy;
        private Button buttonSell;
        private ComboBox comboBoxSymbol;
        private TextBox textBoxAmount;
        private CheckBox checkBoxUSDT;
        private GroupBox groupBoxTransferAndWithdraw;
        private ComboBox comboBoxTransferAsset;
        private ComboBox comboBoxWithdrawAsset;
        private Button buttonWithdraw;
        private TextBox textBoxWithdrawAmount;
        private Label labelStaticAmount;
        private Label labelAddress;
        private ComboBox comboBoxNetwork;
        private Label labelStaticWithdraw;
        private Button buttonTransfer;
        private TextBox textBoxTransferAmount;
        private Label labelStaticTransferAsset;
        private ComboBox comboBoxTransferType;
        private Label labelTransferType;
        private ComboBox comboBoxAddress;
        private ComboBox comboBoxSpotAsset;
        private Label labelSpotBalance;
        private Label labelStaticSpotBalance;
        private Button buttonMaxTransferAmount;
    }
}
