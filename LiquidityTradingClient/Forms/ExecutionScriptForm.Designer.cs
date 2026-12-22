namespace LiquidityTradingClient.Forms
{
    partial class ExecutionScriptForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExecutionScriptForm));
            richTextBoxExecutionScript = new RichTextBox();
            labelStaticExecutionScript = new Label();
            labelStaticValues = new Label();
            listBoxValue = new ListBox();
            labelStaticScriptId = new Label();
            textBoxId = new TextBox();
            buttonUnselectAll = new Button();
            buttonSelectAll = new Button();
            listBoxSymbol = new ListBox();
            labelStaticSymbol = new Label();
            textBoxCheckInterval = new TextBox();
            labelStaticCheckInterval = new Label();
            labelSymbolCount = new Label();
            buttonSelect = new Button();
            textBoxSymbol = new TextBox();
            buttonManual = new Button();
            panelBottom = new Panel();
            listBoxTradeType = new ListBox();
            labelStaticTradeType = new Label();
            listBoxLogLevel = new ListBox();
            labelStaticLogLevel = new Label();
            listBoxPosition = new ListBox();
            labelStaticPositionValues = new Label();
            listBoxOrderType = new ListBox();
            labelStaticType = new Label();
            listBoxOrderSide = new ListBox();
            labelStaticSide = new Label();
            labelStaticDescription = new Label();
            listBoxExecutiveFunction = new ListBox();
            labelStaticExecutionFunctions = new Label();
            listBoxTimeframe = new ListBox();
            labelStaticTimeframe = new Label();
            buttonCancel = new Button();
            buttonOK = new Button();
            listBoxIndicator = new ListBox();
            labelStaticIndicators = new Label();
            comboBoxAlarmType = new ComboBox();
            labelStaticAlarmType = new Label();
            buttonShowTradePane = new Button();
            comboBoxTradeType = new ComboBox();
            label1 = new Label();
            textBoxMaxErrorCount = new TextBox();
            labelStaticMaxErrorCount = new Label();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // richTextBoxExecutionScript
            // 
            richTextBoxExecutionScript.DetectUrls = false;
            richTextBoxExecutionScript.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBoxExecutionScript.ImeMode = ImeMode.NoControl;
            richTextBoxExecutionScript.Location = new Point(242, 72);
            richTextBoxExecutionScript.Margin = new Padding(2);
            richTextBoxExecutionScript.Name = "richTextBoxExecutionScript";
            richTextBoxExecutionScript.Size = new Size(856, 320);
            richTextBoxExecutionScript.TabIndex = 7;
            richTextBoxExecutionScript.Text = "// initialize parameters & variables\nfunction init\n\nend function\n\n// main function to be called at specified intervals\nfunction main\n\nend function";
            richTextBoxExecutionScript.WordWrap = false;
            // 
            // labelStaticExecutionScript
            // 
            labelStaticExecutionScript.AutoSize = true;
            labelStaticExecutionScript.Location = new Point(242, 49);
            labelStaticExecutionScript.Margin = new Padding(2, 0, 2, 0);
            labelStaticExecutionScript.Name = "labelStaticExecutionScript";
            labelStaticExecutionScript.Size = new Size(91, 15);
            labelStaticExecutionScript.TabIndex = 8;
            labelStaticExecutionScript.Text = "Execution Script";
            // 
            // labelStaticValues
            // 
            labelStaticValues.AutoSize = true;
            labelStaticValues.Location = new Point(8, 416);
            labelStaticValues.Margin = new Padding(2, 0, 2, 0);
            labelStaticValues.Name = "labelStaticValues";
            labelStaticValues.Size = new Size(80, 15);
            labelStaticValues.TabIndex = 10;
            labelStaticValues.Text = "Market Values";
            // 
            // listBoxValue
            // 
            listBoxValue.FormattingEnabled = true;
            listBoxValue.HorizontalScrollbar = true;
            listBoxValue.Location = new Point(8, 439);
            listBoxValue.Margin = new Padding(2);
            listBoxValue.Name = "listBoxValue";
            listBoxValue.Size = new Size(222, 214);
            listBoxValue.TabIndex = 9;
            listBoxValue.DoubleClick += listBoxValues_DoubleClick;
            // 
            // labelStaticScriptId
            // 
            labelStaticScriptId.AutoSize = true;
            labelStaticScriptId.Location = new Point(12, 11);
            labelStaticScriptId.Margin = new Padding(2, 0, 2, 0);
            labelStaticScriptId.Name = "labelStaticScriptId";
            labelStaticScriptId.Size = new Size(50, 15);
            labelStaticScriptId.TabIndex = 22;
            labelStaticScriptId.Text = "ScriptId:";
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(66, 8);
            textBoxId.Margin = new Padding(2);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(220, 23);
            textBoxId.TabIndex = 0;
            // 
            // buttonUnselectAll
            // 
            buttonUnselectAll.Location = new Point(122, 72);
            buttonUnselectAll.Margin = new Padding(2);
            buttonUnselectAll.Name = "buttonUnselectAll";
            buttonUnselectAll.Size = new Size(106, 27);
            buttonUnselectAll.TabIndex = 3;
            buttonUnselectAll.Text = "Unselect All";
            buttonUnselectAll.UseVisualStyleBackColor = true;
            buttonUnselectAll.Click += buttonUnselectAll_Click;
            // 
            // buttonSelectAll
            // 
            buttonSelectAll.Location = new Point(12, 71);
            buttonSelectAll.Margin = new Padding(2);
            buttonSelectAll.Name = "buttonSelectAll";
            buttonSelectAll.Size = new Size(106, 27);
            buttonSelectAll.TabIndex = 2;
            buttonSelectAll.Text = "Select All";
            buttonSelectAll.UseVisualStyleBackColor = true;
            buttonSelectAll.Click += buttonSelectAll_Click;
            // 
            // listBoxSymbol
            // 
            listBoxSymbol.FormattingEnabled = true;
            listBoxSymbol.HorizontalScrollbar = true;
            listBoxSymbol.Location = new Point(10, 132);
            listBoxSymbol.Margin = new Padding(2);
            listBoxSymbol.Name = "listBoxSymbol";
            listBoxSymbol.SelectionMode = SelectionMode.MultiSimple;
            listBoxSymbol.Size = new Size(220, 259);
            listBoxSymbol.Sorted = true;
            listBoxSymbol.TabIndex = 6;
            listBoxSymbol.SelectedIndexChanged += listBoxSymbol_SelectedIndexChanged;
            // 
            // labelStaticSymbol
            // 
            labelStaticSymbol.AutoSize = true;
            labelStaticSymbol.Location = new Point(12, 47);
            labelStaticSymbol.Margin = new Padding(2, 0, 2, 0);
            labelStaticSymbol.Name = "labelStaticSymbol";
            labelStaticSymbol.Size = new Size(166, 15);
            labelStaticSymbol.TabIndex = 35;
            labelStaticSymbol.Text = "Please select symbols to apply";
            // 
            // textBoxCheckInterval
            // 
            textBoxCheckInterval.Location = new Point(360, 8);
            textBoxCheckInterval.Margin = new Padding(2);
            textBoxCheckInterval.Name = "textBoxCheckInterval";
            textBoxCheckInterval.Size = new Size(50, 23);
            textBoxCheckInterval.TabIndex = 1;
            textBoxCheckInterval.Text = "10";
            textBoxCheckInterval.TextAlign = HorizontalAlignment.Right;
            // 
            // labelStaticCheckInterval
            // 
            labelStaticCheckInterval.AutoSize = true;
            labelStaticCheckInterval.Location = new Point(297, 11);
            labelStaticCheckInterval.Margin = new Padding(2, 0, 2, 0);
            labelStaticCheckInterval.Name = "labelStaticCheckInterval";
            labelStaticCheckInterval.Size = new Size(59, 15);
            labelStaticCheckInterval.TabIndex = 38;
            labelStaticCheckInterval.Text = "Interval(s)";
            // 
            // labelSymbolCount
            // 
            labelSymbolCount.AutoSize = true;
            labelSymbolCount.Location = new Point(11, 392);
            labelSymbolCount.Margin = new Padding(2, 0, 2, 0);
            labelSymbolCount.Name = "labelSymbolCount";
            labelSymbolCount.Size = new Size(0, 15);
            labelSymbolCount.TabIndex = 47;
            // 
            // buttonSelect
            // 
            buttonSelect.Location = new Point(122, 102);
            buttonSelect.Margin = new Padding(2);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(106, 27);
            buttonSelect.TabIndex = 5;
            buttonSelect.Text = "Select";
            buttonSelect.UseVisualStyleBackColor = true;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // textBoxSymbol
            // 
            textBoxSymbol.Location = new Point(12, 104);
            textBoxSymbol.Margin = new Padding(2);
            textBoxSymbol.Name = "textBoxSymbol";
            textBoxSymbol.Size = new Size(108, 23);
            textBoxSymbol.TabIndex = 4;
            // 
            // buttonManual
            // 
            buttonManual.Enabled = false;
            buttonManual.Location = new Point(1004, 37);
            buttonManual.Margin = new Padding(2);
            buttonManual.Name = "buttonManual";
            buttonManual.Size = new Size(90, 27);
            buttonManual.TabIndex = 8;
            buttonManual.Text = "Manual";
            buttonManual.UseVisualStyleBackColor = true;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(listBoxTradeType);
            panelBottom.Controls.Add(labelStaticTradeType);
            panelBottom.Controls.Add(listBoxLogLevel);
            panelBottom.Controls.Add(labelStaticLogLevel);
            panelBottom.Controls.Add(listBoxPosition);
            panelBottom.Controls.Add(labelStaticPositionValues);
            panelBottom.Controls.Add(listBoxOrderType);
            panelBottom.Controls.Add(labelStaticType);
            panelBottom.Controls.Add(listBoxOrderSide);
            panelBottom.Controls.Add(labelStaticSide);
            panelBottom.Controls.Add(labelStaticDescription);
            panelBottom.Controls.Add(listBoxExecutiveFunction);
            panelBottom.Controls.Add(labelStaticExecutionFunctions);
            panelBottom.Controls.Add(listBoxTimeframe);
            panelBottom.Controls.Add(labelStaticTimeframe);
            panelBottom.Controls.Add(buttonCancel);
            panelBottom.Controls.Add(buttonOK);
            panelBottom.Controls.Add(listBoxIndicator);
            panelBottom.Controls.Add(labelStaticIndicators);
            panelBottom.Location = new Point(242, 410);
            panelBottom.Margin = new Padding(2);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(863, 301);
            panelBottom.TabIndex = 55;
            // 
            // listBoxTradeType
            // 
            listBoxTradeType.FormattingEnabled = true;
            listBoxTradeType.HorizontalScrollbar = true;
            listBoxTradeType.Location = new Point(427, 206);
            listBoxTradeType.Margin = new Padding(2);
            listBoxTradeType.Name = "listBoxTradeType";
            listBoxTradeType.Size = new Size(138, 49);
            listBoxTradeType.TabIndex = 69;
            listBoxTradeType.DoubleClick += listBoxTradeType_DoubleClick;
            // 
            // labelStaticTradeType
            // 
            labelStaticTradeType.AutoSize = true;
            labelStaticTradeType.Location = new Point(426, 185);
            labelStaticTradeType.Margin = new Padding(2, 0, 2, 0);
            labelStaticTradeType.Name = "labelStaticTradeType";
            labelStaticTradeType.Size = new Size(64, 15);
            labelStaticTradeType.TabIndex = 70;
            labelStaticTradeType.Text = "Trade Type";
            // 
            // listBoxLogLevel
            // 
            listBoxLogLevel.FormattingEnabled = true;
            listBoxLogLevel.HorizontalScrollbar = true;
            listBoxLogLevel.Location = new Point(300, 176);
            listBoxLogLevel.Margin = new Padding(2);
            listBoxLogLevel.Name = "listBoxLogLevel";
            listBoxLogLevel.Size = new Size(115, 79);
            listBoxLogLevel.TabIndex = 3;
            listBoxLogLevel.DoubleClick += listBoxLogLevel_DoubleClick;
            // 
            // labelStaticLogLevel
            // 
            labelStaticLogLevel.AutoSize = true;
            labelStaticLogLevel.Location = new Point(300, 155);
            labelStaticLogLevel.Margin = new Padding(2, 0, 2, 0);
            labelStaticLogLevel.Name = "labelStaticLogLevel";
            labelStaticLogLevel.Size = new Size(57, 15);
            labelStaticLogLevel.TabIndex = 68;
            labelStaticLogLevel.Text = "Log Level";
            // 
            // listBoxPosition
            // 
            listBoxPosition.FormattingEnabled = true;
            listBoxPosition.HorizontalScrollbar = true;
            listBoxPosition.Location = new Point(2, 176);
            listBoxPosition.Margin = new Padding(2);
            listBoxPosition.Name = "listBoxPosition";
            listBoxPosition.Size = new Size(285, 79);
            listBoxPosition.TabIndex = 1;
            listBoxPosition.DoubleClick += listBoxPosition_DoubleClick;
            // 
            // labelStaticPositionValues
            // 
            labelStaticPositionValues.AutoSize = true;
            labelStaticPositionValues.Location = new Point(2, 153);
            labelStaticPositionValues.Margin = new Padding(2, 0, 2, 0);
            labelStaticPositionValues.Name = "labelStaticPositionValues";
            labelStaticPositionValues.Size = new Size(142, 15);
            labelStaticPositionValues.TabIndex = 66;
            labelStaticPositionValues.Text = "Account / Position Values";
            // 
            // listBoxOrderType
            // 
            listBoxOrderType.FormattingEnabled = true;
            listBoxOrderType.HorizontalScrollbar = true;
            listBoxOrderType.Location = new Point(427, 116);
            listBoxOrderType.Margin = new Padding(2);
            listBoxOrderType.Name = "listBoxOrderType";
            listBoxOrderType.Size = new Size(138, 64);
            listBoxOrderType.TabIndex = 5;
            listBoxOrderType.DoubleClick += listBoxOrderType_DoubleClick;
            // 
            // labelStaticType
            // 
            labelStaticType.AutoSize = true;
            labelStaticType.Location = new Point(426, 95);
            labelStaticType.Margin = new Padding(2, 0, 2, 0);
            labelStaticType.Name = "labelStaticType";
            labelStaticType.Size = new Size(65, 15);
            labelStaticType.TabIndex = 64;
            labelStaticType.Text = "Order Type";
            // 
            // listBoxOrderSide
            // 
            listBoxOrderSide.FormattingEnabled = true;
            listBoxOrderSide.HorizontalScrollbar = true;
            listBoxOrderSide.Location = new Point(427, 39);
            listBoxOrderSide.Margin = new Padding(2);
            listBoxOrderSide.Name = "listBoxOrderSide";
            listBoxOrderSide.Size = new Size(138, 49);
            listBoxOrderSide.TabIndex = 4;
            listBoxOrderSide.DoubleClick += listBoxOrderSide_DoubleClick;
            // 
            // labelStaticSide
            // 
            labelStaticSide.AutoSize = true;
            labelStaticSide.Location = new Point(426, 18);
            labelStaticSide.Margin = new Padding(2, 0, 2, 0);
            labelStaticSide.Name = "labelStaticSide";
            labelStaticSide.Size = new Size(62, 15);
            labelStaticSide.TabIndex = 62;
            labelStaticSide.Text = "Order Side";
            // 
            // labelStaticDescription
            // 
            labelStaticDescription.AutoSize = true;
            labelStaticDescription.ForeColor = Color.DodgerBlue;
            labelStaticDescription.Location = new Point(2, 261);
            labelStaticDescription.Margin = new Padding(2, 0, 2, 0);
            labelStaticDescription.Name = "labelStaticDescription";
            labelStaticDescription.Size = new Size(498, 15);
            labelStaticDescription.TabIndex = 60;
            labelStaticDescription.Text = "* Condition script can use javascript Math object functions. Ex. Math.abs(), Math.round(), etc.";
            // 
            // listBoxExecutiveFunction
            // 
            listBoxExecutiveFunction.FormattingEnabled = true;
            listBoxExecutiveFunction.HorizontalScrollbar = true;
            listBoxExecutiveFunction.Location = new Point(575, 41);
            listBoxExecutiveFunction.Margin = new Padding(2);
            listBoxExecutiveFunction.Name = "listBoxExecutiveFunction";
            listBoxExecutiveFunction.Size = new Size(281, 214);
            listBoxExecutiveFunction.TabIndex = 6;
            listBoxExecutiveFunction.DoubleClick += listBoxExecutiveFunction_DoubleClick;
            // 
            // labelStaticExecutionFunctions
            // 
            labelStaticExecutionFunctions.AutoSize = true;
            labelStaticExecutionFunctions.Location = new Point(575, 16);
            labelStaticExecutionFunctions.Margin = new Padding(2, 0, 2, 0);
            labelStaticExecutionFunctions.Name = "labelStaticExecutionFunctions";
            labelStaticExecutionFunctions.Size = new Size(111, 15);
            labelStaticExecutionFunctions.TabIndex = 59;
            labelStaticExecutionFunctions.Text = "Executive Functions";
            // 
            // listBoxTimeframe
            // 
            listBoxTimeframe.FormattingEnabled = true;
            listBoxTimeframe.HorizontalScrollbar = true;
            listBoxTimeframe.Location = new Point(300, 39);
            listBoxTimeframe.Margin = new Padding(2);
            listBoxTimeframe.Name = "listBoxTimeframe";
            listBoxTimeframe.Size = new Size(115, 109);
            listBoxTimeframe.TabIndex = 2;
            listBoxTimeframe.DoubleClick += listBoxTimeframe_DoubleClick;
            // 
            // labelStaticTimeframe
            // 
            labelStaticTimeframe.AutoSize = true;
            labelStaticTimeframe.Location = new Point(300, 16);
            labelStaticTimeframe.Margin = new Padding(2, 0, 2, 0);
            labelStaticTimeframe.Name = "labelStaticTimeframe";
            labelStaticTimeframe.Size = new Size(70, 15);
            labelStaticTimeframe.TabIndex = 58;
            labelStaticTimeframe.Text = "Timeframes";
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(771, 270);
            buttonCancel.Margin = new Padding(2);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(84, 27);
            buttonCancel.TabIndex = 8;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOK
            // 
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Location = new Point(682, 270);
            buttonOK.Margin = new Padding(2);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(84, 27);
            buttonOK.TabIndex = 7;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // listBoxIndicator
            // 
            listBoxIndicator.FormattingEnabled = true;
            listBoxIndicator.HorizontalScrollbar = true;
            listBoxIndicator.Location = new Point(2, 39);
            listBoxIndicator.Margin = new Padding(2);
            listBoxIndicator.Name = "listBoxIndicator";
            listBoxIndicator.Size = new Size(285, 109);
            listBoxIndicator.TabIndex = 0;
            listBoxIndicator.DoubleClick += listBoxIndicator_DoubleClick;
            // 
            // labelStaticIndicators
            // 
            labelStaticIndicators.AutoSize = true;
            labelStaticIndicators.Location = new Point(2, 16);
            labelStaticIndicators.Margin = new Padding(2, 0, 2, 0);
            labelStaticIndicators.Name = "labelStaticIndicators";
            labelStaticIndicators.Size = new Size(59, 15);
            labelStaticIndicators.TabIndex = 55;
            labelStaticIndicators.Text = "Indicators";
            // 
            // comboBoxAlarmType
            // 
            comboBoxAlarmType.FormattingEnabled = true;
            comboBoxAlarmType.Location = new Point(494, 8);
            comboBoxAlarmType.Margin = new Padding(2);
            comboBoxAlarmType.Name = "comboBoxAlarmType";
            comboBoxAlarmType.Size = new Size(120, 23);
            comboBoxAlarmType.TabIndex = 56;
            // 
            // labelStaticAlarmType
            // 
            labelStaticAlarmType.AutoSize = true;
            labelStaticAlarmType.Location = new Point(426, 11);
            labelStaticAlarmType.Margin = new Padding(2, 0, 2, 0);
            labelStaticAlarmType.Name = "labelStaticAlarmType";
            labelStaticAlarmType.Size = new Size(64, 15);
            labelStaticAlarmType.TabIndex = 57;
            labelStaticAlarmType.Text = "AlarmType";
            // 
            // buttonShowTradePane
            // 
            buttonShowTradePane.Location = new Point(894, 37);
            buttonShowTradePane.Margin = new Padding(2);
            buttonShowTradePane.Name = "buttonShowTradePane";
            buttonShowTradePane.Size = new Size(106, 27);
            buttonShowTradePane.TabIndex = 58;
            buttonShowTradePane.Text = "Show Trade Pane";
            buttonShowTradePane.UseVisualStyleBackColor = true;
            buttonShowTradePane.Click += buttonShowTradePane_Click;
            // 
            // comboBoxTradeType
            // 
            comboBoxTradeType.FormattingEnabled = true;
            comboBoxTradeType.Location = new Point(703, 8);
            comboBoxTradeType.Margin = new Padding(2);
            comboBoxTradeType.Name = "comboBoxTradeType";
            comboBoxTradeType.Size = new Size(120, 23);
            comboBoxTradeType.TabIndex = 62;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(632, 11);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 60;
            label1.Text = "Trade Type";
            // 
            // textBoxMaxErrorCount
            // 
            textBoxMaxErrorCount.Location = new Point(934, 8);
            textBoxMaxErrorCount.Margin = new Padding(2);
            textBoxMaxErrorCount.Name = "textBoxMaxErrorCount";
            textBoxMaxErrorCount.Size = new Size(60, 23);
            textBoxMaxErrorCount.TabIndex = 63;
            textBoxMaxErrorCount.Text = "0";
            textBoxMaxErrorCount.TextAlign = HorizontalAlignment.Right;
            // 
            // labelStaticMaxErrorCount
            // 
            labelStaticMaxErrorCount.AutoSize = true;
            labelStaticMaxErrorCount.Location = new Point(837, 11);
            labelStaticMaxErrorCount.Margin = new Padding(2, 0, 2, 0);
            labelStaticMaxErrorCount.Name = "labelStaticMaxErrorCount";
            labelStaticMaxErrorCount.Size = new Size(93, 15);
            labelStaticMaxErrorCount.TabIndex = 64;
            labelStaticMaxErrorCount.Text = "Max Error Count";
            // 
            // ExecutionScriptForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 716);
            Controls.Add(textBoxMaxErrorCount);
            Controls.Add(labelStaticMaxErrorCount);
            Controls.Add(comboBoxTradeType);
            Controls.Add(label1);
            Controls.Add(buttonShowTradePane);
            Controls.Add(comboBoxAlarmType);
            Controls.Add(labelStaticAlarmType);
            Controls.Add(panelBottom);
            Controls.Add(buttonManual);
            Controls.Add(buttonSelect);
            Controls.Add(textBoxSymbol);
            Controls.Add(labelSymbolCount);
            Controls.Add(textBoxCheckInterval);
            Controls.Add(labelStaticCheckInterval);
            Controls.Add(buttonUnselectAll);
            Controls.Add(buttonSelectAll);
            Controls.Add(listBoxSymbol);
            Controls.Add(labelStaticSymbol);
            Controls.Add(textBoxId);
            Controls.Add(labelStaticScriptId);
            Controls.Add(listBoxValue);
            Controls.Add(labelStaticValues);
            Controls.Add(richTextBoxExecutionScript);
            Controls.Add(labelStaticExecutionScript);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "ExecutionScriptForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Execution Script";
            Load += ScriptForm_Load;
            Resize += ExecutionScriptForm_Resize;
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private RichTextBox richTextBoxExecutionScript;
        private Label labelStaticExecutionScript;
        private Label labelStaticValues;
        private ListBox listBoxValue;
        private Label labelStaticScriptId;
        private TextBox textBoxId;
        private Button buttonUnselectAll;
        private Button buttonSelectAll;
        private ListBox listBoxSymbol;
        private Label labelStaticSymbol;
        private TextBox textBoxCheckInterval;
        private Label labelStaticCheckInterval;
        private Label labelSymbolCount;
        private Button buttonSelect;
        private TextBox textBoxSymbol;
        private Button buttonManual;
        private Panel panelBottom;
        private ListBox listBoxLogLevel;
        private Label labelStaticLogLevel;
        private ListBox listBoxPosition;
        private Label labelStaticPositionValues;
        private ListBox listBoxOrderType;
        private Label labelStaticType;
        private ListBox listBoxOrderSide;
        private Label labelStaticSide;
        private Label labelStaticDescription;
        private ListBox listBoxExecutiveFunction;
        private Label labelStaticExecutionFunctions;
        private ListBox listBoxTimeframe;
        private Label labelStaticTimeframe;
        private Button buttonCancel;
        private Button buttonOK;
        private ListBox listBoxIndicator;
        private Label labelStaticIndicators;
        private ListBox listBoxTradeType;
        private Label labelStaticTradeType;
        private ComboBox comboBoxAlarmType;
        private Label labelStaticAlarmType;
        private Button buttonShowTradePane;
        private ComboBox comboBoxTradeType;
        private Label label1;
        private TextBox textBoxMaxErrorCount;
        private Label labelStaticMaxErrorCount;
    }
}