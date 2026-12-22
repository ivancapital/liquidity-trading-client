namespace LiquidityTradingClient.Containers.Main.AutoTrade
{
    partial class AutoTradePane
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
            panelScriptOrder = new Panel();
            listViewScript = new ListView();
            columnIndex = new ColumnHeader();
            columnNo = new ColumnHeader();
            columnScriptId = new ColumnHeader();
            columnStatus = new ColumnHeader();
            columnSymbols = new ColumnHeader();
            columnSymbolCount = new ColumnHeader();
            columnExchange = new ColumnHeader();
            columnTradeType = new ColumnHeader();
            columnErrorCount = new ColumnHeader();
            columnInterval = new ColumnHeader();
            columnLastUpated = new ColumnHeader();
            columnTradeCount = new ColumnHeader();
            panelAction = new Panel();
            buttonVariables = new Button();
            buttonExport = new Button();
            buttonImport = new Button();
            buttonRefresh = new Button();
            buttonShowLogs = new Button();
            buttonShowTrades = new Button();
            labelStaticScriptOrder = new Label();
            buttonStop = new Button();
            buttonRun = new Button();
            buttonRemove = new Button();
            buttonEdit = new Button();
            buttonAdd = new Button();
            panelLog = new Panel();
            listViewTrade = new ListView();
            columnTradeTime = new ColumnHeader();
            columnId = new ColumnHeader();
            columnOrderId = new ColumnHeader();
            columnSymbol = new ColumnHeader();
            columnOrderSide = new ColumnHeader();
            columnPrice = new ColumnHeader();
            columnQuantity = new ColumnHeader();
            columnProfit = new ColumnHeader();
            columnCommission = new ColumnHeader();
            listViewLog = new ListView();
            columnTime = new ColumnHeader();
            columnLogLevel = new ColumnHeader();
            columnMessage = new ColumnHeader();
            panelAction2 = new Panel();
            checkBoxDebug = new CheckBox();
            buttonCopyLog = new Button();
            labelStaticResult = new Label();
            panelScriptOrder.SuspendLayout();
            panelAction.SuspendLayout();
            panelLog.SuspendLayout();
            panelAction2.SuspendLayout();
            SuspendLayout();
            // 
            // panelScriptOrder
            // 
            panelScriptOrder.Controls.Add(listViewScript);
            panelScriptOrder.Controls.Add(panelAction);
            panelScriptOrder.Dock = DockStyle.Top;
            panelScriptOrder.Location = new Point(0, 0);
            panelScriptOrder.Margin = new Padding(2);
            panelScriptOrder.Name = "panelScriptOrder";
            panelScriptOrder.Size = new Size(1182, 372);
            panelScriptOrder.TabIndex = 0;
            // 
            // listViewScript
            // 
            listViewScript.BackColor = Color.White;
            listViewScript.Columns.AddRange(new ColumnHeader[] { columnIndex, columnNo, columnScriptId, columnStatus, columnSymbols, columnSymbolCount, columnExchange, columnTradeType, columnErrorCount, columnInterval, columnLastUpated, columnTradeCount });
            listViewScript.Dock = DockStyle.Fill;
            listViewScript.ForeColor = Color.Black;
            listViewScript.FullRowSelect = true;
            listViewScript.Location = new Point(0, 36);
            listViewScript.Margin = new Padding(4);
            listViewScript.Name = "listViewScript";
            listViewScript.Size = new Size(1182, 336);
            listViewScript.TabIndex = 0;
            listViewScript.UseCompatibleStateImageBehavior = false;
            listViewScript.View = View.Details;
            listViewScript.ColumnClick += listViewScript_ColumnClick;
            listViewScript.DoubleClick += listViewScript_DoubleClick;
            // 
            // columnIndex
            // 
            columnIndex.Text = "Index";
            columnIndex.Width = 0;
            // 
            // columnNo
            // 
            columnNo.Text = "No";
            columnNo.TextAlign = HorizontalAlignment.Right;
            columnNo.Width = 40;
            // 
            // columnScriptId
            // 
            columnScriptId.Text = "Script Id";
            columnScriptId.Width = 300;
            // 
            // columnStatus
            // 
            columnStatus.Text = "Status";
            columnStatus.TextAlign = HorizontalAlignment.Center;
            columnStatus.Width = 100;
            // 
            // columnSymbols
            // 
            columnSymbols.Text = "Symbols";
            columnSymbols.Width = 200;
            // 
            // columnSymbolCount
            // 
            columnSymbolCount.Text = "Symbol Count";
            columnSymbolCount.TextAlign = HorizontalAlignment.Right;
            columnSymbolCount.Width = 100;
            // 
            // columnExchange
            // 
            columnExchange.Text = "Exchange";
            columnExchange.TextAlign = HorizontalAlignment.Center;
            columnExchange.Width = 120;
            // 
            // columnTradeType
            // 
            columnTradeType.Text = "Trade Type";
            columnTradeType.TextAlign = HorizontalAlignment.Center;
            columnTradeType.Width = 120;
            // 
            // columnErrorCount
            // 
            columnErrorCount.Text = "Error Count";
            columnErrorCount.TextAlign = HorizontalAlignment.Right;
            columnErrorCount.Width = 100;
            // 
            // columnInterval
            // 
            columnInterval.Text = "Interval(s)";
            columnInterval.TextAlign = HorizontalAlignment.Right;
            columnInterval.Width = 100;
            // 
            // columnLastUpated
            // 
            columnLastUpated.Text = "Last Updated";
            columnLastUpated.TextAlign = HorizontalAlignment.Center;
            columnLastUpated.Width = 180;
            // 
            // columnTradeCount
            // 
            columnTradeCount.Text = "Trades";
            columnTradeCount.TextAlign = HorizontalAlignment.Right;
            columnTradeCount.Width = 100;
            // 
            // panelAction
            // 
            panelAction.Controls.Add(buttonVariables);
            panelAction.Controls.Add(buttonExport);
            panelAction.Controls.Add(buttonImport);
            panelAction.Controls.Add(buttonRefresh);
            panelAction.Controls.Add(buttonShowLogs);
            panelAction.Controls.Add(buttonShowTrades);
            panelAction.Controls.Add(labelStaticScriptOrder);
            panelAction.Controls.Add(buttonStop);
            panelAction.Controls.Add(buttonRun);
            panelAction.Controls.Add(buttonRemove);
            panelAction.Controls.Add(buttonEdit);
            panelAction.Controls.Add(buttonAdd);
            panelAction.Dock = DockStyle.Top;
            panelAction.Location = new Point(0, 0);
            panelAction.Margin = new Padding(3, 2, 3, 2);
            panelAction.Name = "panelAction";
            panelAction.Padding = new Padding(0, 4, 0, 4);
            panelAction.Size = new Size(1182, 36);
            panelAction.TabIndex = 20;
            // 
            // buttonVariables
            // 
            buttonVariables.Location = new Point(570, 5);
            buttonVariables.Margin = new Padding(2);
            buttonVariables.Name = "buttonVariables";
            buttonVariables.Size = new Size(84, 27);
            buttonVariables.TabIndex = 5;
            buttonVariables.Text = "Variables";
            buttonVariables.UseVisualStyleBackColor = true;
            buttonVariables.Click += buttonVariables_Click;
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(1039, 5);
            buttonExport.Margin = new Padding(2);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(84, 27);
            buttonExport.TabIndex = 10;
            buttonExport.Text = "Export";
            buttonExport.UseVisualStyleBackColor = true;
            buttonExport.Click += buttonExport_Click;
            // 
            // buttonImport
            // 
            buttonImport.Location = new Point(951, 5);
            buttonImport.Margin = new Padding(2);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(84, 27);
            buttonImport.TabIndex = 9;
            buttonImport.Text = "Import";
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += buttonImport_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(863, 5);
            buttonRefresh.Margin = new Padding(2);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(84, 27);
            buttonRefresh.TabIndex = 8;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // buttonShowLogs
            // 
            buttonShowLogs.Location = new Point(761, 5);
            buttonShowLogs.Margin = new Padding(2);
            buttonShowLogs.Name = "buttonShowLogs";
            buttonShowLogs.Size = new Size(98, 27);
            buttonShowLogs.TabIndex = 7;
            buttonShowLogs.Text = "Show Logs";
            buttonShowLogs.UseVisualStyleBackColor = true;
            buttonShowLogs.Click += buttonShowLogs_Click;
            // 
            // buttonShowTrades
            // 
            buttonShowTrades.Location = new Point(658, 5);
            buttonShowTrades.Margin = new Padding(2);
            buttonShowTrades.Name = "buttonShowTrades";
            buttonShowTrades.Size = new Size(98, 27);
            buttonShowTrades.TabIndex = 6;
            buttonShowTrades.Text = "Show Trades";
            buttonShowTrades.UseVisualStyleBackColor = true;
            buttonShowTrades.Click += buttonShowTrades_Click;
            // 
            // labelStaticScriptOrder
            // 
            labelStaticScriptOrder.AutoSize = true;
            labelStaticScriptOrder.Location = new Point(2, 15);
            labelStaticScriptOrder.Margin = new Padding(2, 0, 2, 0);
            labelStaticScriptOrder.Name = "labelStaticScriptOrder";
            labelStaticScriptOrder.Size = new Size(91, 15);
            labelStaticScriptOrder.TabIndex = 7;
            labelStaticScriptOrder.Text = "Execution Script";
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(482, 5);
            buttonStop.Margin = new Padding(2);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(84, 27);
            buttonStop.TabIndex = 4;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonRun
            // 
            buttonRun.Location = new Point(394, 5);
            buttonRun.Margin = new Padding(2);
            buttonRun.Name = "buttonRun";
            buttonRun.Size = new Size(84, 27);
            buttonRun.TabIndex = 3;
            buttonRun.Text = "Run";
            buttonRun.UseVisualStyleBackColor = true;
            buttonRun.Click += buttonRun_Click;
            // 
            // buttonRemove
            // 
            buttonRemove.Location = new Point(306, 5);
            buttonRemove.Margin = new Padding(2);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(84, 27);
            buttonRemove.TabIndex = 2;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = true;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(218, 5);
            buttonEdit.Margin = new Padding(2);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(84, 27);
            buttonEdit.TabIndex = 1;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(130, 5);
            buttonAdd.Margin = new Padding(2);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(84, 27);
            buttonAdd.TabIndex = 0;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // panelLog
            // 
            panelLog.Controls.Add(listViewTrade);
            panelLog.Controls.Add(listViewLog);
            panelLog.Controls.Add(panelAction2);
            panelLog.Dock = DockStyle.Fill;
            panelLog.Location = new Point(0, 372);
            panelLog.Margin = new Padding(2);
            panelLog.Name = "panelLog";
            panelLog.Size = new Size(1182, 146);
            panelLog.TabIndex = 21;
            // 
            // listViewTrade
            // 
            listViewTrade.BackColor = Color.White;
            listViewTrade.Columns.AddRange(new ColumnHeader[] { columnTradeTime, columnId, columnOrderId, columnSymbol, columnOrderSide, columnPrice, columnQuantity, columnProfit, columnCommission });
            listViewTrade.Dock = DockStyle.Fill;
            listViewTrade.ForeColor = Color.Black;
            listViewTrade.FullRowSelect = true;
            listViewTrade.Location = new Point(0, 36);
            listViewTrade.Margin = new Padding(4);
            listViewTrade.Name = "listViewTrade";
            listViewTrade.Size = new Size(1182, 110);
            listViewTrade.TabIndex = 0;
            listViewTrade.UseCompatibleStateImageBehavior = false;
            listViewTrade.View = View.Details;
            listViewTrade.Visible = false;
            listViewTrade.ColumnClick += listViewTrade_ColumnClick;
            // 
            // columnTradeTime
            // 
            columnTradeTime.Text = "Time";
            columnTradeTime.Width = 180;
            // 
            // columnId
            // 
            columnId.Text = "Id";
            columnId.Width = 180;
            // 
            // columnOrderId
            // 
            columnOrderId.Text = "Order Id";
            columnOrderId.Width = 180;
            // 
            // columnSymbol
            // 
            columnSymbol.Text = "Symbol";
            columnSymbol.Width = 140;
            // 
            // columnOrderSide
            // 
            columnOrderSide.Text = "Side";
            columnOrderSide.Width = 100;
            // 
            // columnPrice
            // 
            columnPrice.Text = "Price";
            columnPrice.TextAlign = HorizontalAlignment.Right;
            columnPrice.Width = 120;
            // 
            // columnQuantity
            // 
            columnQuantity.Text = "Quantity";
            columnQuantity.TextAlign = HorizontalAlignment.Right;
            columnQuantity.Width = 120;
            // 
            // columnProfit
            // 
            columnProfit.Text = "Profit";
            columnProfit.TextAlign = HorizontalAlignment.Right;
            columnProfit.Width = 120;
            // 
            // columnCommission
            // 
            columnCommission.Text = "Commission";
            columnCommission.TextAlign = HorizontalAlignment.Right;
            columnCommission.Width = 120;
            // 
            // listViewLog
            // 
            listViewLog.BackColor = Color.White;
            listViewLog.Columns.AddRange(new ColumnHeader[] { columnTime, columnLogLevel, columnMessage });
            listViewLog.Dock = DockStyle.Fill;
            listViewLog.ForeColor = Color.Black;
            listViewLog.FullRowSelect = true;
            listViewLog.Location = new Point(0, 36);
            listViewLog.Margin = new Padding(4);
            listViewLog.Name = "listViewLog";
            listViewLog.Size = new Size(1182, 110);
            listViewLog.TabIndex = 0;
            listViewLog.UseCompatibleStateImageBehavior = false;
            listViewLog.View = View.Details;
            listViewLog.ColumnClick += listViewLog_ColumnClick;
            listViewLog.MouseDoubleClick += listViewLog_MouseDoubleClick;
            // 
            // columnTime
            // 
            columnTime.Text = "Time";
            columnTime.Width = 180;
            // 
            // columnLogLevel
            // 
            columnLogLevel.Text = "Log Level";
            columnLogLevel.Width = 120;
            // 
            // columnMessage
            // 
            columnMessage.Text = "Message";
            columnMessage.Width = 1000;
            // 
            // panelAction2
            // 
            panelAction2.Controls.Add(checkBoxDebug);
            panelAction2.Controls.Add(buttonCopyLog);
            panelAction2.Controls.Add(labelStaticResult);
            panelAction2.Dock = DockStyle.Top;
            panelAction2.Location = new Point(0, 0);
            panelAction2.Margin = new Padding(3, 2, 3, 2);
            panelAction2.Name = "panelAction2";
            panelAction2.Padding = new Padding(0, 4, 0, 4);
            panelAction2.Size = new Size(1182, 36);
            panelAction2.TabIndex = 20;
            // 
            // checkBoxDebug
            // 
            checkBoxDebug.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBoxDebug.AutoSize = true;
            checkBoxDebug.Location = new Point(1026, 11);
            checkBoxDebug.Margin = new Padding(2);
            checkBoxDebug.Name = "checkBoxDebug";
            checkBoxDebug.Size = new Size(61, 19);
            checkBoxDebug.TabIndex = 0;
            checkBoxDebug.Text = "Debug";
            checkBoxDebug.UseVisualStyleBackColor = true;
            checkBoxDebug.CheckedChanged += checkBoxDebug_CheckedChanged;
            // 
            // buttonCopyLog
            // 
            buttonCopyLog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCopyLog.Location = new Point(1091, 7);
            buttonCopyLog.Margin = new Padding(2);
            buttonCopyLog.Name = "buttonCopyLog";
            buttonCopyLog.Size = new Size(84, 24);
            buttonCopyLog.TabIndex = 1;
            buttonCopyLog.Text = "Copy Logs";
            buttonCopyLog.UseVisualStyleBackColor = true;
            buttonCopyLog.Click += buttonCopyLog_Click;
            // 
            // labelStaticResult
            // 
            labelStaticResult.AutoSize = true;
            labelStaticResult.Location = new Point(2, 15);
            labelStaticResult.Margin = new Padding(2, 0, 2, 0);
            labelStaticResult.Name = "labelStaticResult";
            labelStaticResult.Size = new Size(81, 15);
            labelStaticResult.TabIndex = 7;
            labelStaticResult.Text = "Log Messages";
            // 
            // AutoTradePane
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelLog);
            Controls.Add(panelScriptOrder);
            Margin = new Padding(2);
            Name = "AutoTradePane";
            Size = new Size(1182, 518);
            Load += AutoTradePane_Load;
            panelScriptOrder.ResumeLayout(false);
            panelAction.ResumeLayout(false);
            panelAction.PerformLayout();
            panelLog.ResumeLayout(false);
            panelAction2.ResumeLayout(false);
            panelAction2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelScriptOrder;
        private ListView listViewScript;
        private ColumnHeader columnScriptId;
        private ColumnHeader columnSymbols;
        private ColumnHeader columnErrorCount;
        private ColumnHeader columnStatus;
        private ColumnHeader columnLastUpated;
        private Panel panelAction;
        private Label labelStaticScriptOrder;
        private Button buttonStop;
        private Button buttonRun;
        private Button buttonRemove;
        private Button buttonEdit;
        private Button buttonAdd;
        private Panel panelLog;
        private ListView listViewLog;
        private ColumnHeader columnTime;
        private ColumnHeader columnLogLevel;
        private ColumnHeader columnMessage;
        private Panel panelAction2;
        private Label labelStaticResult;
        private Button buttonShowTrades;
        private Button buttonShowLogs;
        private ColumnHeader columnInterval;
        private ColumnHeader columnTradeCount;
        private Button buttonRefresh;
        private ListView listViewTrade;
        private ColumnHeader columnId;
        private ColumnHeader columnOrderId;
        private ColumnHeader columnSymbol;
        private ColumnHeader columnOrderSide;
        private ColumnHeader columnPrice;
        private ColumnHeader columnQuantity;
        private ColumnHeader columnProfit;
        private ColumnHeader columnCommission;
        private ColumnHeader columnTradeTime;
        private Button buttonExport;
        private Button buttonImport;
        private ColumnHeader columnIndex;
        private ColumnHeader columnNo;
        private ColumnHeader columnSymbolCount;
        private CheckBox checkBoxDebug;
        private Button buttonCopyLog;
        private Button buttonVariables;
        private ColumnHeader columnExchange;
        private ColumnHeader columnTradeType;
    }
}
