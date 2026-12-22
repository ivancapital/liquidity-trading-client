namespace LiquidityTradingClient.Containers.Main.ManualTrade
{
    partial class TradePane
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
            components = new System.ComponentModel.Container();
            panelRight = new Panel();
            tabControlTrade = new TabControl();
            tabPageFutures = new TabPage();
            futuresPanel = new FuturesPanel();
            tabPageSpot = new TabPage();
            spotPanel = new SpotPanel();
            tabPageIsolatedMargin = new TabPage();
            isolatedMarginPanel = new IsolatedMarginPanel();
            panelLeft = new Panel();
            panelTradeHistory = new Panel();
            panelTradeHistoryTop = new Panel();
            labelStaticFamily = new Label();
            buttonTradeHistoryRefresh = new Button();
            labelTradeHistory = new Label();
            panelOpenOrder = new Panel();
            listViewOpenOrder = new ListView();
            columnOpenOrderId = new ColumnHeader();
            columnOpenOrderSymbol = new ColumnHeader();
            columnOpenOrderType = new ColumnHeader();
            columnOpenOrderSide = new ColumnHeader();
            columnOpenOrderPrice = new ColumnHeader();
            columnOpenOrderSize = new ColumnHeader();
            columnOpenOrderFilled = new ColumnHeader();
            columnOpenOrderTriggerConditions = new ColumnHeader();
            panelOpenOrderTop = new Panel();
            labelLoss = new Label();
            labelImpatience = new Label();
            labelProfit = new Label();
            labelPatience = new Label();
            buttonDeleteAll = new Button();
            buttonOpenOrderRefresh = new Button();
            buttonOpenOrderDelete = new Button();
            labelStaticOpenOrder = new Label();
            panelPosition = new Panel();
            listViewPosition = new ListView();
            columnPositionId = new ColumnHeader();
            columnPositionSymbol = new ColumnHeader();
            columnPositionSize = new ColumnHeader();
            columnPositionEntryPrice = new ColumnHeader();
            columnPositionMarketPrice = new ColumnHeader();
            columnPositionLiqPrice = new ColumnHeader();
            columnAmount = new ColumnHeader();
            columnPositionPnL = new ColumnHeader();
            columnScript = new ColumnHeader();
            panelPositionTop = new Panel();
            labelStaticTradingGuide = new Label();
            buttonEnableRequest = new Button();
            buttonPositionRefresh = new Button();
            labelStaticPosition = new Label();
            timerTrade = new System.Windows.Forms.Timer(components);
            panelTradeHistoryBottom = new Panel();
            labelTradeHistorySum = new Label();
            listViewTradeHistory = new ListView();
            columnTradeId = new ColumnHeader();
            columnTradeSymbol = new ColumnHeader();
            columnTradeSide = new ColumnHeader();
            columnTradePrice = new ColumnHeader();
            columnTradeSize = new ColumnHeader();
            columnTradeProfit = new ColumnHeader();
            columnTradeCommission = new ColumnHeader();
            columnTradeTime = new ColumnHeader();
            panelRight.SuspendLayout();
            tabControlTrade.SuspendLayout();
            tabPageFutures.SuspendLayout();
            tabPageSpot.SuspendLayout();
            tabPageIsolatedMargin.SuspendLayout();
            panelLeft.SuspendLayout();
            panelTradeHistory.SuspendLayout();
            panelTradeHistoryTop.SuspendLayout();
            panelOpenOrder.SuspendLayout();
            panelOpenOrderTop.SuspendLayout();
            panelPosition.SuspendLayout();
            panelPositionTop.SuspendLayout();
            panelTradeHistoryBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelRight
            // 
            panelRight.Controls.Add(tabControlTrade);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(692, 0);
            panelRight.Margin = new Padding(2);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(7, 0, 7, 0);
            panelRight.Size = new Size(384, 1000);
            panelRight.TabIndex = 1;
            // 
            // tabControlTrade
            // 
            tabControlTrade.Controls.Add(tabPageFutures);
            tabControlTrade.Controls.Add(tabPageSpot);
            tabControlTrade.Controls.Add(tabPageIsolatedMargin);
            tabControlTrade.Dock = DockStyle.Fill;
            tabControlTrade.Location = new Point(7, 0);
            tabControlTrade.Name = "tabControlTrade";
            tabControlTrade.SelectedIndex = 0;
            tabControlTrade.Size = new Size(370, 1000);
            tabControlTrade.TabIndex = 8;
            tabControlTrade.SelectedIndexChanged += tabControlTrade_SelectedIndexChanged;
            // 
            // tabPageFutures
            // 
            tabPageFutures.Controls.Add(futuresPanel);
            tabPageFutures.Location = new Point(4, 24);
            tabPageFutures.Name = "tabPageFutures";
            tabPageFutures.Padding = new Padding(3);
            tabPageFutures.Size = new Size(362, 972);
            tabPageFutures.TabIndex = 0;
            tabPageFutures.Text = "Futures";
            tabPageFutures.UseVisualStyleBackColor = true;
            // 
            // futuresPanel
            // 
            futuresPanel.Dock = DockStyle.Top;
            futuresPanel.Location = new Point(3, 3);
            futuresPanel.Margin = new Padding(1);
            futuresPanel.Name = "futuresPanel";
            futuresPanel.Size = new Size(356, 820);
            futuresPanel.TabIndex = 5;
            // 
            // tabPageSpot
            // 
            tabPageSpot.Controls.Add(spotPanel);
            tabPageSpot.Location = new Point(4, 24);
            tabPageSpot.Name = "tabPageSpot";
            tabPageSpot.Padding = new Padding(3);
            tabPageSpot.Size = new Size(192, 72);
            tabPageSpot.TabIndex = 1;
            tabPageSpot.Text = "Spot";
            tabPageSpot.UseVisualStyleBackColor = true;
            // 
            // spotPanel
            // 
            spotPanel.Dock = DockStyle.Fill;
            spotPanel.Location = new Point(3, 3);
            spotPanel.Margin = new Padding(2);
            spotPanel.Name = "spotPanel";
            spotPanel.Size = new Size(186, 66);
            spotPanel.TabIndex = 0;
            // 
            // tabPageIsolatedMargin
            // 
            tabPageIsolatedMargin.Controls.Add(isolatedMarginPanel);
            tabPageIsolatedMargin.Location = new Point(4, 24);
            tabPageIsolatedMargin.Name = "tabPageIsolatedMargin";
            tabPageIsolatedMargin.Size = new Size(192, 72);
            tabPageIsolatedMargin.TabIndex = 3;
            tabPageIsolatedMargin.Text = "Isolated Margin";
            tabPageIsolatedMargin.UseVisualStyleBackColor = true;
            // 
            // isolatedMarginPanel
            // 
            isolatedMarginPanel.Dock = DockStyle.Fill;
            isolatedMarginPanel.Location = new Point(0, 0);
            isolatedMarginPanel.Margin = new Padding(2);
            isolatedMarginPanel.Name = "isolatedMarginPanel";
            isolatedMarginPanel.Size = new Size(192, 72);
            isolatedMarginPanel.TabIndex = 0;
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(panelTradeHistory);
            panelLeft.Controls.Add(panelOpenOrder);
            panelLeft.Controls.Add(panelPosition);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(2);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(692, 1000);
            panelLeft.TabIndex = 2;
            // 
            // panelTradeHistory
            // 
            panelTradeHistory.Controls.Add(listViewTradeHistory);
            panelTradeHistory.Controls.Add(panelTradeHistoryBottom);
            panelTradeHistory.Controls.Add(panelTradeHistoryTop);
            panelTradeHistory.Dock = DockStyle.Fill;
            panelTradeHistory.Location = new Point(0, 540);
            panelTradeHistory.Margin = new Padding(2);
            panelTradeHistory.Name = "panelTradeHistory";
            panelTradeHistory.Size = new Size(692, 460);
            panelTradeHistory.TabIndex = 5;
            // 
            // panelTradeHistoryTop
            // 
            panelTradeHistoryTop.Controls.Add(labelStaticFamily);
            panelTradeHistoryTop.Controls.Add(buttonTradeHistoryRefresh);
            panelTradeHistoryTop.Controls.Add(labelTradeHistory);
            panelTradeHistoryTop.Dock = DockStyle.Top;
            panelTradeHistoryTop.Location = new Point(0, 0);
            panelTradeHistoryTop.Margin = new Padding(2);
            panelTradeHistoryTop.Name = "panelTradeHistoryTop";
            panelTradeHistoryTop.Size = new Size(692, 36);
            panelTradeHistoryTop.TabIndex = 3;
            // 
            // labelStaticFamily
            // 
            labelStaticFamily.AutoSize = true;
            labelStaticFamily.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStaticFamily.ForeColor = Color.Tomato;
            labelStaticFamily.Location = new Point(168, 8);
            labelStaticFamily.Margin = new Padding(2, 0, 2, 0);
            labelStaticFamily.Name = "labelStaticFamily";
            labelStaticFamily.Size = new Size(257, 21);
            labelStaticFamily.TabIndex = 6;
            labelStaticFamily.Text = "Stay Calm. Trade Safe. No Greed.";
            // 
            // buttonTradeHistoryRefresh
            // 
            buttonTradeHistoryRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonTradeHistoryRefresh.Location = new Point(603, 4);
            buttonTradeHistoryRefresh.Margin = new Padding(2);
            buttonTradeHistoryRefresh.Name = "buttonTradeHistoryRefresh";
            buttonTradeHistoryRefresh.Size = new Size(84, 27);
            buttonTradeHistoryRefresh.TabIndex = 4;
            buttonTradeHistoryRefresh.Text = "Refresh";
            buttonTradeHistoryRefresh.UseVisualStyleBackColor = true;
            buttonTradeHistoryRefresh.Click += buttonTradeHistoryRefresh_Click;
            // 
            // labelTradeHistory
            // 
            labelTradeHistory.AutoSize = true;
            labelTradeHistory.Location = new Point(2, 13);
            labelTradeHistory.Margin = new Padding(2, 0, 2, 0);
            labelTradeHistory.Name = "labelTradeHistory";
            labelTradeHistory.Size = new Size(77, 15);
            labelTradeHistory.TabIndex = 3;
            labelTradeHistory.Text = "Trade History";
            // 
            // panelOpenOrder
            // 
            panelOpenOrder.Controls.Add(listViewOpenOrder);
            panelOpenOrder.Controls.Add(panelOpenOrderTop);
            panelOpenOrder.Dock = DockStyle.Top;
            panelOpenOrder.Location = new Point(0, 293);
            panelOpenOrder.Margin = new Padding(2);
            panelOpenOrder.Name = "panelOpenOrder";
            panelOpenOrder.Size = new Size(692, 247);
            panelOpenOrder.TabIndex = 4;
            // 
            // listViewOpenOrder
            // 
            listViewOpenOrder.BackColor = Color.White;
            listViewOpenOrder.Columns.AddRange(new ColumnHeader[] { columnOpenOrderId, columnOpenOrderSymbol, columnOpenOrderType, columnOpenOrderSide, columnOpenOrderPrice, columnOpenOrderSize, columnOpenOrderFilled, columnOpenOrderTriggerConditions });
            listViewOpenOrder.Dock = DockStyle.Fill;
            listViewOpenOrder.ForeColor = Color.Black;
            listViewOpenOrder.FullRowSelect = true;
            listViewOpenOrder.Location = new Point(0, 36);
            listViewOpenOrder.Margin = new Padding(4);
            listViewOpenOrder.Name = "listViewOpenOrder";
            listViewOpenOrder.Size = new Size(692, 211);
            listViewOpenOrder.TabIndex = 0;
            listViewOpenOrder.UseCompatibleStateImageBehavior = false;
            listViewOpenOrder.View = View.Details;
            listViewOpenOrder.ColumnClick += listViewOpenOrder_ColumnClick;
            listViewOpenOrder.DoubleClick += listViewOpenOrder_DoubleClick;
            listViewOpenOrder.MouseUp += listViewOpenOrder_MouseUp;
            // 
            // columnOpenOrderId
            // 
            columnOpenOrderId.Text = "Id";
            columnOpenOrderId.Width = 0;
            // 
            // columnOpenOrderSymbol
            // 
            columnOpenOrderSymbol.Text = "Symbol";
            columnOpenOrderSymbol.Width = 120;
            // 
            // columnOpenOrderType
            // 
            columnOpenOrderType.Text = "Type";
            columnOpenOrderType.Width = 150;
            // 
            // columnOpenOrderSide
            // 
            columnOpenOrderSide.Text = "Side";
            columnOpenOrderSide.Width = 120;
            // 
            // columnOpenOrderPrice
            // 
            columnOpenOrderPrice.Text = "Price";
            columnOpenOrderPrice.TextAlign = HorizontalAlignment.Right;
            columnOpenOrderPrice.Width = 120;
            // 
            // columnOpenOrderSize
            // 
            columnOpenOrderSize.Text = "Size";
            columnOpenOrderSize.TextAlign = HorizontalAlignment.Right;
            columnOpenOrderSize.Width = 120;
            // 
            // columnOpenOrderFilled
            // 
            columnOpenOrderFilled.Text = "Filled";
            columnOpenOrderFilled.TextAlign = HorizontalAlignment.Right;
            columnOpenOrderFilled.Width = 120;
            // 
            // columnOpenOrderTriggerConditions
            // 
            columnOpenOrderTriggerConditions.Text = "Trigger Conditions";
            columnOpenOrderTriggerConditions.Width = 160;
            // 
            // panelOpenOrderTop
            // 
            panelOpenOrderTop.Controls.Add(labelLoss);
            panelOpenOrderTop.Controls.Add(labelImpatience);
            panelOpenOrderTop.Controls.Add(labelProfit);
            panelOpenOrderTop.Controls.Add(labelPatience);
            panelOpenOrderTop.Controls.Add(buttonDeleteAll);
            panelOpenOrderTop.Controls.Add(buttonOpenOrderRefresh);
            panelOpenOrderTop.Controls.Add(buttonOpenOrderDelete);
            panelOpenOrderTop.Controls.Add(labelStaticOpenOrder);
            panelOpenOrderTop.Dock = DockStyle.Top;
            panelOpenOrderTop.Location = new Point(0, 0);
            panelOpenOrderTop.Margin = new Padding(2);
            panelOpenOrderTop.Name = "panelOpenOrderTop";
            panelOpenOrderTop.Size = new Size(692, 36);
            panelOpenOrderTop.TabIndex = 3;
            // 
            // labelLoss
            // 
            labelLoss.AutoSize = true;
            labelLoss.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLoss.ForeColor = Color.Red;
            labelLoss.Location = new Point(382, 8);
            labelLoss.Margin = new Padding(2, 0, 2, 0);
            labelLoss.Name = "labelLoss";
            labelLoss.Size = new Size(42, 21);
            labelLoss.TabIndex = 8;
            labelLoss.Text = "Loss";
            // 
            // labelImpatience
            // 
            labelImpatience.AutoSize = true;
            labelImpatience.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelImpatience.ForeColor = Color.Black;
            labelImpatience.Location = new Point(274, 8);
            labelImpatience.Margin = new Padding(2, 0, 2, 0);
            labelImpatience.Name = "labelImpatience";
            labelImpatience.Size = new Size(115, 21);
            labelImpatience.TabIndex = 7;
            labelImpatience.Text = "Impatience = ";
            // 
            // labelProfit
            // 
            labelProfit.AutoSize = true;
            labelProfit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProfit.ForeColor = Color.Green;
            labelProfit.Location = new Point(201, 8);
            labelProfit.Margin = new Padding(2, 0, 2, 0);
            labelProfit.Name = "labelProfit";
            labelProfit.Size = new Size(53, 21);
            labelProfit.TabIndex = 6;
            labelProfit.Text = "Profit";
            // 
            // labelPatience
            // 
            labelPatience.AutoSize = true;
            labelPatience.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPatience.ForeColor = Color.Black;
            labelPatience.Location = new Point(111, 8);
            labelPatience.Margin = new Padding(2, 0, 2, 0);
            labelPatience.Name = "labelPatience";
            labelPatience.Size = new Size(95, 21);
            labelPatience.TabIndex = 5;
            labelPatience.Text = "Patience = ";
            // 
            // buttonDeleteAll
            // 
            buttonDeleteAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteAll.Location = new Point(516, 4);
            buttonDeleteAll.Margin = new Padding(2);
            buttonDeleteAll.Name = "buttonDeleteAll";
            buttonDeleteAll.Size = new Size(84, 27);
            buttonDeleteAll.TabIndex = 4;
            buttonDeleteAll.Text = "DeleteAll";
            buttonDeleteAll.UseVisualStyleBackColor = true;
            buttonDeleteAll.Click += buttonDeleteAll_Click;
            // 
            // buttonOpenOrderRefresh
            // 
            buttonOpenOrderRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenOrderRefresh.Location = new Point(428, 4);
            buttonOpenOrderRefresh.Margin = new Padding(2);
            buttonOpenOrderRefresh.Name = "buttonOpenOrderRefresh";
            buttonOpenOrderRefresh.Size = new Size(84, 27);
            buttonOpenOrderRefresh.TabIndex = 0;
            buttonOpenOrderRefresh.Text = "Refresh";
            buttonOpenOrderRefresh.UseVisualStyleBackColor = true;
            buttonOpenOrderRefresh.Click += buttonOpenOrderRefresh_Click;
            // 
            // buttonOpenOrderDelete
            // 
            buttonOpenOrderDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenOrderDelete.Location = new Point(604, 4);
            buttonOpenOrderDelete.Margin = new Padding(2);
            buttonOpenOrderDelete.Name = "buttonOpenOrderDelete";
            buttonOpenOrderDelete.Size = new Size(84, 27);
            buttonOpenOrderDelete.TabIndex = 1;
            buttonOpenOrderDelete.Text = "Delete";
            buttonOpenOrderDelete.UseVisualStyleBackColor = true;
            buttonOpenOrderDelete.Click += buttonOpenOrderDelete_Click;
            // 
            // labelStaticOpenOrder
            // 
            labelStaticOpenOrder.AutoSize = true;
            labelStaticOpenOrder.Location = new Point(2, 13);
            labelStaticOpenOrder.Margin = new Padding(2, 0, 2, 0);
            labelStaticOpenOrder.Name = "labelStaticOpenOrder";
            labelStaticOpenOrder.Size = new Size(74, 15);
            labelStaticOpenOrder.TabIndex = 3;
            labelStaticOpenOrder.Text = "Open Orders";
            // 
            // panelPosition
            // 
            panelPosition.Controls.Add(listViewPosition);
            panelPosition.Controls.Add(panelPositionTop);
            panelPosition.Dock = DockStyle.Top;
            panelPosition.Location = new Point(0, 0);
            panelPosition.Margin = new Padding(2);
            panelPosition.Name = "panelPosition";
            panelPosition.Size = new Size(692, 293);
            panelPosition.TabIndex = 3;
            // 
            // listViewPosition
            // 
            listViewPosition.BackColor = Color.White;
            listViewPosition.Columns.AddRange(new ColumnHeader[] { columnPositionId, columnPositionSymbol, columnPositionSize, columnPositionEntryPrice, columnPositionMarketPrice, columnPositionLiqPrice, columnAmount, columnPositionPnL, columnScript });
            listViewPosition.Dock = DockStyle.Fill;
            listViewPosition.ForeColor = Color.Black;
            listViewPosition.FullRowSelect = true;
            listViewPosition.Location = new Point(0, 36);
            listViewPosition.Margin = new Padding(4);
            listViewPosition.MultiSelect = false;
            listViewPosition.Name = "listViewPosition";
            listViewPosition.Size = new Size(692, 257);
            listViewPosition.TabIndex = 0;
            listViewPosition.UseCompatibleStateImageBehavior = false;
            listViewPosition.View = View.Details;
            listViewPosition.ColumnClick += listViewPosition_ColumnClick;
            listViewPosition.DoubleClick += listViewPosition_DoubleClick;
            listViewPosition.MouseUp += listViewPosition_MouseUp;
            // 
            // columnPositionId
            // 
            columnPositionId.Text = "Id";
            columnPositionId.Width = 0;
            // 
            // columnPositionSymbol
            // 
            columnPositionSymbol.Text = "Symbol";
            columnPositionSymbol.Width = 100;
            // 
            // columnPositionSize
            // 
            columnPositionSize.Text = "Size";
            columnPositionSize.TextAlign = HorizontalAlignment.Right;
            columnPositionSize.Width = 120;
            // 
            // columnPositionEntryPrice
            // 
            columnPositionEntryPrice.Text = "Entry Price";
            columnPositionEntryPrice.TextAlign = HorizontalAlignment.Right;
            columnPositionEntryPrice.Width = 120;
            // 
            // columnPositionMarketPrice
            // 
            columnPositionMarketPrice.Text = "Market Price";
            columnPositionMarketPrice.TextAlign = HorizontalAlignment.Right;
            columnPositionMarketPrice.Width = 120;
            // 
            // columnPositionLiqPrice
            // 
            columnPositionLiqPrice.Text = "Liq. Price";
            columnPositionLiqPrice.TextAlign = HorizontalAlignment.Right;
            columnPositionLiqPrice.Width = 120;
            // 
            // columnAmount
            // 
            columnAmount.Text = "Amount";
            columnAmount.TextAlign = HorizontalAlignment.Right;
            columnAmount.Width = 120;
            // 
            // columnPositionPnL
            // 
            columnPositionPnL.Text = "PnL";
            columnPositionPnL.TextAlign = HorizontalAlignment.Right;
            columnPositionPnL.Width = 150;
            // 
            // columnScript
            // 
            columnScript.Text = "Script";
            columnScript.TextAlign = HorizontalAlignment.Right;
            columnScript.Width = 250;
            // 
            // panelPositionTop
            // 
            panelPositionTop.Controls.Add(labelStaticTradingGuide);
            panelPositionTop.Controls.Add(buttonEnableRequest);
            panelPositionTop.Controls.Add(buttonPositionRefresh);
            panelPositionTop.Controls.Add(labelStaticPosition);
            panelPositionTop.Dock = DockStyle.Top;
            panelPositionTop.Location = new Point(0, 0);
            panelPositionTop.Margin = new Padding(2);
            panelPositionTop.Name = "panelPositionTop";
            panelPositionTop.Size = new Size(692, 36);
            panelPositionTop.TabIndex = 3;
            // 
            // labelStaticTradingGuide
            // 
            labelStaticTradingGuide.AutoSize = true;
            labelStaticTradingGuide.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStaticTradingGuide.ForeColor = Color.DeepSkyBlue;
            labelStaticTradingGuide.Location = new Point(125, 7);
            labelStaticTradingGuide.Margin = new Padding(2, 0, 2, 0);
            labelStaticTradingGuide.Name = "labelStaticTradingGuide";
            labelStaticTradingGuide.Size = new Size(237, 21);
            labelStaticTradingGuide.TabIndex = 6;
            labelStaticTradingGuide.Text = "Patience && Consistency is Key";
            // 
            // buttonEnableRequest
            // 
            buttonEnableRequest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonEnableRequest.Location = new Point(498, 3);
            buttonEnableRequest.Margin = new Padding(2);
            buttonEnableRequest.Name = "buttonEnableRequest";
            buttonEnableRequest.Size = new Size(102, 27);
            buttonEnableRequest.TabIndex = 5;
            buttonEnableRequest.Text = "Start Request";
            buttonEnableRequest.UseVisualStyleBackColor = true;
            buttonEnableRequest.Click += buttonEnableRequest_Click;
            // 
            // buttonPositionRefresh
            // 
            buttonPositionRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonPositionRefresh.Location = new Point(603, 3);
            buttonPositionRefresh.Margin = new Padding(2);
            buttonPositionRefresh.Name = "buttonPositionRefresh";
            buttonPositionRefresh.Size = new Size(84, 27);
            buttonPositionRefresh.TabIndex = 0;
            buttonPositionRefresh.Text = "Refresh";
            buttonPositionRefresh.UseVisualStyleBackColor = true;
            buttonPositionRefresh.Click += buttonPositionRefresh_Click;
            // 
            // labelStaticPosition
            // 
            labelStaticPosition.AutoSize = true;
            labelStaticPosition.Location = new Point(2, 13);
            labelStaticPosition.Margin = new Padding(2, 0, 2, 0);
            labelStaticPosition.Name = "labelStaticPosition";
            labelStaticPosition.Size = new Size(55, 15);
            labelStaticPosition.TabIndex = 0;
            labelStaticPosition.Text = "Positions";
            // 
            // timerTrade
            // 
            timerTrade.Interval = 1000;
            timerTrade.Tick += timerTrade_Tick;
            // 
            // panelTradeHistoryBottom
            // 
            panelTradeHistoryBottom.Controls.Add(labelTradeHistorySum);
            panelTradeHistoryBottom.Dock = DockStyle.Bottom;
            panelTradeHistoryBottom.Location = new Point(0, 430);
            panelTradeHistoryBottom.Margin = new Padding(2);
            panelTradeHistoryBottom.Name = "panelTradeHistoryBottom";
            panelTradeHistoryBottom.Size = new Size(692, 30);
            panelTradeHistoryBottom.TabIndex = 4;
            // 
            // labelTradeHistorySum
            // 
            labelTradeHistorySum.AutoSize = true;
            labelTradeHistorySum.Location = new Point(2, 8);
            labelTradeHistorySum.Margin = new Padding(2, 0, 2, 0);
            labelTradeHistorySum.Name = "labelTradeHistorySum";
            labelTradeHistorySum.Size = new Size(0, 15);
            labelTradeHistorySum.TabIndex = 3;
            // 
            // listViewTradeHistory
            // 
            listViewTradeHistory.BackColor = Color.White;
            listViewTradeHistory.Columns.AddRange(new ColumnHeader[] { columnTradeId, columnTradeSymbol, columnTradeSide, columnTradePrice, columnTradeSize, columnTradeProfit, columnTradeCommission, columnTradeTime });
            listViewTradeHistory.Dock = DockStyle.Fill;
            listViewTradeHistory.ForeColor = Color.Black;
            listViewTradeHistory.FullRowSelect = true;
            listViewTradeHistory.Location = new Point(0, 36);
            listViewTradeHistory.Margin = new Padding(4);
            listViewTradeHistory.Name = "listViewTradeHistory";
            listViewTradeHistory.Size = new Size(692, 394);
            listViewTradeHistory.TabIndex = 5;
            listViewTradeHistory.UseCompatibleStateImageBehavior = false;
            listViewTradeHistory.View = View.Details;
            listViewTradeHistory.SelectedIndexChanged += listViewTradeHistory_SelectedIndexChanged;
            // 
            // columnTradeId
            // 
            columnTradeId.Text = "Id";
            columnTradeId.Width = 0;
            // 
            // columnTradeSymbol
            // 
            columnTradeSymbol.Text = "Symbol";
            columnTradeSymbol.Width = 120;
            // 
            // columnTradeSide
            // 
            columnTradeSide.Text = "Side";
            columnTradeSide.Width = 120;
            // 
            // columnTradePrice
            // 
            columnTradePrice.Text = "Price";
            columnTradePrice.TextAlign = HorizontalAlignment.Right;
            columnTradePrice.Width = 120;
            // 
            // columnTradeSize
            // 
            columnTradeSize.Text = "Size";
            columnTradeSize.TextAlign = HorizontalAlignment.Right;
            columnTradeSize.Width = 120;
            // 
            // columnTradeProfit
            // 
            columnTradeProfit.Text = "Profit";
            columnTradeProfit.TextAlign = HorizontalAlignment.Right;
            columnTradeProfit.Width = 120;
            // 
            // columnTradeCommission
            // 
            columnTradeCommission.Text = "Commision";
            columnTradeCommission.TextAlign = HorizontalAlignment.Right;
            columnTradeCommission.Width = 120;
            // 
            // columnTradeTime
            // 
            columnTradeTime.Text = "Time";
            columnTradeTime.Width = 160;
            // 
            // TradePane
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            Margin = new Padding(2);
            Name = "TradePane";
            Size = new Size(1076, 1000);
            Load += TradePane_Load;
            Resize += TradePane_Resize;
            panelRight.ResumeLayout(false);
            tabControlTrade.ResumeLayout(false);
            tabPageFutures.ResumeLayout(false);
            tabPageSpot.ResumeLayout(false);
            tabPageIsolatedMargin.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelTradeHistory.ResumeLayout(false);
            panelTradeHistoryTop.ResumeLayout(false);
            panelTradeHistoryTop.PerformLayout();
            panelOpenOrder.ResumeLayout(false);
            panelOpenOrderTop.ResumeLayout(false);
            panelOpenOrderTop.PerformLayout();
            panelPosition.ResumeLayout(false);
            panelPositionTop.ResumeLayout(false);
            panelPositionTop.PerformLayout();
            panelTradeHistoryBottom.ResumeLayout(false);
            panelTradeHistoryBottom.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelRight;
        private Panel panelLeft;
        private Panel panelOpenOrder;
        private ListView listViewOpenOrder;
        private ColumnHeader columnOpenOrderId;
        private ColumnHeader columnOpenOrderSymbol;
        private ColumnHeader columnOpenOrderType;
        private ColumnHeader columnOpenOrderSide;
        private ColumnHeader columnOpenOrderPrice;
        private ColumnHeader columnOpenOrderSize;
        private ColumnHeader columnOpenOrderFilled;
        private ColumnHeader columnOpenOrderTriggerConditions;
        private Panel panelOpenOrderTop;
        private Button buttonOpenOrderRefresh;
        private Button buttonOpenOrderDelete;
        private Label labelStaticOpenOrder;
        private Panel panelPosition;
        private ListView listViewPosition;
        private ColumnHeader columnPositionId;
        private ColumnHeader columnPositionSymbol;
        private ColumnHeader columnPositionSize;
        private ColumnHeader columnPositionEntryPrice;
        private ColumnHeader columnPositionMarketPrice;
        private ColumnHeader columnPositionLiqPrice;
        private ColumnHeader columnAmount;
        private ColumnHeader columnPositionPnL;
        private Panel panelPositionTop;
        private Button buttonPositionRefresh;
        private Label labelStaticPosition;
        private Panel panelTradeHistory;
        private Panel panelTradeHistoryTop;
        private Label labelTradeHistory;
        private Button buttonTradeHistoryRefresh;
        private System.Windows.Forms.Timer timerTrade;
        private Button buttonDeleteAll;
        private ColumnHeader columnScript;
        private Button buttonEnableRequest;
        private TabControl tabControlTrade;
        private TabPage tabPageFutures;
        private FuturesPanel futuresPanel;
        private TabPage tabPageSpot;
        private TabPage tabPageIsolatedMargin;
        private SpotPanel spotPanel;
        private IsolatedMarginPanel isolatedMarginPanel;
        private Label labelStaticFamily;
        private Label labelLoss;
        private Label labelImpatience;
        private Label labelProfit;
        private Label labelPatience;
        private Label labelStaticTradingGuide;
        private ListView listViewTradeHistory;
        private ColumnHeader columnTradeId;
        private ColumnHeader columnTradeSymbol;
        private ColumnHeader columnTradeSide;
        private ColumnHeader columnTradePrice;
        private ColumnHeader columnTradeSize;
        private ColumnHeader columnTradeProfit;
        private ColumnHeader columnTradeCommission;
        private ColumnHeader columnTradeTime;
        private Panel panelTradeHistoryBottom;
        private Label labelTradeHistorySum;
    }
}
