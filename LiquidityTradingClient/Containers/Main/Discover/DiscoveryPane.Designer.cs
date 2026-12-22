namespace LiquidityTradingClient.Containers.Main.Discover
{
    partial class DiscoveryPane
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
            panelAction = new Panel();
            buttonShowHistory = new Button();
            buttonExport = new Button();
            buttonImport = new Button();
            labelStaticDiscoveryList = new Label();
            buttonExecute = new Button();
            buttonShowResult = new Button();
            buttonStop = new Button();
            buttonRun = new Button();
            buttonRemove = new Button();
            buttonEdit = new Button();
            buttonAdd = new Button();
            panelDiscoveryList = new Panel();
            listViewScript = new ListView();
            columnScriptId = new ColumnHeader();
            columnScriptNo = new ColumnHeader();
            columnName = new ColumnHeader();
            columnStatus = new ColumnHeader();
            columnAlarmType = new ColumnHeader();
            columnSymbolCount = new ColumnHeader();
            columnDiscovered = new ColumnHeader();
            columnTotalDiscovered = new ColumnHeader();
            columnLastUpated = new ColumnHeader();
            columnCheckInterval = new ColumnHeader();
            columnError = new ColumnHeader();
            panelResult = new Panel();
            listViewResult = new ListView();
            columnHeader0 = new ColumnHeader();
            labelStaticResult = new Label();
            timerDiscovery = new System.Windows.Forms.Timer(components);
            contextMenuStripSymbolList = new ContextMenuStrip(components);
            addToMarkedToolStripMenuItem = new ToolStripMenuItem();
            panelAction.SuspendLayout();
            panelDiscoveryList.SuspendLayout();
            panelResult.SuspendLayout();
            contextMenuStripSymbolList.SuspendLayout();
            SuspendLayout();
            // 
            // panelAction
            // 
            panelAction.Controls.Add(buttonShowHistory);
            panelAction.Controls.Add(buttonExport);
            panelAction.Controls.Add(buttonImport);
            panelAction.Controls.Add(labelStaticDiscoveryList);
            panelAction.Controls.Add(buttonExecute);
            panelAction.Controls.Add(buttonShowResult);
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
            panelAction.Size = new Size(975, 36);
            panelAction.TabIndex = 18;
            // 
            // buttonShowHistory
            // 
            buttonShowHistory.Location = new Point(761, 5);
            buttonShowHistory.Margin = new Padding(2);
            buttonShowHistory.Name = "buttonShowHistory";
            buttonShowHistory.Size = new Size(98, 27);
            buttonShowHistory.TabIndex = 10;
            buttonShowHistory.Text = "Show History";
            buttonShowHistory.UseVisualStyleBackColor = true;
            buttonShowHistory.Click += buttonShowHistory_Click;
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(951, 5);
            buttonExport.Margin = new Padding(2);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(84, 27);
            buttonExport.TabIndex = 9;
            buttonExport.Text = "Export";
            buttonExport.UseVisualStyleBackColor = true;
            buttonExport.Click += buttonExport_Click;
            // 
            // buttonImport
            // 
            buttonImport.Location = new Point(863, 5);
            buttonImport.Margin = new Padding(2);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(84, 27);
            buttonImport.TabIndex = 8;
            buttonImport.Text = "Import";
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += buttonImport_Click;
            // 
            // labelStaticDiscoveryList
            // 
            labelStaticDiscoveryList.AutoSize = true;
            labelStaticDiscoveryList.Location = new Point(2, 17);
            labelStaticDiscoveryList.Margin = new Padding(2, 0, 2, 0);
            labelStaticDiscoveryList.Name = "labelStaticDiscoveryList";
            labelStaticDiscoveryList.Size = new Size(96, 15);
            labelStaticDiscoveryList.TabIndex = 7;
            labelStaticDiscoveryList.Text = "Discovery Scripts";
            // 
            // buttonExecute
            // 
            buttonExecute.Location = new Point(570, 5);
            buttonExecute.Margin = new Padding(2);
            buttonExecute.Name = "buttonExecute";
            buttonExecute.Size = new Size(84, 27);
            buttonExecute.TabIndex = 6;
            buttonExecute.Text = "Execute";
            buttonExecute.UseVisualStyleBackColor = true;
            buttonExecute.Click += buttonExecute_Click;
            // 
            // buttonShowResult
            // 
            buttonShowResult.Location = new Point(659, 5);
            buttonShowResult.Margin = new Padding(2);
            buttonShowResult.Name = "buttonShowResult";
            buttonShowResult.Size = new Size(98, 27);
            buttonShowResult.TabIndex = 5;
            buttonShowResult.Text = "Show Result";
            buttonShowResult.UseVisualStyleBackColor = true;
            buttonShowResult.Click += buttonShowResult_Click;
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
            // panelDiscoveryList
            // 
            panelDiscoveryList.Controls.Add(listViewScript);
            panelDiscoveryList.Dock = DockStyle.Top;
            panelDiscoveryList.Location = new Point(0, 36);
            panelDiscoveryList.Margin = new Padding(3, 2, 3, 2);
            panelDiscoveryList.Name = "panelDiscoveryList";
            panelDiscoveryList.Padding = new Padding(0, 4, 0, 4);
            panelDiscoveryList.Size = new Size(975, 300);
            panelDiscoveryList.TabIndex = 19;
            // 
            // listViewScript
            // 
            listViewScript.BackColor = Color.White;
            listViewScript.Columns.AddRange(new ColumnHeader[] { columnScriptId, columnScriptNo, columnName, columnStatus, columnAlarmType, columnSymbolCount, columnDiscovered, columnTotalDiscovered, columnLastUpated, columnCheckInterval, columnError });
            listViewScript.Dock = DockStyle.Fill;
            listViewScript.ForeColor = Color.Black;
            listViewScript.FullRowSelect = true;
            listViewScript.Location = new Point(0, 4);
            listViewScript.Margin = new Padding(4);
            listViewScript.Name = "listViewScript";
            listViewScript.Size = new Size(975, 292);
            listViewScript.TabIndex = 0;
            listViewScript.UseCompatibleStateImageBehavior = false;
            listViewScript.View = View.Details;
            listViewScript.ColumnClick += listViewScript_ColumnClick;
            listViewScript.DoubleClick += listViewScript_DoubleClick;
            // 
            // columnScriptId
            // 
            columnScriptId.Text = "Id";
            columnScriptId.Width = 0;
            // 
            // columnScriptNo
            // 
            columnScriptNo.Text = "No";
            columnScriptNo.TextAlign = HorizontalAlignment.Right;
            // 
            // columnName
            // 
            columnName.Text = "Name";
            columnName.Width = 350;
            // 
            // columnStatus
            // 
            columnStatus.Text = "Status";
            columnStatus.TextAlign = HorizontalAlignment.Center;
            columnStatus.Width = 140;
            // 
            // columnAlarmType
            // 
            columnAlarmType.Text = "Alarm";
            columnAlarmType.TextAlign = HorizontalAlignment.Center;
            columnAlarmType.Width = 150;
            // 
            // columnSymbolCount
            // 
            columnSymbolCount.Text = "Symbol Count";
            columnSymbolCount.TextAlign = HorizontalAlignment.Right;
            columnSymbolCount.Width = 140;
            // 
            // columnDiscovered
            // 
            columnDiscovered.Text = "Discovered";
            columnDiscovered.TextAlign = HorizontalAlignment.Right;
            columnDiscovered.Width = 120;
            // 
            // columnTotalDiscovered
            // 
            columnTotalDiscovered.Text = "Total";
            columnTotalDiscovered.TextAlign = HorizontalAlignment.Right;
            columnTotalDiscovered.Width = 120;
            // 
            // columnLastUpated
            // 
            columnLastUpated.Text = "Last Updated";
            columnLastUpated.TextAlign = HorizontalAlignment.Center;
            columnLastUpated.Width = 160;
            // 
            // columnCheckInterval
            // 
            columnCheckInterval.Text = "Interval(s)";
            columnCheckInterval.TextAlign = HorizontalAlignment.Right;
            columnCheckInterval.Width = 120;
            // 
            // columnError
            // 
            columnError.Text = "Error Message";
            columnError.Width = 400;
            // 
            // panelResult
            // 
            panelResult.Controls.Add(listViewResult);
            panelResult.Controls.Add(labelStaticResult);
            panelResult.Dock = DockStyle.Fill;
            panelResult.Location = new Point(0, 336);
            panelResult.Margin = new Padding(3, 2, 3, 2);
            panelResult.Name = "panelResult";
            panelResult.Padding = new Padding(0, 4, 0, 4);
            panelResult.Size = new Size(975, 109);
            panelResult.TabIndex = 20;
            // 
            // listViewResult
            // 
            listViewResult.BackColor = Color.White;
            listViewResult.Columns.AddRange(new ColumnHeader[] { columnHeader0 });
            listViewResult.Dock = DockStyle.Fill;
            listViewResult.ForeColor = Color.Black;
            listViewResult.FullRowSelect = true;
            listViewResult.Location = new Point(0, 25);
            listViewResult.Margin = new Padding(4);
            listViewResult.Name = "listViewResult";
            listViewResult.Size = new Size(975, 80);
            listViewResult.TabIndex = 0;
            listViewResult.UseCompatibleStateImageBehavior = false;
            listViewResult.View = View.Details;
            listViewResult.ColumnClick += listViewResult_ColumnClick;
            listViewResult.DoubleClick += listViewResult_DoubleClick;
            listViewResult.MouseUp += listViewResult_MouseUp;
            // 
            // columnHeader0
            // 
            columnHeader0.Text = "Symbol";
            columnHeader0.TextAlign = HorizontalAlignment.Right;
            columnHeader0.Width = 100;
            // 
            // labelStaticResult
            // 
            labelStaticResult.AutoSize = true;
            labelStaticResult.Dock = DockStyle.Top;
            labelStaticResult.Location = new Point(0, 4);
            labelStaticResult.Margin = new Padding(2, 0, 2, 0);
            labelStaticResult.Name = "labelStaticResult";
            labelStaticResult.Padding = new Padding(0, 1, 0, 5);
            labelStaticResult.Size = new Size(98, 21);
            labelStaticResult.TabIndex = 16;
            labelStaticResult.Text = "Discovery Results";
            // 
            // timerDiscovery
            // 
            timerDiscovery.Interval = 1000;
            timerDiscovery.Tick += timerDiscovery_Tick;
            // 
            // contextMenuStripSymbolList
            // 
            contextMenuStripSymbolList.ImageScalingSize = new Size(24, 24);
            contextMenuStripSymbolList.Items.AddRange(new ToolStripItem[] { addToMarkedToolStripMenuItem });
            contextMenuStripSymbolList.Name = "contextMenuStripSymbolList";
            contextMenuStripSymbolList.Size = new Size(154, 26);
            // 
            // addToMarkedToolStripMenuItem
            // 
            addToMarkedToolStripMenuItem.Name = "addToMarkedToolStripMenuItem";
            addToMarkedToolStripMenuItem.Size = new Size(153, 22);
            addToMarkedToolStripMenuItem.Text = "&Add to Marked";
            addToMarkedToolStripMenuItem.Click += addToMarkedToolStripMenuItem_Click;
            // 
            // DiscoveryPane
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelResult);
            Controls.Add(panelDiscoveryList);
            Controls.Add(panelAction);
            Margin = new Padding(2);
            Name = "DiscoveryPane";
            Size = new Size(975, 445);
            Load += DiscoveryPane_Load;
            panelAction.ResumeLayout(false);
            panelAction.PerformLayout();
            panelDiscoveryList.ResumeLayout(false);
            panelResult.ResumeLayout(false);
            panelResult.PerformLayout();
            contextMenuStripSymbolList.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelAction;
        private Panel panelDiscoveryList;
        private Button buttonAdd;
        private Panel panelResult;
        private Button buttonStop;
        private Button buttonRun;
        private Button buttonRemove;
        private Button buttonEdit;
        private ListView listViewScript;
        private ColumnHeader columnScriptId;
        private ColumnHeader columnScriptNo;
        private ColumnHeader columnStatus;
        private ColumnHeader columnAlarmType;
        private Button buttonShowResult;
        private System.Windows.Forms.Timer timerDiscovery;
        private ColumnHeader columnName;
        private ColumnHeader columnDiscovered;
        private ColumnHeader columnLastUpated;
        private Button buttonExecute;
        private ColumnHeader columnCheckInterval;
        private Label labelStaticDiscoveryList;
        private ListView listViewResult;
        private ColumnHeader columnHeader0;
        private Label labelStaticResult;
        private Button buttonExport;
        private Button buttonImport;
        private Button buttonShowHistory;
        private ColumnHeader columnTotalDiscovered;
        private ContextMenuStrip contextMenuStripSymbolList;
        private ToolStripMenuItem addToMarkedToolStripMenuItem;
        private ColumnHeader columnSymbolCount;
        private ColumnHeader columnError;
    }
}
