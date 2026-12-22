namespace LiquidityTradingClient.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelLeft = new Panel();
            symbolPane = new LiquidityTradingClient.Containers.Symbol.SymbolListPane();
            panelMain = new Panel();
            tabControlMain = new TabControl();
            tabPageNote = new TabPage();
            mottoPanel = new LiquidityTradingClient.Containers.Motivation.MottoPanel();
            tabPageTradePlan = new TabPage();
            tradePlanPane = new LiquidityTradingClient.Containers.Main.TradePlan.TradePlanPane();
            tabPageDiscover = new TabPage();
            discoveryPane = new LiquidityTradingClient.Containers.Main.Discover.DiscoveryPane();
            tabPageManualTrade = new TabPage();
            tradePane = new LiquidityTradingClient.Containers.Main.ManualTrade.TradePane();
            tabPageAutoTrade = new TabPage();
            autoTradePane = new LiquidityTradingClient.Containers.Main.AutoTrade.AutoTradePane();
            notifyIconAlert = new NotifyIcon(components);
            panelStatus = new Panel();
            labelAccount = new Label();
            panelRequestStatus = new Panel();
            labelStaticRequestStatus = new Label();
            labelBetExecutionTime = new Label();
            panelServerStatus = new Panel();
            labelStaticServer = new Label();
            timerUpdateSymbolData = new System.Windows.Forms.Timer(components);
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            symbolListToolStripMenuItem = new ToolStripMenuItem();
            manualTradingToolStripMenuItem = new ToolStripMenuItem();
            listPaneToolStripMenuItem = new ToolStripMenuItem();
            tradePaneToolStripMenuItem = new ToolStripMenuItem();
            panelLeft.SuspendLayout();
            panelMain.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabPageNote.SuspendLayout();
            tabPageTradePlan.SuspendLayout();
            tabPageDiscover.SuspendLayout();
            tabPageManualTrade.SuspendLayout();
            tabPageAutoTrade.SuspendLayout();
            panelStatus.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(symbolPane);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 24);
            panelLeft.Margin = new Padding(2);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(286, 590);
            panelLeft.TabIndex = 1;
            // 
            // symbolPane
            // 
            symbolPane.Dock = DockStyle.Fill;
            symbolPane.Location = new Point(0, 0);
            symbolPane.Margin = new Padding(1);
            symbolPane.Name = "symbolPane";
            symbolPane.Size = new Size(286, 590);
            symbolPane.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(tabControlMain);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(286, 24);
            panelMain.Margin = new Padding(2);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(749, 590);
            panelMain.TabIndex = 1;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPageNote);
            tabControlMain.Controls.Add(tabPageTradePlan);
            tabControlMain.Controls.Add(tabPageDiscover);
            tabControlMain.Controls.Add(tabPageManualTrade);
            tabControlMain.Controls.Add(tabPageAutoTrade);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Margin = new Padding(2);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(749, 590);
            tabControlMain.TabIndex = 0;
            tabControlMain.SelectedIndexChanged += tabControlMain_SelectedIndexChanged;
            // 
            // tabPageNote
            // 
            tabPageNote.Controls.Add(mottoPanel);
            tabPageNote.Location = new Point(4, 24);
            tabPageNote.Name = "tabPageNote";
            tabPageNote.Size = new Size(741, 562);
            tabPageNote.TabIndex = 3;
            tabPageNote.Text = "Mental Training";
            tabPageNote.UseVisualStyleBackColor = true;
            // 
            // mottoPanel
            // 
            mottoPanel.Dock = DockStyle.Fill;
            mottoPanel.Location = new Point(0, 0);
            mottoPanel.Name = "mottoPanel";
            mottoPanel.Size = new Size(741, 562);
            mottoPanel.TabIndex = 0;
            // 
            // tabPageTradePlan
            // 
            tabPageTradePlan.Controls.Add(tradePlanPane);
            tabPageTradePlan.Location = new Point(4, 24);
            tabPageTradePlan.Name = "tabPageTradePlan";
            tabPageTradePlan.Size = new Size(192, 72);
            tabPageTradePlan.TabIndex = 4;
            tabPageTradePlan.Text = "Trade Plan";
            tabPageTradePlan.UseVisualStyleBackColor = true;
            // 
            // tradePlanPane
            // 
            tradePlanPane.Dock = DockStyle.Fill;
            tradePlanPane.Location = new Point(0, 0);
            tradePlanPane.Name = "tradePlanPane";
            tradePlanPane.Size = new Size(192, 72);
            tradePlanPane.TabIndex = 0;
            // 
            // tabPageDiscover
            // 
            tabPageDiscover.Controls.Add(discoveryPane);
            tabPageDiscover.Location = new Point(4, 24);
            tabPageDiscover.Margin = new Padding(2);
            tabPageDiscover.Name = "tabPageDiscover";
            tabPageDiscover.Padding = new Padding(2);
            tabPageDiscover.Size = new Size(192, 72);
            tabPageDiscover.TabIndex = 0;
            tabPageDiscover.Text = "Discover";
            tabPageDiscover.UseVisualStyleBackColor = true;
            // 
            // discoveryPane
            // 
            discoveryPane.Dock = DockStyle.Fill;
            discoveryPane.Location = new Point(2, 2);
            discoveryPane.Margin = new Padding(1);
            discoveryPane.Name = "discoveryPane";
            discoveryPane.Size = new Size(188, 68);
            discoveryPane.TabIndex = 0;
            // 
            // tabPageManualTrade
            // 
            tabPageManualTrade.Controls.Add(tradePane);
            tabPageManualTrade.Location = new Point(4, 24);
            tabPageManualTrade.Margin = new Padding(2);
            tabPageManualTrade.Name = "tabPageManualTrade";
            tabPageManualTrade.Padding = new Padding(2);
            tabPageManualTrade.Size = new Size(192, 72);
            tabPageManualTrade.TabIndex = 1;
            tabPageManualTrade.Text = "Manual Trade";
            tabPageManualTrade.UseVisualStyleBackColor = true;
            // 
            // tradePane
            // 
            tradePane.BackColor = SystemColors.Control;
            tradePane.Dock = DockStyle.Fill;
            tradePane.Location = new Point(2, 2);
            tradePane.Margin = new Padding(1);
            tradePane.Name = "tradePane";
            tradePane.Size = new Size(188, 68);
            tradePane.TabIndex = 0;
            // 
            // tabPageAutoTrade
            // 
            tabPageAutoTrade.Controls.Add(autoTradePane);
            tabPageAutoTrade.Location = new Point(4, 24);
            tabPageAutoTrade.Margin = new Padding(2);
            tabPageAutoTrade.Name = "tabPageAutoTrade";
            tabPageAutoTrade.Size = new Size(192, 72);
            tabPageAutoTrade.TabIndex = 2;
            tabPageAutoTrade.Text = "Auto Trade";
            tabPageAutoTrade.UseVisualStyleBackColor = true;
            // 
            // autoTradePane
            // 
            autoTradePane.Dock = DockStyle.Fill;
            autoTradePane.Location = new Point(0, 0);
            autoTradePane.Margin = new Padding(1);
            autoTradePane.Name = "autoTradePane";
            autoTradePane.Size = new Size(192, 72);
            autoTradePane.TabIndex = 0;
            // 
            // notifyIconAlert
            // 
            notifyIconAlert.BalloonTipIcon = ToolTipIcon.Info;
            notifyIconAlert.Icon = (Icon)resources.GetObject("notifyIconAlert.Icon");
            notifyIconAlert.Text = "Liquidity Trading Client Alert";
            notifyIconAlert.Visible = true;
            // 
            // panelStatus
            // 
            panelStatus.BackColor = Color.LightCoral;
            panelStatus.Controls.Add(labelAccount);
            panelStatus.Controls.Add(panelRequestStatus);
            panelStatus.Controls.Add(labelStaticRequestStatus);
            panelStatus.Controls.Add(labelBetExecutionTime);
            panelStatus.Controls.Add(panelServerStatus);
            panelStatus.Controls.Add(labelStaticServer);
            panelStatus.Dock = DockStyle.Bottom;
            panelStatus.Location = new Point(0, 614);
            panelStatus.Margin = new Padding(3, 2, 3, 2);
            panelStatus.Name = "panelStatus";
            panelStatus.Size = new Size(1035, 23);
            panelStatus.TabIndex = 3;
            // 
            // labelAccount
            // 
            labelAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelAccount.AutoSize = true;
            labelAccount.Location = new Point(969, 3);
            labelAccount.Name = "labelAccount";
            labelAccount.Size = new Size(0, 15);
            labelAccount.TabIndex = 7;
            // 
            // panelRequestStatus
            // 
            panelRequestStatus.BackColor = Color.DarkRed;
            panelRequestStatus.Location = new Point(137, 7);
            panelRequestStatus.Margin = new Padding(3, 2, 3, 2);
            panelRequestStatus.Name = "panelRequestStatus";
            panelRequestStatus.Size = new Size(8, 7);
            panelRequestStatus.TabIndex = 3;
            // 
            // labelStaticRequestStatus
            // 
            labelStaticRequestStatus.AutoSize = true;
            labelStaticRequestStatus.Location = new Point(79, 3);
            labelStaticRequestStatus.Name = "labelStaticRequestStatus";
            labelStaticRequestStatus.Size = new Size(49, 15);
            labelStaticRequestStatus.TabIndex = 2;
            labelStaticRequestStatus.Text = "Request";
            // 
            // labelBetExecutionTime
            // 
            labelBetExecutionTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelBetExecutionTime.AutoSize = true;
            labelBetExecutionTime.Location = new Point(2818, 4);
            labelBetExecutionTime.Name = "labelBetExecutionTime";
            labelBetExecutionTime.Size = new Size(0, 15);
            labelBetExecutionTime.TabIndex = 6;
            labelBetExecutionTime.TextAlign = ContentAlignment.BottomLeft;
            // 
            // panelServerStatus
            // 
            panelServerStatus.BackColor = Color.DarkRed;
            panelServerStatus.Location = new Point(52, 7);
            panelServerStatus.Margin = new Padding(3, 2, 3, 2);
            panelServerStatus.Name = "panelServerStatus";
            panelServerStatus.Size = new Size(8, 7);
            panelServerStatus.TabIndex = 1;
            // 
            // labelStaticServer
            // 
            labelStaticServer.AutoSize = true;
            labelStaticServer.Location = new Point(6, 3);
            labelStaticServer.Name = "labelStaticServer";
            labelStaticServer.Size = new Size(39, 15);
            labelStaticServer.TabIndex = 0;
            labelStaticServer.Text = "Server";
            // 
            // timerUpdateSymbolData
            // 
            timerUpdateSymbolData.Tick += timerUpdateSymbolData_Tick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1035, 24);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { settingsToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(116, 22);
            settingsToolStripMenuItem.Text = "&Settings";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { symbolListToolStripMenuItem, manualTradingToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "&View";
            // 
            // symbolListToolStripMenuItem
            // 
            symbolListToolStripMenuItem.Checked = true;
            symbolListToolStripMenuItem.CheckState = CheckState.Checked;
            symbolListToolStripMenuItem.Name = "symbolListToolStripMenuItem";
            symbolListToolStripMenuItem.Size = new Size(146, 22);
            symbolListToolStripMenuItem.Text = "&Symbol List";
            symbolListToolStripMenuItem.Click += symbolListToolStripMenuItem_Click;
            // 
            // manualTradingToolStripMenuItem
            // 
            manualTradingToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listPaneToolStripMenuItem, tradePaneToolStripMenuItem });
            manualTradingToolStripMenuItem.Name = "manualTradingToolStripMenuItem";
            manualTradingToolStripMenuItem.Size = new Size(146, 22);
            manualTradingToolStripMenuItem.Text = "&Manual Trade";
            // 
            // listPaneToolStripMenuItem
            // 
            listPaneToolStripMenuItem.Checked = true;
            listPaneToolStripMenuItem.CheckState = CheckState.Checked;
            listPaneToolStripMenuItem.Name = "listPaneToolStripMenuItem";
            listPaneToolStripMenuItem.Size = new Size(132, 22);
            listPaneToolStripMenuItem.Text = "&List Pane";
            listPaneToolStripMenuItem.Click += listPaneToolStripMenuItem_Click;
            // 
            // tradePaneToolStripMenuItem
            // 
            tradePaneToolStripMenuItem.Checked = true;
            tradePaneToolStripMenuItem.CheckState = CheckState.Checked;
            tradePaneToolStripMenuItem.Name = "tradePaneToolStripMenuItem";
            tradePaneToolStripMenuItem.Size = new Size(132, 22);
            tradePaneToolStripMenuItem.Text = "&Trade Pane";
            tradePaneToolStripMenuItem.Click += tradePaneToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1035, 637);
            Controls.Add(panelMain);
            Controls.Add(panelLeft);
            Controls.Add(panelStatus);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Liquidity Trading Client V1.0";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            Resize += MainForm_Resize;
            panelLeft.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            tabControlMain.ResumeLayout(false);
            tabPageNote.ResumeLayout(false);
            tabPageTradePlan.ResumeLayout(false);
            tabPageDiscover.ResumeLayout(false);
            tabPageManualTrade.ResumeLayout(false);
            tabPageAutoTrade.ResumeLayout(false);
            panelStatus.ResumeLayout(false);
            panelStatus.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelLeft;
        private Panel panelMain;
        private Panel panelStatus;
        private Containers.Symbol.SymbolListPane symbolPane;
        private TabControl tabControlMain;
        private TabPage tabPageDiscover;
        private TabPage tabPageManualTrade;
        private TabPage tabPageAutoTrade;
        private Containers.Main.Discover.DiscoveryPane discoveryPane;
        private NotifyIcon notifyIconAlert;
        private Containers.Main.ManualTrade.TradePane tradePane;
        private Containers.Main.AutoTrade.AutoTradePane autoTradePane;
        private Label labelBetExecutionTime;
        private Panel panelServerStatus;
        private Label labelStaticServer;
        private System.Windows.Forms.Timer timerUpdateSymbolData;
        private Panel panelRequestStatus;
        private Label labelStaticRequestStatus;
        private TabPage tabPageNote;
        private Containers.Motivation.MottoPanel mottoPanel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem symbolListToolStripMenuItem;
        private ToolStripMenuItem manualTradingToolStripMenuItem;
        private ToolStripMenuItem listPaneToolStripMenuItem;
        private ToolStripMenuItem tradePaneToolStripMenuItem;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private Label labelAccount;
        private TabPage tabPageTradePlan;
        private Containers.Main.TradePlan.TradePlanPane tradePlanPane;
    }
}
