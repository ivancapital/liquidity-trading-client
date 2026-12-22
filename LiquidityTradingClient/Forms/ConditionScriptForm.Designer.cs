namespace LiquidityTradingClient.Forms
{
    partial class ConditionScriptForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConditionScriptForm));
            listBoxSymbol = new ListBox();
            labelStaticSymbol = new Label();
            labelStaticScript = new Label();
            richTextBoxConditionScript = new RichTextBox();
            buttonSelectAll = new Button();
            buttonUnselectAll = new Button();
            labelStaticAlarmType = new Label();
            comboBoxAlarmType = new ComboBox();
            labelStaticName = new Label();
            textBoxName = new TextBox();
            labelStaticCheckInterval = new Label();
            textBoxCheckInterval = new TextBox();
            labelSymbolCount = new Label();
            textBoxSymbol = new TextBox();
            buttonSelect = new Button();
            panelBottom = new Panel();
            listBoxTradeType = new ListBox();
            labelStaticTradeType = new Label();
            listBoxPosition = new ListBox();
            labelStaticPositionValues = new Label();
            labelStaticDescription2 = new Label();
            labelStaticDescription = new Label();
            listBoxTimeframe = new ListBox();
            labelStaticTimeframe = new Label();
            buttonCancel = new Button();
            buttonOK = new Button();
            listBoxIndicator = new ListBox();
            labelStaticIndicators = new Label();
            listBoxValue = new ListBox();
            labelStaticValues = new Label();
            richTextBoxResultFormat = new RichTextBox();
            labelStaticResultFormat = new Label();
            comboBoxTradeType = new ComboBox();
            label1 = new Label();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // listBoxSymbol
            // 
            listBoxSymbol.FormattingEnabled = true;
            listBoxSymbol.HorizontalScrollbar = true;
            listBoxSymbol.Location = new Point(7, 102);
            listBoxSymbol.Margin = new Padding(2);
            listBoxSymbol.Name = "listBoxSymbol";
            listBoxSymbol.SelectionMode = SelectionMode.MultiSimple;
            listBoxSymbol.Size = new Size(210, 589);
            listBoxSymbol.Sorted = true;
            listBoxSymbol.TabIndex = 7;
            listBoxSymbol.SelectedIndexChanged += listBoxSymbol_SelectedIndexChanged;
            // 
            // labelStaticSymbol
            // 
            labelStaticSymbol.AutoSize = true;
            labelStaticSymbol.Location = new Point(8, 16);
            labelStaticSymbol.Margin = new Padding(2, 0, 2, 0);
            labelStaticSymbol.Name = "labelStaticSymbol";
            labelStaticSymbol.Size = new Size(166, 15);
            labelStaticSymbol.TabIndex = 4;
            labelStaticSymbol.Text = "Please select symbols to apply";
            // 
            // labelStaticScript
            // 
            labelStaticScript.AutoSize = true;
            labelStaticScript.Location = new Point(230, 46);
            labelStaticScript.Margin = new Padding(2, 0, 2, 0);
            labelStaticScript.Name = "labelStaticScript";
            labelStaticScript.Size = new Size(93, 15);
            labelStaticScript.TabIndex = 6;
            labelStaticScript.Text = "Condition Script";
            // 
            // richTextBoxConditionScript
            // 
            richTextBoxConditionScript.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBoxConditionScript.Location = new Point(230, 72);
            richTextBoxConditionScript.Margin = new Padding(2);
            richTextBoxConditionScript.Name = "richTextBoxConditionScript";
            richTextBoxConditionScript.Size = new Size(868, 211);
            richTextBoxConditionScript.TabIndex = 8;
            richTextBoxConditionScript.Text = "";
            // 
            // buttonSelectAll
            // 
            buttonSelectAll.Location = new Point(8, 41);
            buttonSelectAll.Margin = new Padding(2);
            buttonSelectAll.Name = "buttonSelectAll";
            buttonSelectAll.Size = new Size(102, 27);
            buttonSelectAll.TabIndex = 3;
            buttonSelectAll.Text = "Select All";
            buttonSelectAll.UseVisualStyleBackColor = true;
            buttonSelectAll.Click += buttonSelectAll_Click;
            // 
            // buttonUnselectAll
            // 
            buttonUnselectAll.Location = new Point(114, 41);
            buttonUnselectAll.Margin = new Padding(2);
            buttonUnselectAll.Name = "buttonUnselectAll";
            buttonUnselectAll.Size = new Size(102, 27);
            buttonUnselectAll.TabIndex = 4;
            buttonUnselectAll.Text = "Unselect All";
            buttonUnselectAll.UseVisualStyleBackColor = true;
            buttonUnselectAll.Click += buttonUnselectAll_Click;
            // 
            // labelStaticAlarmType
            // 
            labelStaticAlarmType.AutoSize = true;
            labelStaticAlarmType.Location = new Point(544, 20);
            labelStaticAlarmType.Margin = new Padding(2, 0, 2, 0);
            labelStaticAlarmType.Name = "labelStaticAlarmType";
            labelStaticAlarmType.Size = new Size(64, 15);
            labelStaticAlarmType.TabIndex = 20;
            labelStaticAlarmType.Text = "AlarmType";
            // 
            // comboBoxAlarmType
            // 
            comboBoxAlarmType.FormattingEnabled = true;
            comboBoxAlarmType.Location = new Point(615, 16);
            comboBoxAlarmType.Margin = new Padding(2);
            comboBoxAlarmType.Name = "comboBoxAlarmType";
            comboBoxAlarmType.Size = new Size(120, 23);
            comboBoxAlarmType.TabIndex = 1;
            // 
            // labelStaticName
            // 
            labelStaticName.AutoSize = true;
            labelStaticName.Location = new Point(231, 20);
            labelStaticName.Margin = new Padding(2, 0, 2, 0);
            labelStaticName.Name = "labelStaticName";
            labelStaticName.Size = new Size(39, 15);
            labelStaticName.TabIndex = 22;
            labelStaticName.Text = "Name";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(277, 16);
            textBoxName.Margin = new Padding(2);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(251, 23);
            textBoxName.TabIndex = 0;
            // 
            // labelStaticCheckInterval
            // 
            labelStaticCheckInterval.AutoSize = true;
            labelStaticCheckInterval.Location = new Point(751, 20);
            labelStaticCheckInterval.Margin = new Padding(2, 0, 2, 0);
            labelStaticCheckInterval.Name = "labelStaticCheckInterval";
            labelStaticCheckInterval.Size = new Size(59, 15);
            labelStaticCheckInterval.TabIndex = 24;
            labelStaticCheckInterval.Text = "Interval(s)";
            // 
            // textBoxCheckInterval
            // 
            textBoxCheckInterval.Location = new Point(817, 16);
            textBoxCheckInterval.Margin = new Padding(2);
            textBoxCheckInterval.Name = "textBoxCheckInterval";
            textBoxCheckInterval.Size = new Size(75, 23);
            textBoxCheckInterval.TabIndex = 2;
            textBoxCheckInterval.TextAlign = HorizontalAlignment.Right;
            // 
            // labelSymbolCount
            // 
            labelSymbolCount.AutoSize = true;
            labelSymbolCount.Location = new Point(8, 691);
            labelSymbolCount.Margin = new Padding(2, 0, 2, 0);
            labelSymbolCount.Name = "labelSymbolCount";
            labelSymbolCount.Size = new Size(0, 15);
            labelSymbolCount.TabIndex = 27;
            // 
            // textBoxSymbol
            // 
            textBoxSymbol.Location = new Point(8, 76);
            textBoxSymbol.Margin = new Padding(2);
            textBoxSymbol.Name = "textBoxSymbol";
            textBoxSymbol.Size = new Size(103, 23);
            textBoxSymbol.TabIndex = 5;
            // 
            // buttonSelect
            // 
            buttonSelect.Location = new Point(114, 71);
            buttonSelect.Margin = new Padding(2);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(102, 27);
            buttonSelect.TabIndex = 6;
            buttonSelect.Text = "Select";
            buttonSelect.UseVisualStyleBackColor = true;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(listBoxTradeType);
            panelBottom.Controls.Add(labelStaticTradeType);
            panelBottom.Controls.Add(listBoxPosition);
            panelBottom.Controls.Add(labelStaticPositionValues);
            panelBottom.Controls.Add(labelStaticDescription2);
            panelBottom.Controls.Add(labelStaticDescription);
            panelBottom.Controls.Add(listBoxTimeframe);
            panelBottom.Controls.Add(labelStaticTimeframe);
            panelBottom.Controls.Add(buttonCancel);
            panelBottom.Controls.Add(buttonOK);
            panelBottom.Controls.Add(listBoxIndicator);
            panelBottom.Controls.Add(labelStaticIndicators);
            panelBottom.Controls.Add(listBoxValue);
            panelBottom.Controls.Add(labelStaticValues);
            panelBottom.Controls.Add(richTextBoxResultFormat);
            panelBottom.Controls.Add(labelStaticResultFormat);
            panelBottom.Location = new Point(230, 283);
            panelBottom.Margin = new Padding(2);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(875, 458);
            panelBottom.TabIndex = 52;
            // 
            // listBoxTradeType
            // 
            listBoxTradeType.FormattingEnabled = true;
            listBoxTradeType.HorizontalScrollbar = true;
            listBoxTradeType.Location = new Point(752, 347);
            listBoxTradeType.Margin = new Padding(2);
            listBoxTradeType.Name = "listBoxTradeType";
            listBoxTradeType.Size = new Size(113, 64);
            listBoxTradeType.TabIndex = 66;
            listBoxTradeType.DoubleClick += listBoxTradeType_DoubleClick;
            // 
            // labelStaticTradeType
            // 
            labelStaticTradeType.AutoSize = true;
            labelStaticTradeType.Location = new Point(752, 326);
            labelStaticTradeType.Margin = new Padding(2, 0, 2, 0);
            labelStaticTradeType.Name = "labelStaticTradeType";
            labelStaticTradeType.Size = new Size(64, 15);
            labelStaticTradeType.TabIndex = 67;
            labelStaticTradeType.Text = "Trade Type";
            // 
            // listBoxPosition
            // 
            listBoxPosition.FormattingEnabled = true;
            listBoxPosition.HorizontalScrollbar = true;
            listBoxPosition.Location = new Point(1, 347);
            listBoxPosition.Margin = new Padding(2);
            listBoxPosition.Name = "listBoxPosition";
            listBoxPosition.Size = new Size(302, 64);
            listBoxPosition.TabIndex = 2;
            listBoxPosition.DoubleClick += listBoxPosition_DoubleClick;
            // 
            // labelStaticPositionValues
            // 
            labelStaticPositionValues.AutoSize = true;
            labelStaticPositionValues.Location = new Point(1, 323);
            labelStaticPositionValues.Margin = new Padding(2, 0, 2, 0);
            labelStaticPositionValues.Name = "labelStaticPositionValues";
            labelStaticPositionValues.Size = new Size(142, 15);
            labelStaticPositionValues.TabIndex = 65;
            labelStaticPositionValues.Text = "Account / Position Values";
            // 
            // labelStaticDescription2
            // 
            labelStaticDescription2.AutoSize = true;
            labelStaticDescription2.ForeColor = Color.DodgerBlue;
            labelStaticDescription2.Location = new Point(1, 4);
            labelStaticDescription2.Margin = new Padding(2, 0, 2, 0);
            labelStaticDescription2.Name = "labelStaticDescription2";
            labelStaticDescription2.Size = new Size(685, 15);
            labelStaticDescription2.TabIndex = 63;
            labelStaticDescription2.Text = "* You can define variables before condition script using @ keyword.(Variable name must not be same as function or value name.)";
            // 
            // labelStaticDescription
            // 
            labelStaticDescription.AutoSize = true;
            labelStaticDescription.ForeColor = Color.DodgerBlue;
            labelStaticDescription.Location = new Point(3, 414);
            labelStaticDescription.Margin = new Padding(2, 0, 2, 0);
            labelStaticDescription.Name = "labelStaticDescription";
            labelStaticDescription.Size = new Size(498, 15);
            labelStaticDescription.TabIndex = 62;
            labelStaticDescription.Text = "* Condition script can use javascript Math object functions. Ex. Math.abs(), Math.round(), etc.";
            // 
            // listBoxTimeframe
            // 
            listBoxTimeframe.FormattingEnabled = true;
            listBoxTimeframe.HorizontalScrollbar = true;
            listBoxTimeframe.Location = new Point(752, 212);
            listBoxTimeframe.Margin = new Padding(2);
            listBoxTimeframe.Name = "listBoxTimeframe";
            listBoxTimeframe.Size = new Size(113, 109);
            listBoxTimeframe.TabIndex = 4;
            listBoxTimeframe.DoubleClick += listBoxTimeframe_DoubleClick;
            // 
            // labelStaticTimeframe
            // 
            labelStaticTimeframe.AutoSize = true;
            labelStaticTimeframe.Location = new Point(752, 193);
            labelStaticTimeframe.Margin = new Padding(2, 0, 2, 0);
            labelStaticTimeframe.Name = "labelStaticTimeframe";
            labelStaticTimeframe.Size = new Size(70, 15);
            labelStaticTimeframe.TabIndex = 61;
            labelStaticTimeframe.Text = "Timeframes";
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(782, 421);
            buttonCancel.Margin = new Padding(2);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(84, 27);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOK
            // 
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Location = new Point(694, 421);
            buttonOK.Margin = new Padding(2);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(84, 27);
            buttonOK.TabIndex = 5;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // listBoxIndicator
            // 
            listBoxIndicator.FormattingEnabled = true;
            listBoxIndicator.HorizontalScrollbar = true;
            listBoxIndicator.Location = new Point(314, 212);
            listBoxIndicator.Margin = new Padding(2);
            listBoxIndicator.Name = "listBoxIndicator";
            listBoxIndicator.Size = new Size(428, 199);
            listBoxIndicator.TabIndex = 3;
            listBoxIndicator.DoubleClick += listBoxIndicator_DoubleClick;
            // 
            // labelStaticIndicators
            // 
            labelStaticIndicators.AutoSize = true;
            labelStaticIndicators.Location = new Point(315, 193);
            labelStaticIndicators.Margin = new Padding(2, 0, 2, 0);
            labelStaticIndicators.Name = "labelStaticIndicators";
            labelStaticIndicators.Size = new Size(59, 15);
            labelStaticIndicators.TabIndex = 60;
            labelStaticIndicators.Text = "Indicators";
            // 
            // listBoxValue
            // 
            listBoxValue.FormattingEnabled = true;
            listBoxValue.HorizontalScrollbar = true;
            listBoxValue.Location = new Point(1, 212);
            listBoxValue.Margin = new Padding(2);
            listBoxValue.Name = "listBoxValue";
            listBoxValue.Size = new Size(302, 109);
            listBoxValue.TabIndex = 1;
            listBoxValue.DoubleClick += listBoxValues_DoubleClick;
            // 
            // labelStaticValues
            // 
            labelStaticValues.AutoSize = true;
            labelStaticValues.Location = new Point(1, 193);
            labelStaticValues.Margin = new Padding(2, 0, 2, 0);
            labelStaticValues.Name = "labelStaticValues";
            labelStaticValues.Size = new Size(80, 15);
            labelStaticValues.TabIndex = 57;
            labelStaticValues.Text = "Market Values";
            // 
            // richTextBoxResultFormat
            // 
            richTextBoxResultFormat.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBoxResultFormat.Location = new Point(1, 49);
            richTextBoxResultFormat.Margin = new Padding(2);
            richTextBoxResultFormat.Name = "richTextBoxResultFormat";
            richTextBoxResultFormat.Size = new Size(868, 138);
            richTextBoxResultFormat.TabIndex = 0;
            richTextBoxResultFormat.Text = "";
            richTextBoxResultFormat.WordWrap = false;
            // 
            // labelStaticResultFormat
            // 
            labelStaticResultFormat.AutoSize = true;
            labelStaticResultFormat.Location = new Point(1, 28);
            labelStaticResultFormat.Margin = new Padding(2, 0, 2, 0);
            labelStaticResultFormat.Name = "labelStaticResultFormat";
            labelStaticResultFormat.Size = new Size(206, 15);
            labelStaticResultFormat.TabIndex = 54;
            labelStaticResultFormat.Text = "Result Column Format (JSON Format)";
            // 
            // comboBoxTradeType
            // 
            comboBoxTradeType.FormattingEnabled = true;
            comboBoxTradeType.Location = new Point(974, 16);
            comboBoxTradeType.Margin = new Padding(2);
            comboBoxTradeType.Name = "comboBoxTradeType";
            comboBoxTradeType.Size = new Size(120, 23);
            comboBoxTradeType.TabIndex = 64;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(903, 20);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 63;
            label1.Text = "Trade Type";
            // 
            // ConditionScriptForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 741);
            Controls.Add(comboBoxTradeType);
            Controls.Add(label1);
            Controls.Add(panelBottom);
            Controls.Add(buttonSelect);
            Controls.Add(textBoxSymbol);
            Controls.Add(labelSymbolCount);
            Controls.Add(textBoxCheckInterval);
            Controls.Add(labelStaticCheckInterval);
            Controls.Add(textBoxName);
            Controls.Add(labelStaticName);
            Controls.Add(comboBoxAlarmType);
            Controls.Add(labelStaticAlarmType);
            Controls.Add(buttonUnselectAll);
            Controls.Add(buttonSelectAll);
            Controls.Add(richTextBoxConditionScript);
            Controls.Add(labelStaticScript);
            Controls.Add(listBoxSymbol);
            Controls.Add(labelStaticSymbol);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "ConditionScriptForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Condition Script";
            Load += ScriptForm_Load;
            Resize += ConditionScriptForm_Resize;
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxSymbol;
        private Label labelStaticSymbol;
        private Label labelStaticScript;
        private RichTextBox richTextBoxConditionScript;
        private Button buttonSelectAll;
        private Button buttonUnselectAll;
        private Label labelStaticAlarmType;
        private ComboBox comboBoxAlarmType;
        private Label labelStaticName;
        private TextBox textBoxName;
        private Label labelStaticCheckInterval;
        private TextBox textBoxCheckInterval;
        private Label labelSymbolCount;
        private TextBox textBoxSymbol;
        private Button buttonSelect;
        private Panel panelBottom;
        private ListBox listBoxPosition;
        private Label labelStaticPositionValues;
        private Label labelStaticDescription2;
        private Label labelStaticDescription;
        private ListBox listBoxTimeframe;
        private Label labelStaticTimeframe;
        private Button buttonCancel;
        private Button buttonOK;
        private ListBox listBoxIndicator;
        private Label labelStaticIndicators;
        private ListBox listBoxValue;
        private Label labelStaticValues;
        private RichTextBox richTextBoxResultFormat;
        private Label labelStaticResultFormat;
        private ListBox listBoxTradeType;
        private Label labelStaticTradeType;
        private ComboBox comboBoxTradeType;
        private Label label1;
    }
}