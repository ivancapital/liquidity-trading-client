using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    partial class FuturesPanel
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
            checkBoxTPSLMarket = new CheckBox();
            buttonTPSLOrder = new Button();
            radioButtonStopLimit = new RadioButton();
            buttonClose = new Button();
            comboBoxLeverage = new ComboBox();
            radioLimit = new RadioButton();
            labelNotionalCap = new Label();
            radioMarket = new RadioButton();
            buttonSetLeverage = new Button();
            labelStaticPrice = new Label();
            labelLeverage = new Label();
            textBoxPrice = new TextBox();
            labelSize = new Label();
            textBoxSize = new TextBox();
            textBoxTakeProfit = new TextBox();
            textBoxStopLoss = new TextBox();
            buttonLong = new Button();
            buttonShort = new Button();
            comboBoxSymbol = new ComboBox();
            button25Percent = new Button();
            button50Percent = new Button();
            button75Percent = new Button();
            button100Percent = new Button();
            checkBoxTakeProfit = new CheckBox();
            checkBoxStopLoss = new CheckBox();
            labelTakeProfit = new Label();
            labelStopLoss = new Label();
            textBoxAmount = new TextBox();
            checkBoxUSDT = new CheckBox();
            groupBoxPositionSize = new GroupBox();
            comboBoxTradingSize = new ComboBox();
            labelTradingSize = new Label();
            labelPositionSize = new Label();
            labelMaxSLValue = new Label();
            labelStaticPositionSize = new Label();
            labelEquals2 = new Label();
            textBoxSLRatio = new TextBox();
            labelStaticMaxSLValue = new Label();
            labelStaticTradingCapital = new Label();
            textBoxTradingCapital = new TextBox();
            labelStaticMinSLPriceOffset = new Label();
            textBoxMinSLPO = new TextBox();
            groupBoxTransferAndWithdraw = new GroupBox();
            buttonFuturesPnl = new Button();
            buttonMaxTransferAmount = new Button();
            labelMarginRatio = new Label();
            labelStaticMarginRatio = new Label();
            comboBoxSpotAsset = new ComboBox();
            labelSpotBalance = new Label();
            labelStaticSpotBalance = new Label();
            labelStaticMarginBalance = new Label();
            labelUnRealizedPNL = new Label();
            labelBalance = new Label();
            labelMarginBalance = new Label();
            labelStaticUnrealizedPNL = new Label();
            labelStaticBalance = new Label();
            comboBoxTransferAsset = new ComboBox();
            buttonTransfer = new Button();
            textBoxTransferAmount = new TextBox();
            labelStaticTransferAsset = new Label();
            comboBoxTransferType = new ComboBox();
            labelTransferType = new Label();
            groupBoxOrder.SuspendLayout();
            groupBoxPositionSize.SuspendLayout();
            groupBoxTransferAndWithdraw.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxOrder
            // 
            groupBoxOrder.Controls.Add(checkBoxTPSLMarket);
            groupBoxOrder.Controls.Add(buttonTPSLOrder);
            groupBoxOrder.Controls.Add(radioButtonStopLimit);
            groupBoxOrder.Controls.Add(buttonClose);
            groupBoxOrder.Controls.Add(comboBoxLeverage);
            groupBoxOrder.Controls.Add(radioLimit);
            groupBoxOrder.Controls.Add(labelNotionalCap);
            groupBoxOrder.Controls.Add(radioMarket);
            groupBoxOrder.Controls.Add(buttonSetLeverage);
            groupBoxOrder.Controls.Add(labelStaticPrice);
            groupBoxOrder.Controls.Add(labelLeverage);
            groupBoxOrder.Controls.Add(textBoxPrice);
            groupBoxOrder.Controls.Add(labelSize);
            groupBoxOrder.Controls.Add(textBoxSize);
            groupBoxOrder.Controls.Add(textBoxTakeProfit);
            groupBoxOrder.Controls.Add(textBoxStopLoss);
            groupBoxOrder.Controls.Add(buttonLong);
            groupBoxOrder.Controls.Add(buttonShort);
            groupBoxOrder.Controls.Add(comboBoxSymbol);
            groupBoxOrder.Controls.Add(button25Percent);
            groupBoxOrder.Controls.Add(button50Percent);
            groupBoxOrder.Controls.Add(button75Percent);
            groupBoxOrder.Controls.Add(button100Percent);
            groupBoxOrder.Controls.Add(checkBoxTakeProfit);
            groupBoxOrder.Controls.Add(checkBoxStopLoss);
            groupBoxOrder.Controls.Add(labelTakeProfit);
            groupBoxOrder.Controls.Add(labelStopLoss);
            groupBoxOrder.Controls.Add(textBoxAmount);
            groupBoxOrder.Controls.Add(checkBoxUSDT);
            groupBoxOrder.Location = new Point(6, 9);
            groupBoxOrder.Name = "groupBoxOrder";
            groupBoxOrder.Size = new Size(350, 312);
            groupBoxOrder.TabIndex = 47;
            groupBoxOrder.TabStop = false;
            groupBoxOrder.Text = "Order";
            // 
            // checkBoxTPSLMarket
            // 
            checkBoxTPSLMarket.AutoSize = true;
            checkBoxTPSLMarket.Checked = true;
            checkBoxTPSLMarket.CheckState = CheckState.Checked;
            checkBoxTPSLMarket.Location = new Point(268, 237);
            checkBoxTPSLMarket.Margin = new Padding(2);
            checkBoxTPSLMarket.Name = "checkBoxTPSLMarket";
            checkBoxTPSLMarket.Size = new Size(63, 19);
            checkBoxTPSLMarket.TabIndex = 74;
            checkBoxTPSLMarket.Text = "Market";
            checkBoxTPSLMarket.UseVisualStyleBackColor = true;
            // 
            // buttonTPSLOrder
            // 
            buttonTPSLOrder.BackColor = Color.LightSeaGreen;
            buttonTPSLOrder.Enabled = false;
            buttonTPSLOrder.FlatAppearance.BorderSize = 0;
            buttonTPSLOrder.FlatAppearance.MouseDownBackColor = Color.DarkCyan;
            buttonTPSLOrder.FlatAppearance.MouseOverBackColor = Color.PaleTurquoise;
            buttonTPSLOrder.FlatStyle = FlatStyle.Flat;
            buttonTPSLOrder.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTPSLOrder.ForeColor = Color.White;
            buttonTPSLOrder.Location = new Point(268, 264);
            buttonTPSLOrder.Margin = new Padding(2);
            buttonTPSLOrder.Name = "buttonTPSLOrder";
            buttonTPSLOrder.Size = new Size(72, 30);
            buttonTPSLOrder.TabIndex = 21;
            buttonTPSLOrder.Text = "Order";
            buttonTPSLOrder.UseVisualStyleBackColor = false;
            buttonTPSLOrder.Click += buttonTPSLOrder_Click;
            // 
            // radioButtonStopLimit
            // 
            radioButtonStopLimit.AutoSize = true;
            radioButtonStopLimit.Enabled = false;
            radioButtonStopLimit.Location = new Point(193, 64);
            radioButtonStopLimit.Margin = new Padding(2);
            radioButtonStopLimit.Name = "radioButtonStopLimit";
            radioButtonStopLimit.Size = new Size(79, 19);
            radioButtonStopLimit.TabIndex = 4;
            radioButtonStopLimit.Text = "Stop Limit";
            radioButtonStopLimit.UseVisualStyleBackColor = true;
            radioButtonStopLimit.CheckedChanged += radioButtonStopLimit_CheckedChanged;
            // 
            // buttonClose
            // 
            buttonClose.BackColor = Color.LightSeaGreen;
            buttonClose.FlatAppearance.BorderSize = 0;
            buttonClose.FlatAppearance.MouseDownBackColor = Color.DarkCyan;
            buttonClose.FlatAppearance.MouseOverBackColor = Color.PaleTurquoise;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClose.ForeColor = Color.White;
            buttonClose.Location = new Point(235, 192);
            buttonClose.Margin = new Padding(2);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(105, 34);
            buttonClose.TabIndex = 16;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = false;
            buttonClose.Click += buttonClose_Click;
            // 
            // comboBoxLeverage
            // 
            comboBoxLeverage.FormattingEnabled = true;
            comboBoxLeverage.Location = new Point(76, 27);
            comboBoxLeverage.Margin = new Padding(2);
            comboBoxLeverage.Name = "comboBoxLeverage";
            comboBoxLeverage.Size = new Size(60, 23);
            comboBoxLeverage.TabIndex = 0;
            comboBoxLeverage.SelectedIndexChanged += comboBoxLeverage_SelectedIndexChanged;
            // 
            // radioLimit
            // 
            radioLimit.AutoSize = true;
            radioLimit.Checked = true;
            radioLimit.Location = new Point(17, 64);
            radioLimit.Margin = new Padding(2);
            radioLimit.Name = "radioLimit";
            radioLimit.Size = new Size(52, 19);
            radioLimit.TabIndex = 2;
            radioLimit.TabStop = true;
            radioLimit.Text = "Limit";
            radioLimit.UseVisualStyleBackColor = true;
            radioLimit.CheckedChanged += radioLimit_CheckedChanged;
            // 
            // labelNotionalCap
            // 
            labelNotionalCap.AutoSize = true;
            labelNotionalCap.ForeColor = Color.Black;
            labelNotionalCap.Location = new Point(214, 30);
            labelNotionalCap.Margin = new Padding(2, 0, 2, 0);
            labelNotionalCap.Name = "labelNotionalCap";
            labelNotionalCap.Size = new Size(89, 15);
            labelNotionalCap.TabIndex = 73;
            labelNotionalCap.Text = "NotionalCap : 0";
            // 
            // radioMarket
            // 
            radioMarket.AutoSize = true;
            radioMarket.Location = new Point(100, 64);
            radioMarket.Margin = new Padding(2);
            radioMarket.Name = "radioMarket";
            radioMarket.Size = new Size(62, 19);
            radioMarket.TabIndex = 3;
            radioMarket.Text = "Market";
            radioMarket.UseVisualStyleBackColor = true;
            radioMarket.CheckedChanged += radioMarket_CheckedChanged;
            // 
            // buttonSetLeverage
            // 
            buttonSetLeverage.Location = new Point(141, 24);
            buttonSetLeverage.Name = "buttonSetLeverage";
            buttonSetLeverage.Size = new Size(60, 28);
            buttonSetLeverage.TabIndex = 1;
            buttonSetLeverage.Text = "Set";
            buttonSetLeverage.UseVisualStyleBackColor = true;
            buttonSetLeverage.Click += buttonSetLeverage_Click;
            // 
            // labelStaticPrice
            // 
            labelStaticPrice.AutoSize = true;
            labelStaticPrice.Location = new Point(14, 100);
            labelStaticPrice.Margin = new Padding(2, 0, 2, 0);
            labelStaticPrice.Name = "labelStaticPrice";
            labelStaticPrice.Size = new Size(33, 15);
            labelStaticPrice.TabIndex = 50;
            labelStaticPrice.Text = "Price";
            // 
            // labelLeverage
            // 
            labelLeverage.AutoSize = true;
            labelLeverage.Location = new Point(14, 30);
            labelLeverage.Margin = new Padding(2, 0, 2, 0);
            labelLeverage.Name = "labelLeverage";
            labelLeverage.Size = new Size(54, 15);
            labelLeverage.TabIndex = 71;
            labelLeverage.Text = "Leverage";
            // 
            // textBoxPrice
            // 
            textBoxPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxPrice.Location = new Point(74, 95);
            textBoxPrice.Margin = new Padding(2);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(79, 25);
            textBoxPrice.TabIndex = 5;
            textBoxPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // labelSize
            // 
            labelSize.AutoSize = true;
            labelSize.Location = new Point(14, 130);
            labelSize.Margin = new Padding(2, 0, 2, 0);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(27, 15);
            labelSize.TabIndex = 54;
            labelSize.Text = "Size";
            // 
            // textBoxSize
            // 
            textBoxSize.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxSize.Location = new Point(74, 125);
            textBoxSize.Margin = new Padding(2);
            textBoxSize.Name = "textBoxSize";
            textBoxSize.Size = new Size(79, 25);
            textBoxSize.TabIndex = 8;
            textBoxSize.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxTakeProfit
            // 
            textBoxTakeProfit.Enabled = false;
            textBoxTakeProfit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxTakeProfit.Location = new Point(180, 236);
            textBoxTakeProfit.Margin = new Padding(2);
            textBoxTakeProfit.Name = "textBoxTakeProfit";
            textBoxTakeProfit.Size = new Size(80, 25);
            textBoxTakeProfit.TabIndex = 18;
            textBoxTakeProfit.TextAlign = HorizontalAlignment.Right;
            textBoxTakeProfit.TextChanged += textBoxTakeProfit_TextChanged;
            // 
            // textBoxStopLoss
            // 
            textBoxStopLoss.Enabled = false;
            textBoxStopLoss.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxStopLoss.Location = new Point(180, 267);
            textBoxStopLoss.Margin = new Padding(2);
            textBoxStopLoss.Name = "textBoxStopLoss";
            textBoxStopLoss.Size = new Size(80, 25);
            textBoxStopLoss.TabIndex = 20;
            textBoxStopLoss.TextAlign = HorizontalAlignment.Right;
            textBoxStopLoss.TextChanged += textBoxStopLoss_TextChanged;
            // 
            // buttonLong
            // 
            buttonLong.BackColor = Color.LimeGreen;
            buttonLong.FlatAppearance.BorderSize = 0;
            buttonLong.FlatAppearance.MouseDownBackColor = Color.DarkOliveGreen;
            buttonLong.FlatAppearance.MouseOverBackColor = Color.PaleGreen;
            buttonLong.FlatStyle = FlatStyle.Flat;
            buttonLong.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLong.ForeColor = Color.White;
            buttonLong.Location = new Point(15, 192);
            buttonLong.Margin = new Padding(2);
            buttonLong.Name = "buttonLong";
            buttonLong.Size = new Size(110, 34);
            buttonLong.TabIndex = 14;
            buttonLong.Text = "Long";
            buttonLong.UseVisualStyleBackColor = false;
            buttonLong.Click += buttonLong_Click;
            // 
            // buttonShort
            // 
            buttonShort.BackColor = Color.LightCoral;
            buttonShort.FlatAppearance.BorderSize = 0;
            buttonShort.FlatAppearance.MouseDownBackColor = Color.Brown;
            buttonShort.FlatAppearance.MouseOverBackColor = Color.LightSalmon;
            buttonShort.FlatStyle = FlatStyle.Flat;
            buttonShort.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShort.ForeColor = Color.White;
            buttonShort.Location = new Point(125, 192);
            buttonShort.Margin = new Padding(2);
            buttonShort.Name = "buttonShort";
            buttonShort.Size = new Size(110, 34);
            buttonShort.TabIndex = 15;
            buttonShort.Text = "Short";
            buttonShort.UseVisualStyleBackColor = false;
            buttonShort.Click += buttonShort_Click;
            // 
            // comboBoxSymbol
            // 
            comboBoxSymbol.FormattingEnabled = true;
            comboBoxSymbol.Location = new Point(158, 97);
            comboBoxSymbol.Name = "comboBoxSymbol";
            comboBoxSymbol.Size = new Size(90, 23);
            comboBoxSymbol.TabIndex = 6;
            comboBoxSymbol.SelectedIndexChanged += comboBoxSymbol_SelectedIndexChanged;
            // 
            // button25Percent
            // 
            button25Percent.Location = new Point(74, 156);
            button25Percent.Name = "button25Percent";
            button25Percent.Size = new Size(65, 25);
            button25Percent.TabIndex = 10;
            button25Percent.Text = "25%";
            button25Percent.UseVisualStyleBackColor = true;
            button25Percent.Click += button25Percent_Click;
            // 
            // button50Percent
            // 
            button50Percent.Location = new Point(141, 156);
            button50Percent.Name = "button50Percent";
            button50Percent.Size = new Size(65, 25);
            button50Percent.TabIndex = 11;
            button50Percent.Text = "50%";
            button50Percent.UseVisualStyleBackColor = true;
            button50Percent.Click += button50Percent_Click;
            // 
            // button75Percent
            // 
            button75Percent.Location = new Point(208, 156);
            button75Percent.Name = "button75Percent";
            button75Percent.Size = new Size(65, 25);
            button75Percent.TabIndex = 12;
            button75Percent.Text = "75%";
            button75Percent.UseVisualStyleBackColor = true;
            button75Percent.Click += button75Percent_Click;
            // 
            // button100Percent
            // 
            button100Percent.Location = new Point(275, 156);
            button100Percent.Name = "button100Percent";
            button100Percent.Size = new Size(65, 25);
            button100Percent.TabIndex = 13;
            button100Percent.Text = "100%";
            button100Percent.UseVisualStyleBackColor = true;
            button100Percent.Click += button100Percent_Click;
            // 
            // checkBoxTakeProfit
            // 
            checkBoxTakeProfit.AutoSize = true;
            checkBoxTakeProfit.Location = new Point(15, 240);
            checkBoxTakeProfit.Margin = new Padding(2);
            checkBoxTakeProfit.Name = "checkBoxTakeProfit";
            checkBoxTakeProfit.Size = new Size(82, 19);
            checkBoxTakeProfit.TabIndex = 17;
            checkBoxTakeProfit.Text = "Take Profit";
            checkBoxTakeProfit.UseVisualStyleBackColor = true;
            checkBoxTakeProfit.CheckedChanged += checkBoxTakeProfit_CheckedChanged;
            // 
            // checkBoxStopLoss
            // 
            checkBoxStopLoss.AutoSize = true;
            checkBoxStopLoss.Location = new Point(15, 271);
            checkBoxStopLoss.Margin = new Padding(2);
            checkBoxStopLoss.Name = "checkBoxStopLoss";
            checkBoxStopLoss.Size = new Size(76, 19);
            checkBoxStopLoss.TabIndex = 19;
            checkBoxStopLoss.Text = "Stop Loss";
            checkBoxStopLoss.UseVisualStyleBackColor = true;
            checkBoxStopLoss.CheckedChanged += checkBoxStopLoss_CheckedChanged;
            // 
            // labelTakeProfit
            // 
            labelTakeProfit.AutoSize = true;
            labelTakeProfit.Location = new Point(123, 241);
            labelTakeProfit.Margin = new Padding(2, 0, 2, 0);
            labelTakeProfit.Name = "labelTakeProfit";
            labelTakeProfit.Size = new Size(0, 15);
            labelTakeProfit.TabIndex = 66;
            // 
            // labelStopLoss
            // 
            labelStopLoss.AutoSize = true;
            labelStopLoss.Location = new Point(123, 272);
            labelStopLoss.Margin = new Padding(2, 0, 2, 0);
            labelStopLoss.Name = "labelStopLoss";
            labelStopLoss.Size = new Size(0, 15);
            labelStopLoss.TabIndex = 67;
            // 
            // textBoxAmount
            // 
            textBoxAmount.Enabled = false;
            textBoxAmount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxAmount.Location = new Point(158, 125);
            textBoxAmount.Margin = new Padding(2);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(90, 25);
            textBoxAmount.TabIndex = 9;
            textBoxAmount.TextAlign = HorizontalAlignment.Right;
            textBoxAmount.TextChanged += textBoxAmount_TextChanged;
            // 
            // checkBoxUSDT
            // 
            checkBoxUSDT.AutoSize = true;
            checkBoxUSDT.Location = new Point(256, 131);
            checkBoxUSDT.Margin = new Padding(2);
            checkBoxUSDT.Name = "checkBoxUSDT";
            checkBoxUSDT.Size = new Size(54, 19);
            checkBoxUSDT.TabIndex = 68;
            checkBoxUSDT.Text = "USDT";
            checkBoxUSDT.UseVisualStyleBackColor = true;
            checkBoxUSDT.CheckedChanged += checkBoxUSDT_CheckedChanged;
            // 
            // groupBoxPositionSize
            // 
            groupBoxPositionSize.Controls.Add(comboBoxTradingSize);
            groupBoxPositionSize.Controls.Add(labelTradingSize);
            groupBoxPositionSize.Controls.Add(labelPositionSize);
            groupBoxPositionSize.Controls.Add(labelMaxSLValue);
            groupBoxPositionSize.Controls.Add(labelStaticPositionSize);
            groupBoxPositionSize.Controls.Add(labelEquals2);
            groupBoxPositionSize.Controls.Add(textBoxSLRatio);
            groupBoxPositionSize.Controls.Add(labelStaticMaxSLValue);
            groupBoxPositionSize.Controls.Add(labelStaticTradingCapital);
            groupBoxPositionSize.Controls.Add(textBoxTradingCapital);
            groupBoxPositionSize.Controls.Add(labelStaticMinSLPriceOffset);
            groupBoxPositionSize.Controls.Add(textBoxMinSLPO);
            groupBoxPositionSize.Location = new Point(6, 331);
            groupBoxPositionSize.Name = "groupBoxPositionSize";
            groupBoxPositionSize.Size = new Size(350, 160);
            groupBoxPositionSize.TabIndex = 48;
            groupBoxPositionSize.TabStop = false;
            groupBoxPositionSize.Text = "Position Size && SL";
            // 
            // comboBoxTradingSize
            // 
            comboBoxTradingSize.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTradingSize.FormattingEnabled = true;
            comboBoxTradingSize.Items.AddRange(new object[] { "Small", "Normal", "Large" });
            comboBoxTradingSize.Location = new Point(92, 29);
            comboBoxTradingSize.Name = "comboBoxTradingSize";
            comboBoxTradingSize.Size = new Size(75, 23);
            comboBoxTradingSize.TabIndex = 0;
            comboBoxTradingSize.SelectedIndexChanged += comboBoxTradingSize_SelectedIndexChanged;
            // 
            // labelTradingSize
            // 
            labelTradingSize.AutoSize = true;
            labelTradingSize.Location = new Point(14, 32);
            labelTradingSize.Margin = new Padding(2, 0, 2, 0);
            labelTradingSize.Name = "labelTradingSize";
            labelTradingSize.Size = new Size(70, 15);
            labelTradingSize.TabIndex = 70;
            labelTradingSize.Text = "Trading Size";
            // 
            // labelPositionSize
            // 
            labelPositionSize.AutoSize = true;
            labelPositionSize.Font = new Font("Calibri", 11.25F, FontStyle.Bold);
            labelPositionSize.ForeColor = Color.Black;
            labelPositionSize.Location = new Point(271, 128);
            labelPositionSize.Margin = new Padding(2, 0, 2, 0);
            labelPositionSize.Name = "labelPositionSize";
            labelPositionSize.Size = new Size(22, 18);
            labelPositionSize.TabIndex = 69;
            labelPositionSize.Text = "90";
            // 
            // labelMaxSLValue
            // 
            labelMaxSLValue.AutoSize = true;
            labelMaxSLValue.Font = new Font("Calibri", 11.25F, FontStyle.Bold);
            labelMaxSLValue.ForeColor = Color.Red;
            labelMaxSLValue.Location = new Point(271, 97);
            labelMaxSLValue.Margin = new Padding(2, 0, 2, 0);
            labelMaxSLValue.Name = "labelMaxSLValue";
            labelMaxSLValue.Size = new Size(29, 18);
            labelMaxSLValue.TabIndex = 68;
            labelMaxSLValue.Text = "900";
            // 
            // labelStaticPositionSize
            // 
            labelStaticPositionSize.AutoSize = true;
            labelStaticPositionSize.Location = new Point(14, 129);
            labelStaticPositionSize.Margin = new Padding(2, 0, 2, 0);
            labelStaticPositionSize.Name = "labelStaticPositionSize";
            labelStaticPositionSize.Size = new Size(259, 15);
            labelStaticPositionSize.TabIndex = 67;
            labelStaticPositionSize.Text = "Position Size    =  Max SL Value  /  Min SLPO    = ";
            // 
            // labelEquals2
            // 
            labelEquals2.AutoSize = true;
            labelEquals2.Location = new Point(256, 100);
            labelEquals2.Margin = new Padding(2, 0, 2, 0);
            labelEquals2.Name = "labelEquals2";
            labelEquals2.Size = new Size(15, 15);
            labelEquals2.TabIndex = 66;
            labelEquals2.Text = "=";
            // 
            // textBoxSLRatio
            // 
            textBoxSLRatio.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSLRatio.Location = new Point(202, 95);
            textBoxSLRatio.Margin = new Padding(2);
            textBoxSLRatio.Name = "textBoxSLRatio";
            textBoxSLRatio.Size = new Size(50, 25);
            textBoxSLRatio.TabIndex = 3;
            textBoxSLRatio.Text = "3.5";
            textBoxSLRatio.TextAlign = HorizontalAlignment.Right;
            textBoxSLRatio.TextChanged += textBoxSLRatio_TextChanged;
            // 
            // labelStaticMaxSLValue
            // 
            labelStaticMaxSLValue.AutoSize = true;
            labelStaticMaxSLValue.Location = new Point(14, 100);
            labelStaticMaxSLValue.Margin = new Padding(2, 0, 2, 0);
            labelStaticMaxSLValue.Name = "labelStaticMaxSLValue";
            labelStaticMaxSLValue.Size = new Size(186, 15);
            labelStaticMaxSLValue.TabIndex = 61;
            labelStaticMaxSLValue.Text = "Max SL Value  =  Trading Capital  /";
            // 
            // labelStaticTradingCapital
            // 
            labelStaticTradingCapital.AutoSize = true;
            labelStaticTradingCapital.Location = new Point(179, 32);
            labelStaticTradingCapital.Margin = new Padding(2, 0, 2, 0);
            labelStaticTradingCapital.Name = "labelStaticTradingCapital";
            labelStaticTradingCapital.Size = new Size(87, 15);
            labelStaticTradingCapital.TabIndex = 55;
            labelStaticTradingCapital.Text = "Trading Capital";
            // 
            // textBoxTradingCapital
            // 
            textBoxTradingCapital.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxTradingCapital.Location = new Point(271, 28);
            textBoxTradingCapital.Margin = new Padding(2);
            textBoxTradingCapital.Name = "textBoxTradingCapital";
            textBoxTradingCapital.Size = new Size(69, 25);
            textBoxTradingCapital.TabIndex = 1;
            textBoxTradingCapital.TextAlign = HorizontalAlignment.Right;
            textBoxTradingCapital.TextChanged += textBoxTradingCapital_TextChanged;
            // 
            // labelStaticMinSLPriceOffset
            // 
            labelStaticMinSLPriceOffset.AutoSize = true;
            labelStaticMinSLPriceOffset.Location = new Point(14, 64);
            labelStaticMinSLPriceOffset.Margin = new Padding(2, 0, 2, 0);
            labelStaticMinSLPriceOffset.Name = "labelStaticMinSLPriceOffset";
            labelStaticMinSLPriceOffset.Size = new Size(170, 15);
            labelStaticMinSLPriceOffset.TabIndex = 58;
            labelStaticMinSLPriceOffset.Text = "Min SL Price Offset (Min SLPO)";
            // 
            // textBoxMinSLPO
            // 
            textBoxMinSLPO.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            textBoxMinSLPO.Location = new Point(271, 59);
            textBoxMinSLPO.Margin = new Padding(2);
            textBoxMinSLPO.Name = "textBoxMinSLPO";
            textBoxMinSLPO.Size = new Size(69, 27);
            textBoxMinSLPO.TabIndex = 2;
            textBoxMinSLPO.Text = "5";
            textBoxMinSLPO.TextAlign = HorizontalAlignment.Right;
            textBoxMinSLPO.TextChanged += textBoxMinSLPO_TextChanged;
            // 
            // groupBoxTransferAndWithdraw
            // 
            groupBoxTransferAndWithdraw.Controls.Add(buttonFuturesPnl);
            groupBoxTransferAndWithdraw.Controls.Add(buttonMaxTransferAmount);
            groupBoxTransferAndWithdraw.Controls.Add(labelMarginRatio);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticMarginRatio);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxSpotAsset);
            groupBoxTransferAndWithdraw.Controls.Add(labelSpotBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticSpotBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticMarginBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelUnRealizedPNL);
            groupBoxTransferAndWithdraw.Controls.Add(labelBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelMarginBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticUnrealizedPNL);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticBalance);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxTransferAsset);
            groupBoxTransferAndWithdraw.Controls.Add(buttonTransfer);
            groupBoxTransferAndWithdraw.Controls.Add(textBoxTransferAmount);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticTransferAsset);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxTransferType);
            groupBoxTransferAndWithdraw.Controls.Add(labelTransferType);
            groupBoxTransferAndWithdraw.Location = new Point(6, 499);
            groupBoxTransferAndWithdraw.Name = "groupBoxTransferAndWithdraw";
            groupBoxTransferAndWithdraw.Size = new Size(350, 310);
            groupBoxTransferAndWithdraw.TabIndex = 49;
            groupBoxTransferAndWithdraw.TabStop = false;
            groupBoxTransferAndWithdraw.Text = "Transfer";
            // 
            // buttonFuturesPnl
            // 
            buttonFuturesPnl.Location = new Point(286, 138);
            buttonFuturesPnl.Name = "buttonFuturesPnl";
            buttonFuturesPnl.Size = new Size(54, 25);
            buttonFuturesPnl.TabIndex = 57;
            buttonFuturesPnl.Text = "PnL";
            buttonFuturesPnl.UseVisualStyleBackColor = true;
            buttonFuturesPnl.Click += buttonFuturesPnl_Click;
            // 
            // buttonMaxTransferAmount
            // 
            buttonMaxTransferAmount.Location = new Point(286, 58);
            buttonMaxTransferAmount.Name = "buttonMaxTransferAmount";
            buttonMaxTransferAmount.Size = new Size(54, 25);
            buttonMaxTransferAmount.TabIndex = 56;
            buttonMaxTransferAmount.Text = "Max";
            buttonMaxTransferAmount.UseVisualStyleBackColor = true;
            buttonMaxTransferAmount.Click += buttonMaxTransferAmount_Click;
            // 
            // labelMarginRatio
            // 
            labelMarginRatio.AutoSize = true;
            labelMarginRatio.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelMarginRatio.Location = new Point(166, 237);
            labelMarginRatio.Margin = new Padding(2, 0, 2, 0);
            labelMarginRatio.Name = "labelMarginRatio";
            labelMarginRatio.Size = new Size(17, 19);
            labelMarginRatio.TabIndex = 54;
            labelMarginRatio.Text = "0";
            // 
            // labelStaticMarginRatio
            // 
            labelStaticMarginRatio.AutoSize = true;
            labelStaticMarginRatio.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelStaticMarginRatio.Location = new Point(12, 237);
            labelStaticMarginRatio.Margin = new Padding(2, 0, 2, 0);
            labelStaticMarginRatio.Name = "labelStaticMarginRatio";
            labelStaticMarginRatio.Size = new Size(88, 17);
            labelStaticMarginRatio.TabIndex = 53;
            labelStaticMarginRatio.Text = "Margin Ratio";
            // 
            // comboBoxSpotAsset
            // 
            comboBoxSpotAsset.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxSpotAsset.FormattingEnabled = true;
            comboBoxSpotAsset.Items.AddRange(new object[] { "USDT", "USDC", "BNB", "ETH", "BTC", "TRX", "SOL", "POL" });
            comboBoxSpotAsset.Location = new Point(268, 274);
            comboBoxSpotAsset.Name = "comboBoxSpotAsset";
            comboBoxSpotAsset.Size = new Size(70, 23);
            comboBoxSpotAsset.TabIndex = 52;
            comboBoxSpotAsset.SelectedIndexChanged += comboBoxSpotAsset_SelectedIndexChanged;
            // 
            // labelSpotBalance
            // 
            labelSpotBalance.AutoSize = true;
            labelSpotBalance.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelSpotBalance.Location = new Point(166, 275);
            labelSpotBalance.Margin = new Padding(2, 0, 2, 0);
            labelSpotBalance.Name = "labelSpotBalance";
            labelSpotBalance.Size = new Size(0, 19);
            labelSpotBalance.TabIndex = 51;
            // 
            // labelStaticSpotBalance
            // 
            labelStaticSpotBalance.AutoSize = true;
            labelStaticSpotBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelStaticSpotBalance.Location = new Point(12, 275);
            labelStaticSpotBalance.Margin = new Padding(2, 0, 2, 0);
            labelStaticSpotBalance.Name = "labelStaticSpotBalance";
            labelStaticSpotBalance.Size = new Size(87, 17);
            labelStaticSpotBalance.TabIndex = 50;
            labelStaticSpotBalance.Text = "Spot Balance";
            // 
            // labelStaticMarginBalance
            // 
            labelStaticMarginBalance.AutoSize = true;
            labelStaticMarginBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelStaticMarginBalance.Location = new Point(12, 204);
            labelStaticMarginBalance.Margin = new Padding(2, 0, 2, 0);
            labelStaticMarginBalance.Name = "labelStaticMarginBalance";
            labelStaticMarginBalance.Size = new Size(103, 17);
            labelStaticMarginBalance.TabIndex = 49;
            labelStaticMarginBalance.Text = "Margin Balance";
            // 
            // labelUnRealizedPNL
            // 
            labelUnRealizedPNL.AutoSize = true;
            labelUnRealizedPNL.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelUnRealizedPNL.Location = new Point(166, 172);
            labelUnRealizedPNL.Margin = new Padding(2, 0, 2, 0);
            labelUnRealizedPNL.Name = "labelUnRealizedPNL";
            labelUnRealizedPNL.Size = new Size(0, 19);
            labelUnRealizedPNL.TabIndex = 48;
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelBalance.Location = new Point(166, 141);
            labelBalance.Margin = new Padding(2, 0, 2, 0);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(0, 19);
            labelBalance.TabIndex = 47;
            // 
            // labelMarginBalance
            // 
            labelMarginBalance.AutoSize = true;
            labelMarginBalance.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelMarginBalance.Location = new Point(166, 204);
            labelMarginBalance.Margin = new Padding(2, 0, 2, 0);
            labelMarginBalance.Name = "labelMarginBalance";
            labelMarginBalance.Size = new Size(0, 19);
            labelMarginBalance.TabIndex = 46;
            // 
            // labelStaticUnrealizedPNL
            // 
            labelStaticUnrealizedPNL.AutoSize = true;
            labelStaticUnrealizedPNL.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelStaticUnrealizedPNL.Location = new Point(12, 172);
            labelStaticUnrealizedPNL.Margin = new Padding(2, 0, 2, 0);
            labelStaticUnrealizedPNL.Name = "labelStaticUnrealizedPNL";
            labelStaticUnrealizedPNL.Size = new Size(100, 17);
            labelStaticUnrealizedPNL.TabIndex = 45;
            labelStaticUnrealizedPNL.Text = "Unrealized PnL";
            // 
            // labelStaticBalance
            // 
            labelStaticBalance.AutoSize = true;
            labelStaticBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelStaticBalance.Location = new Point(12, 141);
            labelStaticBalance.Margin = new Padding(2, 0, 2, 0);
            labelStaticBalance.Name = "labelStaticBalance";
            labelStaticBalance.Size = new Size(55, 17);
            labelStaticBalance.TabIndex = 44;
            labelStaticBalance.Text = "Balance";
            // 
            // comboBoxTransferAsset
            // 
            comboBoxTransferAsset.FormattingEnabled = true;
            comboBoxTransferAsset.Items.AddRange(new object[] { "USDT", "USDC", "BNB", "ETH", "BTC", "TRX", "SOL", "POL" });
            comboBoxTransferAsset.Location = new Point(214, 59);
            comboBoxTransferAsset.Name = "comboBoxTransferAsset";
            comboBoxTransferAsset.Size = new Size(68, 23);
            comboBoxTransferAsset.TabIndex = 2;
            // 
            // buttonTransfer
            // 
            buttonTransfer.Location = new Point(120, 87);
            buttonTransfer.Name = "buttonTransfer";
            buttonTransfer.Size = new Size(220, 35);
            buttonTransfer.TabIndex = 3;
            buttonTransfer.Text = "Transfer";
            buttonTransfer.UseVisualStyleBackColor = true;
            buttonTransfer.Click += buttonTransfer_Click;
            // 
            // textBoxTransferAmount
            // 
            textBoxTransferAmount.Font = new Font("Segoe UI", 9.75F);
            textBoxTransferAmount.Location = new Point(120, 57);
            textBoxTransferAmount.Margin = new Padding(2);
            textBoxTransferAmount.Name = "textBoxTransferAmount";
            textBoxTransferAmount.Size = new Size(89, 25);
            textBoxTransferAmount.TabIndex = 1;
            textBoxTransferAmount.TextAlign = HorizontalAlignment.Right;
            // 
            // labelStaticTransferAsset
            // 
            labelStaticTransferAsset.AutoSize = true;
            labelStaticTransferAsset.Location = new Point(14, 62);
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
            comboBoxTransferType.Items.AddRange(new object[] { "MAIN_UMFUTURE", "UMFUTURE_MAIN" });
            comboBoxTransferType.Location = new Point(120, 29);
            comboBoxTransferType.Name = "comboBoxTransferType";
            comboBoxTransferType.Size = new Size(220, 23);
            comboBoxTransferType.TabIndex = 0;
            // 
            // labelTransferType
            // 
            labelTransferType.AutoSize = true;
            labelTransferType.Location = new Point(13, 32);
            labelTransferType.Margin = new Padding(2, 0, 2, 0);
            labelTransferType.Name = "labelTransferType";
            labelTransferType.Size = new Size(77, 15);
            labelTransferType.TabIndex = 41;
            labelTransferType.Text = "Transfer Type";
            // 
            // FuturesPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBoxTransferAndWithdraw);
            Controls.Add(groupBoxPositionSize);
            Controls.Add(groupBoxOrder);
            Margin = new Padding(2);
            Name = "FuturesPanel";
            Size = new Size(365, 820);
            Load += FuturesPanel_Load;
            groupBoxOrder.ResumeLayout(false);
            groupBoxOrder.PerformLayout();
            groupBoxPositionSize.ResumeLayout(false);
            groupBoxPositionSize.PerformLayout();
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
        private Button buttonTPSLOrder;
        private RadioButton radioButtonStopLimit;
        private Button buttonClose;
        private ComboBox comboBoxLeverage;
        private RadioButton radioLimit;
        private Label labelNotionalCap;
        private RadioButton radioMarket;
        private Button buttonSetLeverage;
        private Label labelStaticPrice;
        private Label labelLeverage;
        private TextBox textBoxPrice;
        private Label labelSize;
        private TextBox textBoxSize;
        private TextBox textBoxTakeProfit;
        private TextBox textBoxStopLoss;
        private Button buttonLong;
        private Button buttonShort;
        private ComboBox comboBoxSymbol;
        private Button button25Percent;
        private Button button50Percent;
        private Button button75Percent;
        private Button button100Percent;
        private CheckBox checkBoxTakeProfit;
        private CheckBox checkBoxStopLoss;
        private Label labelTakeProfit;
        private Label labelStopLoss;
        private TextBox textBoxAmount;
        private CheckBox checkBoxUSDT;
        private GroupBox groupBoxPositionSize;
        private Label labelStaticTradingCapital;
        private TextBox textBoxTradingCapital;
        private Label labelStaticMinSLPriceOffset;
        private TextBox textBoxMinSLPO;
        private Label labelStaticMaxSLValue;
        private Label labelStaticPositionSize;
        private Label labelEquals2;
        private TextBox textBoxSLRatio;
        private GroupBox groupBoxTransferAndWithdraw;
        private ComboBox comboBoxTransferAsset;
        private Button buttonTransfer;
        private TextBox textBoxTransferAmount;
        private Label labelStaticTransferAsset;
        private ComboBox comboBoxTransferType;
        private Label labelTransferType;
        private Label labelPositionSize;
        private Label labelMaxSLValue;
        private ComboBox comboBoxTradingSize;
        private Label labelTradingSize;
        private Label labelMarginRatio;
        private Label labelStaticMarginRatio;
        private ComboBox comboBoxSpotAsset;
        private Label labelSpotBalance;
        private Label labelStaticSpotBalance;
        private Label labelStaticMarginBalance;
        private Label labelUnRealizedPNL;
        private Label labelBalance;
        private Label labelMarginBalance;
        private Label labelStaticUnrealizedPNL;
        private Label labelStaticBalance;
        private Button buttonMaxTransferAmount;
        private CheckBox checkBoxTPSLMarket;
        private Button buttonFuturesPnl;
    }
}
