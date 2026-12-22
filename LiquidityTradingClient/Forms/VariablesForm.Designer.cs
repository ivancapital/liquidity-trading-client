namespace LiquidityTradingClient.Forms
{
    partial class VariablesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VariablesForm));
            buttonCancel = new Button();
            buttonOK = new Button();
            listViewVariables = new ListView();
            columnKey = new ColumnHeader();
            columnValue = new ColumnHeader();
            labelKey = new Label();
            textBoxValue = new TextBox();
            buttonSet = new Button();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(548, 469);
            buttonCancel.Margin = new Padding(2);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(84, 27);
            buttonCancel.TabIndex = 29;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOK
            // 
            buttonOK.DialogResult = DialogResult.OK;
            buttonOK.Location = new Point(460, 469);
            buttonOK.Margin = new Padding(2);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(84, 27);
            buttonOK.TabIndex = 28;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // listViewVariables
            // 
            listViewVariables.BackColor = Color.White;
            listViewVariables.Columns.AddRange(new ColumnHeader[] { columnKey, columnValue });
            listViewVariables.ForeColor = Color.Black;
            listViewVariables.FullRowSelect = true;
            listViewVariables.Location = new Point(8, 46);
            listViewVariables.Margin = new Padding(4);
            listViewVariables.MultiSelect = false;
            listViewVariables.Name = "listViewVariables";
            listViewVariables.Size = new Size(624, 417);
            listViewVariables.TabIndex = 30;
            listViewVariables.UseCompatibleStateImageBehavior = false;
            listViewVariables.View = View.Details;
            listViewVariables.SelectedIndexChanged += listViewVariables_SelectedIndexChanged;
            // 
            // columnKey
            // 
            columnKey.Text = "Key";
            columnKey.Width = 250;
            // 
            // columnValue
            // 
            columnValue.Text = "Value";
            columnValue.Width = 350;
            // 
            // labelKey
            // 
            labelKey.AutoSize = true;
            labelKey.Location = new Point(12, 15);
            labelKey.Name = "labelKey";
            labelKey.Size = new Size(26, 15);
            labelKey.TabIndex = 31;
            labelKey.Text = "Key";
            // 
            // textBoxValue
            // 
            textBoxValue.Location = new Point(260, 12);
            textBoxValue.Name = "textBoxValue";
            textBoxValue.Size = new Size(290, 23);
            textBoxValue.TabIndex = 32;
            // 
            // buttonSet
            // 
            buttonSet.Location = new Point(556, 9);
            buttonSet.Name = "buttonSet";
            buttonSet.Size = new Size(75, 30);
            buttonSet.TabIndex = 33;
            buttonSet.Text = "Set";
            buttonSet.UseVisualStyleBackColor = true;
            buttonSet.Click += buttonSet_Click;
            // 
            // VariablesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 507);
            Controls.Add(buttonSet);
            Controls.Add(textBoxValue);
            Controls.Add(labelKey);
            Controls.Add(listViewVariables);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "VariablesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Variables Form";
            Load += VariablesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonOK;
        private ListView listViewVariables;
        private ColumnHeader columnKey;
        private ColumnHeader columnValue;
        private Label labelKey;
        private TextBox textBoxValue;
        private Button buttonSet;
    }
}