namespace LiquidityTradingClient.Containers.Symbol
{
    partial class SymbolListPane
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
            panelSearch = new Panel();
            textBoxSearch = new TextBox();
            buttonClear = new Button();
            panelFilter = new Panel();
            radioButtonEndWith = new RadioButton();
            radioButtonStartWith = new RadioButton();
            radioButtonNone = new RadioButton();
            tabControlSymbol = new TabControl();
            tabPageAll = new TabPage();
            listViewSymbolAll = new ListView();
            columnIndex = new ColumnHeader();
            columnSymbol = new ColumnHeader();
            columnPrice = new ColumnHeader();
            columnNVOI = new ColumnHeader();
            columnDays = new ColumnHeader();
            tabPageFavorites = new TabPage();
            listViewFavoritesSymbol = new ListView();
            columnIndex2 = new ColumnHeader();
            columnSymbol2 = new ColumnHeader();
            columnNVOI2 = new ColumnHeader();
            columnDays2 = new ColumnHeader();
            tabPageMarked = new TabPage();
            listViewMarked = new ListView();
            columnIndex3 = new ColumnHeader();
            columnSymbol3 = new ColumnHeader();
            columnNote = new ColumnHeader();
            contextMenuStripSymbolList = new ContextMenuStrip(components);
            addToFavoritesToolStripMenuItem = new ToolStripMenuItem();
            removeFromFavoritesToolStripMenuItem = new ToolStripMenuItem();
            addToMarkedToolStripMenuItem = new ToolStripMenuItem();
            removeFromMarkedToolStripMenuItem = new ToolStripMenuItem();
            setSymbolsToDiscoveryScriptToolStripMenuItem = new ToolStripMenuItem();
            addSymbolsToDiscoveryScriptToolStripMenuItem = new ToolStripMenuItem();
            removeSymbolsFromDiscoveryScriptToolStripMenuItem = new ToolStripMenuItem();
            panelSearch.SuspendLayout();
            panelFilter.SuspendLayout();
            tabControlSymbol.SuspendLayout();
            tabPageAll.SuspendLayout();
            tabPageFavorites.SuspendLayout();
            tabPageMarked.SuspendLayout();
            contextMenuStripSymbolList.SuspendLayout();
            SuspendLayout();
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(textBoxSearch);
            panelSearch.Controls.Add(buttonClear);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 0);
            panelSearch.Margin = new Padding(3, 2, 3, 2);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(0, 4, 0, 0);
            panelSearch.Size = new Size(280, 29);
            panelSearch.TabIndex = 14;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Dock = DockStyle.Fill;
            textBoxSearch.Font = new Font("Segoe UI", 10.2F);
            textBoxSearch.Location = new Point(0, 4);
            textBoxSearch.Margin = new Padding(3, 2, 3, 2);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search";
            textBoxSearch.Size = new Size(253, 26);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // buttonClear
            // 
            buttonClear.BackColor = Color.DodgerBlue;
            buttonClear.Dock = DockStyle.Right;
            buttonClear.FlatAppearance.BorderSize = 0;
            buttonClear.FlatAppearance.MouseDownBackColor = Color.CornflowerBlue;
            buttonClear.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue;
            buttonClear.FlatStyle = FlatStyle.Flat;
            buttonClear.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonClear.ForeColor = Color.White;
            buttonClear.Location = new Point(253, 4);
            buttonClear.Name = "buttonClear";
            buttonClear.Padding = new Padding(4, 0, 0, 0);
            buttonClear.Size = new Size(27, 25);
            buttonClear.TabIndex = 2;
            buttonClear.Text = "🗙";
            buttonClear.TextAlign = ContentAlignment.TopCenter;
            buttonClear.UseVisualStyleBackColor = false;
            buttonClear.Click += buttonClear_Click;
            // 
            // panelFilter
            // 
            panelFilter.Controls.Add(radioButtonEndWith);
            panelFilter.Controls.Add(radioButtonStartWith);
            panelFilter.Controls.Add(radioButtonNone);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(0, 29);
            panelFilter.Margin = new Padding(3, 2, 3, 2);
            panelFilter.Name = "panelFilter";
            panelFilter.Padding = new Padding(0, 4, 0, 4);
            panelFilter.Size = new Size(280, 30);
            panelFilter.TabIndex = 15;
            // 
            // radioButtonEndWith
            // 
            radioButtonEndWith.AutoSize = true;
            radioButtonEndWith.Location = new Point(175, 10);
            radioButtonEndWith.Margin = new Padding(3, 2, 3, 2);
            radioButtonEndWith.Name = "radioButtonEndWith";
            radioButtonEndWith.Size = new Size(78, 19);
            radioButtonEndWith.TabIndex = 5;
            radioButtonEndWith.Text = "Ends With";
            radioButtonEndWith.UseVisualStyleBackColor = true;
            radioButtonEndWith.CheckedChanged += radioButtonEndWith_CheckedChanged;
            // 
            // radioButtonStartWith
            // 
            radioButtonStartWith.AutoSize = true;
            radioButtonStartWith.Location = new Point(83, 10);
            radioButtonStartWith.Margin = new Padding(3, 2, 3, 2);
            radioButtonStartWith.Name = "radioButtonStartWith";
            radioButtonStartWith.Size = new Size(82, 19);
            radioButtonStartWith.TabIndex = 4;
            radioButtonStartWith.Text = "Starts With";
            radioButtonStartWith.UseVisualStyleBackColor = true;
            radioButtonStartWith.CheckedChanged += radioButtonStartWith_CheckedChanged;
            // 
            // radioButtonNone
            // 
            radioButtonNone.AutoSize = true;
            radioButtonNone.Checked = true;
            radioButtonNone.Location = new Point(4, 10);
            radioButtonNone.Margin = new Padding(3, 2, 3, 2);
            radioButtonNone.Name = "radioButtonNone";
            radioButtonNone.Size = new Size(72, 19);
            radioButtonNone.TabIndex = 3;
            radioButtonNone.TabStop = true;
            radioButtonNone.Text = "Contains";
            radioButtonNone.UseVisualStyleBackColor = true;
            radioButtonNone.CheckedChanged += radioButtonNone_CheckedChanged;
            // 
            // tabControlSymbol
            // 
            tabControlSymbol.Controls.Add(tabPageAll);
            tabControlSymbol.Controls.Add(tabPageFavorites);
            tabControlSymbol.Controls.Add(tabPageMarked);
            tabControlSymbol.Dock = DockStyle.Fill;
            tabControlSymbol.Location = new Point(0, 59);
            tabControlSymbol.Margin = new Padding(2);
            tabControlSymbol.Name = "tabControlSymbol";
            tabControlSymbol.SelectedIndex = 0;
            tabControlSymbol.Size = new Size(280, 385);
            tabControlSymbol.TabIndex = 18;
            // 
            // tabPageAll
            // 
            tabPageAll.Controls.Add(listViewSymbolAll);
            tabPageAll.Location = new Point(4, 24);
            tabPageAll.Margin = new Padding(2);
            tabPageAll.Name = "tabPageAll";
            tabPageAll.Padding = new Padding(2);
            tabPageAll.Size = new Size(272, 357);
            tabPageAll.TabIndex = 0;
            tabPageAll.Text = "All";
            tabPageAll.UseVisualStyleBackColor = true;
            // 
            // listViewSymbolAll
            // 
            listViewSymbolAll.BackColor = Color.White;
            listViewSymbolAll.Columns.AddRange(new ColumnHeader[] { columnIndex, columnSymbol, columnPrice, columnNVOI, columnDays });
            listViewSymbolAll.Dock = DockStyle.Fill;
            listViewSymbolAll.ForeColor = Color.Black;
            listViewSymbolAll.FullRowSelect = true;
            listViewSymbolAll.Location = new Point(2, 2);
            listViewSymbolAll.Margin = new Padding(4);
            listViewSymbolAll.Name = "listViewSymbolAll";
            listViewSymbolAll.Size = new Size(268, 353);
            listViewSymbolAll.TabIndex = 13;
            listViewSymbolAll.UseCompatibleStateImageBehavior = false;
            listViewSymbolAll.View = View.Details;
            listViewSymbolAll.ColumnClick += listViewSymbolAll_ColumnClick;
            listViewSymbolAll.MouseDoubleClick += listViewSymbolAll_MouseDoubleClick;
            listViewSymbolAll.MouseUp += listViewSymbolAll_MouseUp;
            // 
            // columnIndex
            // 
            columnIndex.Width = 0;
            // 
            // columnSymbol
            // 
            columnSymbol.Text = "Symbol";
            columnSymbol.Width = 80;
            // 
            // columnPrice
            // 
            columnPrice.Text = "Price";
            columnPrice.TextAlign = HorizontalAlignment.Right;
            columnPrice.Width = 65;
            // 
            // columnNVOI
            // 
            columnNVOI.Text = "N.V(M)";
            columnNVOI.TextAlign = HorizontalAlignment.Right;
            // 
            // columnDays
            // 
            columnDays.Text = "Days";
            columnDays.TextAlign = HorizontalAlignment.Right;
            columnDays.Width = 40;
            // 
            // tabPageFavorites
            // 
            tabPageFavorites.Controls.Add(listViewFavoritesSymbol);
            tabPageFavorites.Location = new Point(4, 24);
            tabPageFavorites.Margin = new Padding(2);
            tabPageFavorites.Name = "tabPageFavorites";
            tabPageFavorites.Padding = new Padding(2);
            tabPageFavorites.Size = new Size(272, 357);
            tabPageFavorites.TabIndex = 1;
            tabPageFavorites.Text = "Favorites";
            tabPageFavorites.UseVisualStyleBackColor = true;
            // 
            // listViewFavoritesSymbol
            // 
            listViewFavoritesSymbol.BackColor = Color.White;
            listViewFavoritesSymbol.Columns.AddRange(new ColumnHeader[] { columnIndex2, columnSymbol2, columnNVOI2, columnDays2 });
            listViewFavoritesSymbol.Dock = DockStyle.Fill;
            listViewFavoritesSymbol.ForeColor = Color.Black;
            listViewFavoritesSymbol.FullRowSelect = true;
            listViewFavoritesSymbol.Location = new Point(2, 2);
            listViewFavoritesSymbol.Margin = new Padding(4);
            listViewFavoritesSymbol.Name = "listViewFavoritesSymbol";
            listViewFavoritesSymbol.Size = new Size(268, 353);
            listViewFavoritesSymbol.TabIndex = 14;
            listViewFavoritesSymbol.UseCompatibleStateImageBehavior = false;
            listViewFavoritesSymbol.View = View.Details;
            listViewFavoritesSymbol.ColumnClick += listViewFavoritesSymbol_ColumnClick;
            listViewFavoritesSymbol.MouseDoubleClick += listViewFavoritesSymbol_MouseDoubleClick;
            listViewFavoritesSymbol.MouseUp += listViewSymbolAddToFavorites_MouseUp;
            // 
            // columnIndex2
            // 
            columnIndex2.Width = 0;
            // 
            // columnSymbol2
            // 
            columnSymbol2.Text = "Symbol";
            columnSymbol2.Width = 100;
            // 
            // columnNVOI2
            // 
            columnNVOI2.Text = "N.V (M)";
            columnNVOI2.TextAlign = HorizontalAlignment.Right;
            columnNVOI2.Width = 80;
            // 
            // columnDays2
            // 
            columnDays2.Text = "Days";
            columnDays2.TextAlign = HorizontalAlignment.Right;
            // 
            // tabPageMarked
            // 
            tabPageMarked.Controls.Add(listViewMarked);
            tabPageMarked.Location = new Point(4, 24);
            tabPageMarked.Margin = new Padding(2);
            tabPageMarked.Name = "tabPageMarked";
            tabPageMarked.Size = new Size(272, 357);
            tabPageMarked.TabIndex = 2;
            tabPageMarked.Text = "Marked";
            tabPageMarked.UseVisualStyleBackColor = true;
            // 
            // listViewMarked
            // 
            listViewMarked.BackColor = Color.White;
            listViewMarked.Columns.AddRange(new ColumnHeader[] { columnIndex3, columnSymbol3, columnNote });
            listViewMarked.Dock = DockStyle.Fill;
            listViewMarked.ForeColor = Color.Black;
            listViewMarked.FullRowSelect = true;
            listViewMarked.Location = new Point(0, 0);
            listViewMarked.Margin = new Padding(4);
            listViewMarked.Name = "listViewMarked";
            listViewMarked.Size = new Size(272, 357);
            listViewMarked.TabIndex = 14;
            listViewMarked.UseCompatibleStateImageBehavior = false;
            listViewMarked.View = View.Details;
            listViewMarked.ColumnClick += listViewMarked_ColumnClick;
            listViewMarked.MouseDoubleClick += listViewMarked_MouseDoubleClick;
            listViewMarked.MouseUp += listViewMarked_MouseUp;
            // 
            // columnIndex3
            // 
            columnIndex3.Width = 0;
            // 
            // columnSymbol3
            // 
            columnSymbol3.Text = "Symbol";
            columnSymbol3.Width = 140;
            // 
            // columnNote
            // 
            columnNote.Text = "Note";
            columnNote.Width = 120;
            // 
            // contextMenuStripSymbolList
            // 
            contextMenuStripSymbolList.ImageScalingSize = new Size(24, 24);
            contextMenuStripSymbolList.Items.AddRange(new ToolStripItem[] { addToFavoritesToolStripMenuItem, removeFromFavoritesToolStripMenuItem, addToMarkedToolStripMenuItem, removeFromMarkedToolStripMenuItem, setSymbolsToDiscoveryScriptToolStripMenuItem, addSymbolsToDiscoveryScriptToolStripMenuItem, removeSymbolsFromDiscoveryScriptToolStripMenuItem });
            contextMenuStripSymbolList.Name = "contextMenuStripSymbolList";
            contextMenuStripSymbolList.Size = new Size(282, 158);
            // 
            // addToFavoritesToolStripMenuItem
            // 
            addToFavoritesToolStripMenuItem.Name = "addToFavoritesToolStripMenuItem";
            addToFavoritesToolStripMenuItem.Size = new Size(281, 22);
            addToFavoritesToolStripMenuItem.Text = "&Add to Favorites";
            addToFavoritesToolStripMenuItem.Click += addToFavoritesToolStripMenuItem_Click;
            // 
            // removeFromFavoritesToolStripMenuItem
            // 
            removeFromFavoritesToolStripMenuItem.Name = "removeFromFavoritesToolStripMenuItem";
            removeFromFavoritesToolStripMenuItem.Size = new Size(281, 22);
            removeFromFavoritesToolStripMenuItem.Text = "&Remove from Favorites";
            removeFromFavoritesToolStripMenuItem.Click += removeFromFavoritesToolStripMenuItem_Click;
            // 
            // addToMarkedToolStripMenuItem
            // 
            addToMarkedToolStripMenuItem.Name = "addToMarkedToolStripMenuItem";
            addToMarkedToolStripMenuItem.Size = new Size(281, 22);
            addToMarkedToolStripMenuItem.Text = "&Add to Marked";
            addToMarkedToolStripMenuItem.Click += addToMarkedToolStripMenuItem_Click;
            // 
            // removeFromMarkedToolStripMenuItem
            // 
            removeFromMarkedToolStripMenuItem.Name = "removeFromMarkedToolStripMenuItem";
            removeFromMarkedToolStripMenuItem.Size = new Size(281, 22);
            removeFromMarkedToolStripMenuItem.Text = "&Remove from Marked";
            removeFromMarkedToolStripMenuItem.Click += removeFromMarkedToolStripMenuItem_Click;
            // 
            // setSymbolsToDiscoveryScriptToolStripMenuItem
            // 
            setSymbolsToDiscoveryScriptToolStripMenuItem.Name = "setSymbolsToDiscoveryScriptToolStripMenuItem";
            setSymbolsToDiscoveryScriptToolStripMenuItem.Size = new Size(281, 22);
            setSymbolsToDiscoveryScriptToolStripMenuItem.Text = "Set Symbols to &Discovery Script";
            setSymbolsToDiscoveryScriptToolStripMenuItem.Click += setSymbolsToDiscoveryScriptToolStripMenuItem_Click;
            // 
            // addSymbolsToDiscoveryScriptToolStripMenuItem
            // 
            addSymbolsToDiscoveryScriptToolStripMenuItem.Name = "addSymbolsToDiscoveryScriptToolStripMenuItem";
            addSymbolsToDiscoveryScriptToolStripMenuItem.Size = new Size(281, 22);
            addSymbolsToDiscoveryScriptToolStripMenuItem.Text = "Add Symbols to Discovery Script";
            addSymbolsToDiscoveryScriptToolStripMenuItem.Click += addSymbolsToDiscoveryScriptToolStripMenuItem_Click;
            // 
            // removeSymbolsFromDiscoveryScriptToolStripMenuItem
            // 
            removeSymbolsFromDiscoveryScriptToolStripMenuItem.Name = "removeSymbolsFromDiscoveryScriptToolStripMenuItem";
            removeSymbolsFromDiscoveryScriptToolStripMenuItem.Size = new Size(281, 22);
            removeSymbolsFromDiscoveryScriptToolStripMenuItem.Text = "Remove Symbols from Discovery Script";
            removeSymbolsFromDiscoveryScriptToolStripMenuItem.Click += removeSymbolsFromDiscoveryScriptToolStripMenuItem_Click;
            // 
            // SymbolListPane
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControlSymbol);
            Controls.Add(panelFilter);
            Controls.Add(panelSearch);
            Margin = new Padding(2);
            Name = "SymbolListPane";
            Size = new Size(280, 444);
            Load += SymbolListPane_Load;
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            tabControlSymbol.ResumeLayout(false);
            tabPageAll.ResumeLayout(false);
            tabPageFavorites.ResumeLayout(false);
            tabPageMarked.ResumeLayout(false);
            contextMenuStripSymbolList.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSearch;
        private TextBox textBoxSearch;
        private Button buttonClear;
        private Panel panelFilter;
        private RadioButton radioButtonEndWith;
        private RadioButton radioButtonStartWith;
        private RadioButton radioButtonNone;
        private TabControl tabControlSymbol;
        private TabPage tabPageAll;
        private TabPage tabPageFavorites;
        private ListView listViewSymbolAll;
        private ColumnHeader columnIndex;
        private ColumnHeader columnSymbol;
        private ListView listViewFavoritesSymbol;
        private ColumnHeader columnIndex2;
        private ColumnHeader columnSymbol2;
        private ContextMenuStrip contextMenuStripSymbolList;
        private ToolStripMenuItem addToFavoritesToolStripMenuItem;
        private ToolStripMenuItem removeFromFavoritesToolStripMenuItem;
        private TabPage tabPageMarked;
        private ListView listViewMarked;
        private ColumnHeader columnIndex3;
        private ColumnHeader columnSymbol3;
        private ColumnHeader columnNote;
        private ToolStripMenuItem addToMarkedToolStripMenuItem;
        private ToolStripMenuItem removeFromMarkedToolStripMenuItem;
        private ColumnHeader columnNVOI;
        private ColumnHeader columnNVOI2;
        private ColumnHeader columnPrice;
        private ToolStripMenuItem setSymbolsToDiscoveryScriptToolStripMenuItem;
        private ToolStripMenuItem removeSymbolsFromDiscoveryScriptToolStripMenuItem;
        private ToolStripMenuItem addSymbolsToDiscoveryScriptToolStripMenuItem;
        private ColumnHeader columnDays;
        private ColumnHeader columnDays2;
    }
}
