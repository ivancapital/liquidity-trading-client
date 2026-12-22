namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    partial class IsolatedMarginPanel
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
            buttonMaxBuySize = new Button();
            comboBoxOrderType = new ComboBox();
            labelStaticOrderType = new Label();
            buttonSell = new Button();
            buttonBuy = new Button();
            buttonMaxSellSize = new Button();
            labelStaticPrice = new Label();
            textBoxPrice = new TextBox();
            labelSize = new Label();
            textBoxSize = new TextBox();
            groupBoxTransferAndWithdraw = new GroupBox();
            buttonMaxTransferAmount = new Button();
            comboBoxSpotAsset = new ComboBox();
            labelSpotBalance = new Label();
            labelStaticSpotBalance = new Label();
            comboBoxTransferAsset = new ComboBox();
            buttonTransfer = new Button();
            textBoxTransferAmount = new TextBox();
            labelStaticTransferAsset = new Label();
            comboBoxTransferType = new ComboBox();
            labelTransferType = new Label();
            groupSymbol = new GroupBox();
            labelQuoteFree = new Label();
            labelQuoteBorrowed = new Label();
            labelStaticQuoteFree = new Label();
            labelStaticQuoteBorrowed = new Label();
            labelBaseFree = new Label();
            labelBaseBorrowed = new Label();
            labelTotalQuoteAsset = new Label();
            labelTotalBaseAsset = new Label();
            labelMarginLevel = new Label();
            labelStaticMarginLevel = new Label();
            buttonRepayAll = new Button();
            buttonBorrowQuote = new Button();
            buttonBorrowBase = new Button();
            labelStaticBaseFree = new Label();
            labelStaticBaseBorrowed = new Label();
            labelStaticQuoteAsset = new Label();
            buttonEnableSymbol = new Button();
            comboBoxSymbol = new ComboBox();
            labelStaticBaseAsset = new Label();
            labelStaticSymbol = new Label();
            labelStaticLiquidatePrice = new Label();
            labelLiquidatePrice = new Label();
            groupBoxOrder.SuspendLayout();
            groupBoxTransferAndWithdraw.SuspendLayout();
            groupSymbol.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxOrder
            // 
            groupBoxOrder.Controls.Add(buttonMaxBuySize);
            groupBoxOrder.Controls.Add(comboBoxOrderType);
            groupBoxOrder.Controls.Add(labelStaticOrderType);
            groupBoxOrder.Controls.Add(buttonSell);
            groupBoxOrder.Controls.Add(buttonBuy);
            groupBoxOrder.Controls.Add(buttonMaxSellSize);
            groupBoxOrder.Controls.Add(labelStaticPrice);
            groupBoxOrder.Controls.Add(textBoxPrice);
            groupBoxOrder.Controls.Add(labelSize);
            groupBoxOrder.Controls.Add(textBoxSize);
            groupBoxOrder.Location = new Point(6, 293);
            groupBoxOrder.Name = "groupBoxOrder";
            groupBoxOrder.Size = new Size(350, 183);
            groupBoxOrder.TabIndex = 47;
            groupBoxOrder.TabStop = false;
            groupBoxOrder.Text = "Order";
            // 
            // buttonMaxBuySize
            // 
            buttonMaxBuySize.Location = new Point(267, 61);
            buttonMaxBuySize.Name = "buttonMaxBuySize";
            buttonMaxBuySize.Size = new Size(69, 25);
            buttonMaxBuySize.TabIndex = 74;
            buttonMaxBuySize.Text = "Max Buy";
            buttonMaxBuySize.UseVisualStyleBackColor = true;
            buttonMaxBuySize.Click += buttonMaxBuySize_Click;
            // 
            // comboBoxOrderType
            // 
            comboBoxOrderType.FormattingEnabled = true;
            comboBoxOrderType.Items.AddRange(new object[] { "MARKET", "LIMIT", "STOP" });
            comboBoxOrderType.Location = new Point(120, 31);
            comboBoxOrderType.Name = "comboBoxOrderType";
            comboBoxOrderType.Size = new Size(142, 23);
            comboBoxOrderType.TabIndex = 0;
            // 
            // labelStaticOrderType
            // 
            labelStaticOrderType.AutoSize = true;
            labelStaticOrderType.Location = new Point(14, 34);
            labelStaticOrderType.Margin = new Padding(2, 0, 2, 0);
            labelStaticOrderType.Name = "labelStaticOrderType";
            labelStaticOrderType.Size = new Size(65, 15);
            labelStaticOrderType.TabIndex = 73;
            labelStaticOrderType.Text = "Order Type";
            // 
            // buttonSell
            // 
            buttonSell.BackColor = Color.LightCoral;
            buttonSell.FlatAppearance.BorderSize = 0;
            buttonSell.FlatAppearance.MouseDownBackColor = Color.Brown;
            buttonSell.FlatAppearance.MouseOverBackColor = Color.LightSalmon;
            buttonSell.FlatStyle = FlatStyle.Flat;
            buttonSell.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonSell.ForeColor = Color.White;
            buttonSell.Location = new Point(174, 132);
            buttonSell.Margin = new Padding(2);
            buttonSell.Name = "buttonSell";
            buttonSell.Size = new Size(158, 34);
            buttonSell.TabIndex = 5;
            buttonSell.Text = "Sell";
            buttonSell.UseVisualStyleBackColor = false;
            buttonSell.Click += buttonSell_Click;
            // 
            // buttonBuy
            // 
            buttonBuy.BackColor = Color.LimeGreen;
            buttonBuy.FlatAppearance.BorderSize = 0;
            buttonBuy.FlatAppearance.MouseDownBackColor = Color.DarkOliveGreen;
            buttonBuy.FlatAppearance.MouseOverBackColor = Color.PaleGreen;
            buttonBuy.FlatStyle = FlatStyle.Flat;
            buttonBuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonBuy.ForeColor = Color.White;
            buttonBuy.Location = new Point(16, 132);
            buttonBuy.Margin = new Padding(2);
            buttonBuy.Name = "buttonBuy";
            buttonBuy.Size = new Size(158, 34);
            buttonBuy.TabIndex = 4;
            buttonBuy.Text = "Buy";
            buttonBuy.UseVisualStyleBackColor = false;
            buttonBuy.Click += buttonBuy_Click;
            // 
            // buttonMaxSellSize
            // 
            buttonMaxSellSize.Location = new Point(267, 90);
            buttonMaxSellSize.Name = "buttonMaxSellSize";
            buttonMaxSellSize.Size = new Size(69, 25);
            buttonMaxSellSize.TabIndex = 3;
            buttonMaxSellSize.Text = "Max Sell";
            buttonMaxSellSize.UseVisualStyleBackColor = true;
            buttonMaxSellSize.Click += buttonMaxSellSize_Click;
            // 
            // labelStaticPrice
            // 
            labelStaticPrice.AutoSize = true;
            labelStaticPrice.Location = new Point(14, 66);
            labelStaticPrice.Margin = new Padding(2, 0, 2, 0);
            labelStaticPrice.Name = "labelStaticPrice";
            labelStaticPrice.Size = new Size(33, 15);
            labelStaticPrice.TabIndex = 50;
            labelStaticPrice.Text = "Price";
            // 
            // textBoxPrice
            // 
            textBoxPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxPrice.Location = new Point(120, 59);
            textBoxPrice.Margin = new Padding(2);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(142, 25);
            textBoxPrice.TabIndex = 1;
            textBoxPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // labelSize
            // 
            labelSize.AutoSize = true;
            labelSize.Location = new Point(14, 96);
            labelSize.Margin = new Padding(2, 0, 2, 0);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(27, 15);
            labelSize.TabIndex = 54;
            labelSize.Text = "Size";
            // 
            // textBoxSize
            // 
            textBoxSize.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxSize.Location = new Point(120, 90);
            textBoxSize.Margin = new Padding(2);
            textBoxSize.Name = "textBoxSize";
            textBoxSize.Size = new Size(142, 25);
            textBoxSize.TabIndex = 2;
            textBoxSize.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBoxTransferAndWithdraw
            // 
            groupBoxTransferAndWithdraw.Controls.Add(buttonMaxTransferAmount);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxSpotAsset);
            groupBoxTransferAndWithdraw.Controls.Add(labelSpotBalance);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticSpotBalance);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxTransferAsset);
            groupBoxTransferAndWithdraw.Controls.Add(buttonTransfer);
            groupBoxTransferAndWithdraw.Controls.Add(textBoxTransferAmount);
            groupBoxTransferAndWithdraw.Controls.Add(labelStaticTransferAsset);
            groupBoxTransferAndWithdraw.Controls.Add(comboBoxTransferType);
            groupBoxTransferAndWithdraw.Controls.Add(labelTransferType);
            groupBoxTransferAndWithdraw.Location = new Point(6, 482);
            groupBoxTransferAndWithdraw.Name = "groupBoxTransferAndWithdraw";
            groupBoxTransferAndWithdraw.Size = new Size(350, 180);
            groupBoxTransferAndWithdraw.TabIndex = 49;
            groupBoxTransferAndWithdraw.TabStop = false;
            groupBoxTransferAndWithdraw.Text = "Transfer && Withdraw";
            // 
            // buttonMaxTransferAmount
            // 
            buttonMaxTransferAmount.Location = new Point(280, 59);
            buttonMaxTransferAmount.Name = "buttonMaxTransferAmount";
            buttonMaxTransferAmount.Size = new Size(54, 25);
            buttonMaxTransferAmount.TabIndex = 3;
            buttonMaxTransferAmount.Text = "Max";
            buttonMaxTransferAmount.UseVisualStyleBackColor = true;
            buttonMaxTransferAmount.Click += buttonMaxTransferAmount_Click;
            // 
            // comboBoxSpotAsset
            // 
            comboBoxSpotAsset.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxSpotAsset.FormattingEnabled = true;
            comboBoxSpotAsset.Items.AddRange(new object[] { "USDT", "USDC", "BNB", "ETH", "BTC", "TRX", "SOL", "POL" });
            comboBoxSpotAsset.Location = new Point(264, 138);
            comboBoxSpotAsset.Name = "comboBoxSpotAsset";
            comboBoxSpotAsset.Size = new Size(70, 23);
            comboBoxSpotAsset.TabIndex = 5;
            // 
            // labelSpotBalance
            // 
            labelSpotBalance.AutoSize = true;
            labelSpotBalance.Font = new Font("Calibri", 12F, FontStyle.Bold);
            labelSpotBalance.Location = new Point(125, 138);
            labelSpotBalance.Margin = new Padding(2, 0, 2, 0);
            labelSpotBalance.Name = "labelSpotBalance";
            labelSpotBalance.Size = new Size(0, 19);
            labelSpotBalance.TabIndex = 56;
            // 
            // labelStaticSpotBalance
            // 
            labelStaticSpotBalance.AutoSize = true;
            labelStaticSpotBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStaticSpotBalance.Location = new Point(14, 138);
            labelStaticSpotBalance.Margin = new Padding(2, 0, 2, 0);
            labelStaticSpotBalance.Name = "labelStaticSpotBalance";
            labelStaticSpotBalance.Size = new Size(87, 17);
            labelStaticSpotBalance.TabIndex = 55;
            labelStaticSpotBalance.Text = "Spot Balance";
            // 
            // comboBoxTransferAsset
            // 
            comboBoxTransferAsset.FormattingEnabled = true;
            comboBoxTransferAsset.Location = new Point(202, 59);
            comboBoxTransferAsset.Name = "comboBoxTransferAsset";
            comboBoxTransferAsset.Size = new Size(73, 23);
            comboBoxTransferAsset.TabIndex = 2;
            // 
            // buttonTransfer
            // 
            buttonTransfer.Location = new Point(120, 87);
            buttonTransfer.Name = "buttonTransfer";
            buttonTransfer.Size = new Size(216, 35);
            buttonTransfer.TabIndex = 4;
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
            textBoxTransferAmount.Size = new Size(77, 25);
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
            comboBoxTransferType.Items.AddRange(new object[] { "MAIN_MARGIN", "MARGIN_MAIN" });
            comboBoxTransferType.Location = new Point(120, 29);
            comboBoxTransferType.Name = "comboBoxTransferType";
            comboBoxTransferType.Size = new Size(215, 23);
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
            // groupSymbol
            // 
            groupSymbol.Controls.Add(labelLiquidatePrice);
            groupSymbol.Controls.Add(labelStaticLiquidatePrice);
            groupSymbol.Controls.Add(labelQuoteFree);
            groupSymbol.Controls.Add(labelQuoteBorrowed);
            groupSymbol.Controls.Add(labelStaticQuoteFree);
            groupSymbol.Controls.Add(labelStaticQuoteBorrowed);
            groupSymbol.Controls.Add(labelBaseFree);
            groupSymbol.Controls.Add(labelBaseBorrowed);
            groupSymbol.Controls.Add(labelTotalQuoteAsset);
            groupSymbol.Controls.Add(labelTotalBaseAsset);
            groupSymbol.Controls.Add(labelMarginLevel);
            groupSymbol.Controls.Add(labelStaticMarginLevel);
            groupSymbol.Controls.Add(buttonRepayAll);
            groupSymbol.Controls.Add(buttonBorrowQuote);
            groupSymbol.Controls.Add(buttonBorrowBase);
            groupSymbol.Controls.Add(labelStaticBaseFree);
            groupSymbol.Controls.Add(labelStaticBaseBorrowed);
            groupSymbol.Controls.Add(labelStaticQuoteAsset);
            groupSymbol.Controls.Add(buttonEnableSymbol);
            groupSymbol.Controls.Add(comboBoxSymbol);
            groupSymbol.Controls.Add(labelStaticBaseAsset);
            groupSymbol.Controls.Add(labelStaticSymbol);
            groupSymbol.Location = new Point(6, 11);
            groupSymbol.Name = "groupSymbol";
            groupSymbol.Size = new Size(350, 276);
            groupSymbol.TabIndex = 50;
            groupSymbol.TabStop = false;
            groupSymbol.Text = "Symbol";
            // 
            // labelQuoteFree
            // 
            labelQuoteFree.AutoSize = true;
            labelQuoteFree.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelQuoteFree.Location = new Point(262, 169);
            labelQuoteFree.Margin = new Padding(2, 0, 2, 0);
            labelQuoteFree.Name = "labelQuoteFree";
            labelQuoteFree.Size = new Size(28, 15);
            labelQuoteFree.TabIndex = 90;
            labelQuoteFree.Text = "999";
            // 
            // labelQuoteBorrowed
            // 
            labelQuoteBorrowed.AutoSize = true;
            labelQuoteBorrowed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelQuoteBorrowed.Location = new Point(127, 169);
            labelQuoteBorrowed.Margin = new Padding(2, 0, 2, 0);
            labelQuoteBorrowed.Name = "labelQuoteBorrowed";
            labelQuoteBorrowed.Size = new Size(28, 15);
            labelQuoteBorrowed.TabIndex = 89;
            labelQuoteBorrowed.Text = "999";
            // 
            // labelStaticQuoteFree
            // 
            labelStaticQuoteFree.AutoSize = true;
            labelStaticQuoteFree.Location = new Point(225, 169);
            labelStaticQuoteFree.Margin = new Padding(2, 0, 2, 0);
            labelStaticQuoteFree.Name = "labelStaticQuoteFree";
            labelStaticQuoteFree.Size = new Size(29, 15);
            labelStaticQuoteFree.TabIndex = 88;
            labelStaticQuoteFree.Text = "Free";
            // 
            // labelStaticQuoteBorrowed
            // 
            labelStaticQuoteBorrowed.AutoSize = true;
            labelStaticQuoteBorrowed.Location = new Point(14, 169);
            labelStaticQuoteBorrowed.Margin = new Padding(2, 0, 2, 0);
            labelStaticQuoteBorrowed.Name = "labelStaticQuoteBorrowed";
            labelStaticQuoteBorrowed.Size = new Size(58, 15);
            labelStaticQuoteBorrowed.TabIndex = 87;
            labelStaticQuoteBorrowed.Text = "Borrowed";
            // 
            // labelBaseFree
            // 
            labelBaseFree.AutoSize = true;
            labelBaseFree.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBaseFree.Location = new Point(262, 99);
            labelBaseFree.Margin = new Padding(2, 0, 2, 0);
            labelBaseFree.Name = "labelBaseFree";
            labelBaseFree.Size = new Size(28, 15);
            labelBaseFree.TabIndex = 86;
            labelBaseFree.Text = "999";
            // 
            // labelBaseBorrowed
            // 
            labelBaseBorrowed.AutoSize = true;
            labelBaseBorrowed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBaseBorrowed.Location = new Point(127, 99);
            labelBaseBorrowed.Margin = new Padding(2, 0, 2, 0);
            labelBaseBorrowed.Name = "labelBaseBorrowed";
            labelBaseBorrowed.Size = new Size(28, 15);
            labelBaseBorrowed.TabIndex = 85;
            labelBaseBorrowed.Text = "999";
            // 
            // labelTotalQuoteAsset
            // 
            labelTotalQuoteAsset.AutoSize = true;
            labelTotalQuoteAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalQuoteAsset.Location = new Point(127, 140);
            labelTotalQuoteAsset.Margin = new Padding(2, 0, 2, 0);
            labelTotalQuoteAsset.Name = "labelTotalQuoteAsset";
            labelTotalQuoteAsset.Size = new Size(28, 15);
            labelTotalQuoteAsset.TabIndex = 84;
            labelTotalQuoteAsset.Text = "999";
            // 
            // labelTotalBaseAsset
            // 
            labelTotalBaseAsset.AutoSize = true;
            labelTotalBaseAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalBaseAsset.Location = new Point(127, 69);
            labelTotalBaseAsset.Margin = new Padding(2, 0, 2, 0);
            labelTotalBaseAsset.Name = "labelTotalBaseAsset";
            labelTotalBaseAsset.Size = new Size(28, 15);
            labelTotalBaseAsset.TabIndex = 83;
            labelTotalBaseAsset.Text = "999";
            // 
            // labelMarginLevel
            // 
            labelMarginLevel.AutoSize = true;
            labelMarginLevel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMarginLevel.Location = new Point(127, 211);
            labelMarginLevel.Margin = new Padding(2, 0, 2, 0);
            labelMarginLevel.Name = "labelMarginLevel";
            labelMarginLevel.Size = new Size(28, 15);
            labelMarginLevel.TabIndex = 82;
            labelMarginLevel.Text = "999";
            // 
            // labelStaticMarginLevel
            // 
            labelStaticMarginLevel.AutoSize = true;
            labelStaticMarginLevel.Location = new Point(13, 211);
            labelStaticMarginLevel.Margin = new Padding(2, 0, 2, 0);
            labelStaticMarginLevel.Name = "labelStaticMarginLevel";
            labelStaticMarginLevel.Size = new Size(75, 15);
            labelStaticMarginLevel.TabIndex = 81;
            labelStaticMarginLevel.Text = "Margin Level";
            // 
            // buttonRepayAll
            // 
            buttonRepayAll.Location = new Point(262, 203);
            buttonRepayAll.Name = "buttonRepayAll";
            buttonRepayAll.Size = new Size(73, 25);
            buttonRepayAll.TabIndex = 4;
            buttonRepayAll.Text = "Repay All";
            buttonRepayAll.UseVisualStyleBackColor = true;
            buttonRepayAll.Click += buttonRepayAll_Click;
            // 
            // buttonBorrowQuote
            // 
            buttonBorrowQuote.Location = new Point(262, 135);
            buttonBorrowQuote.Name = "buttonBorrowQuote";
            buttonBorrowQuote.Size = new Size(73, 25);
            buttonBorrowQuote.TabIndex = 3;
            buttonBorrowQuote.Text = "Borrow";
            buttonBorrowQuote.UseVisualStyleBackColor = true;
            buttonBorrowQuote.Click += buttonBorrowQuote_Click;
            // 
            // buttonBorrowBase
            // 
            buttonBorrowBase.Location = new Point(262, 64);
            buttonBorrowBase.Name = "buttonBorrowBase";
            buttonBorrowBase.Size = new Size(73, 25);
            buttonBorrowBase.TabIndex = 2;
            buttonBorrowBase.Text = "Borrow";
            buttonBorrowBase.UseVisualStyleBackColor = true;
            buttonBorrowBase.Click += buttonBorrowBase_Click;
            // 
            // labelStaticBaseFree
            // 
            labelStaticBaseFree.AutoSize = true;
            labelStaticBaseFree.Location = new Point(225, 99);
            labelStaticBaseFree.Margin = new Padding(2, 0, 2, 0);
            labelStaticBaseFree.Name = "labelStaticBaseFree";
            labelStaticBaseFree.Size = new Size(29, 15);
            labelStaticBaseFree.TabIndex = 77;
            labelStaticBaseFree.Text = "Free";
            // 
            // labelStaticBaseBorrowed
            // 
            labelStaticBaseBorrowed.AutoSize = true;
            labelStaticBaseBorrowed.Location = new Point(14, 99);
            labelStaticBaseBorrowed.Margin = new Padding(2, 0, 2, 0);
            labelStaticBaseBorrowed.Name = "labelStaticBaseBorrowed";
            labelStaticBaseBorrowed.Size = new Size(58, 15);
            labelStaticBaseBorrowed.TabIndex = 76;
            labelStaticBaseBorrowed.Text = "Borrowed";
            // 
            // labelStaticQuoteAsset
            // 
            labelStaticQuoteAsset.AutoSize = true;
            labelStaticQuoteAsset.Location = new Point(13, 140);
            labelStaticQuoteAsset.Margin = new Padding(2, 0, 2, 0);
            labelStaticQuoteAsset.Name = "labelStaticQuoteAsset";
            labelStaticQuoteAsset.Size = new Size(64, 15);
            labelStaticQuoteAsset.TabIndex = 72;
            labelStaticQuoteAsset.Text = "Total USDT";
            // 
            // buttonEnableSymbol
            // 
            buttonEnableSymbol.Location = new Point(262, 27);
            buttonEnableSymbol.Name = "buttonEnableSymbol";
            buttonEnableSymbol.Size = new Size(73, 25);
            buttonEnableSymbol.TabIndex = 1;
            buttonEnableSymbol.Text = "Enable";
            buttonEnableSymbol.UseVisualStyleBackColor = true;
            buttonEnableSymbol.Click += buttonEnableSymbol_Click;
            // 
            // comboBoxSymbol
            // 
            comboBoxSymbol.FormattingEnabled = true;
            comboBoxSymbol.Location = new Point(127, 28);
            comboBoxSymbol.Name = "comboBoxSymbol";
            comboBoxSymbol.Size = new Size(127, 23);
            comboBoxSymbol.TabIndex = 0;
            comboBoxSymbol.SelectedIndexChanged += comboBoxSymbol_SelectedIndexChanged;
            // 
            // labelStaticBaseAsset
            // 
            labelStaticBaseAsset.AutoSize = true;
            labelStaticBaseAsset.Location = new Point(13, 69);
            labelStaticBaseAsset.Margin = new Padding(2, 0, 2, 0);
            labelStaticBaseAsset.Name = "labelStaticBaseAsset";
            labelStaticBaseAsset.Size = new Size(57, 15);
            labelStaticBaseAsset.TabIndex = 43;
            labelStaticBaseAsset.Text = "Total SOL";
            // 
            // labelStaticSymbol
            // 
            labelStaticSymbol.AutoSize = true;
            labelStaticSymbol.Location = new Point(13, 32);
            labelStaticSymbol.Margin = new Padding(2, 0, 2, 0);
            labelStaticSymbol.Name = "labelStaticSymbol";
            labelStaticSymbol.Size = new Size(47, 15);
            labelStaticSymbol.TabIndex = 41;
            labelStaticSymbol.Text = "Symbol";
            // 
            // labelStaticLiquidatePrice
            // 
            labelStaticLiquidatePrice.AutoSize = true;
            labelStaticLiquidatePrice.Location = new Point(13, 241);
            labelStaticLiquidatePrice.Margin = new Padding(2, 0, 2, 0);
            labelStaticLiquidatePrice.Name = "labelStaticLiquidatePrice";
            labelStaticLiquidatePrice.Size = new Size(85, 15);
            labelStaticLiquidatePrice.TabIndex = 91;
            labelStaticLiquidatePrice.Text = "Liquidate Price";
            // 
            // labelLiquidatePrice
            // 
            labelLiquidatePrice.AutoSize = true;
            labelLiquidatePrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLiquidatePrice.Location = new Point(127, 241);
            labelLiquidatePrice.Margin = new Padding(2, 0, 2, 0);
            labelLiquidatePrice.Name = "labelLiquidatePrice";
            labelLiquidatePrice.Size = new Size(28, 15);
            labelLiquidatePrice.TabIndex = 92;
            labelLiquidatePrice.Text = "999";
            // 
            // IsolatedMarginPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupSymbol);
            Controls.Add(groupBoxTransferAndWithdraw);
            Controls.Add(groupBoxOrder);
            Margin = new Padding(2);
            Name = "IsolatedMarginPanel";
            Size = new Size(365, 670);
            Load += OrderPanel_Load;
            groupBoxOrder.ResumeLayout(false);
            groupBoxOrder.PerformLayout();
            groupBoxTransferAndWithdraw.ResumeLayout(false);
            groupBoxTransferAndWithdraw.PerformLayout();
            groupSymbol.ResumeLayout(false);
            groupSymbol.PerformLayout();
            ResumeLayout(false);
        }

        private void RadioButtonStopLimit_CheckedChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private GroupBox groupBoxOrder;
        private Label labelStaticPrice;
        private TextBox textBoxPrice;
        private Label labelSize;
        private TextBox textBoxSize;
        private ComboBox comboBoxSymbol;
        private GroupBox groupBoxTransferAndWithdraw;
        private ComboBox comboBoxTransferAsset;
        private Button buttonTransfer;
        private TextBox textBoxTransferAmount;
        private Label labelStaticTransferAsset;
        private ComboBox comboBoxTransferType;
        private Label labelTransferType;
        private Button buttonMaxSellSize;
        private GroupBox groupSymbol;
        private Label labelStaticBaseAsset;
        private Label labelStaticSymbol;
        private Button buttonEnableSymbol;
        private Label labelStaticQuoteAsset;
        private Label labelStaticBaseBorrowed;
        private Button buttonSell;
        private Button buttonBuy;
        private Label labelStaticBaseFree;
        private Button buttonBorrowQuote;
        private Button buttonBorrowBase;
        private Button buttonRepayAll;
        private ComboBox comboBoxOrderType;
        private Label labelStaticOrderType;
        private ComboBox comboBoxSpotAsset;
        private Label labelSpotBalance;
        private Label labelStaticSpotBalance;
        private Label labelMarginLevel;
        private Label labelStaticMarginLevel;
        private Label labelTotalQuoteAsset;
        private Label labelTotalBaseAsset;
        private Button buttonMaxTransferAmount;
        private Label labelBaseBorrowed;
        private Label labelQuoteFree;
        private Label labelQuoteBorrowed;
        private Label labelStaticQuoteFree;
        private Label labelStaticQuoteBorrowed;
        private Label labelBaseFree;
        private Button buttonMaxBuySize;
        private Label labelLiquidatePrice;
        private Label labelStaticLiquidatePrice;
    }
}
