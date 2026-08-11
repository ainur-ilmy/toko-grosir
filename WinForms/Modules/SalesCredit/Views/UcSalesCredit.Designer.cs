namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    partial class UcSalesCredit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabReceivables = new System.Windows.Forms.TabPage();
            this.panelRecHeader = new System.Windows.Forms.Panel();
            this.txtRecSearch = new System.Windows.Forms.TextBox();
            this.btnRecSearch = new System.Windows.Forms.Button();
            this.dgvReceivables = new System.Windows.Forms.DataGridView();
            this.tabReturns = new System.Windows.Forms.TabPage();
            this.panelRetHeader = new System.Windows.Forms.Panel();
            this.txtRetSearch = new System.Windows.Forms.TextBox();
            this.btnRetSearch = new System.Windows.Forms.Button();
            this.btnCreateReturn = new System.Windows.Forms.Button();
            this.dgvReturns = new System.Windows.Forms.DataGridView();

            this.tabControlMain.SuspendLayout();
            this.tabReceivables.SuspendLayout();
            this.panelRecHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceivables)).BeginInit();
            this.tabReturns.SuspendLayout();
            this.panelRetHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabReceivables);
            this.tabControlMain.Controls.Add(this.tabReturns);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tabControlMain.Location = new System.Drawing.Point(10, 10);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabReceivables
            // 
            this.tabReceivables.Controls.Add(this.dgvReceivables);
            this.tabReceivables.Controls.Add(this.panelRecHeader);
            this.tabReceivables.Location = new System.Drawing.Point(4, 26);
            this.tabReceivables.Name = "tabReceivables";
            this.tabReceivables.Padding = new System.Windows.Forms.Padding(10);
            this.tabReceivables.Size = new System.Drawing.Size(952, 630);
            this.tabReceivables.TabIndex = 0;
            this.tabReceivables.Text = "Piutang Pelanggan (Receivables)";
            this.tabReceivables.UseVisualStyleBackColor = true;
            // 
            // panelRecHeader
            // 
            this.panelRecHeader.Controls.Add(this.btnRecSearch);
            this.panelRecHeader.Controls.Add(this.txtRecSearch);
            this.panelRecHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRecHeader.Location = new System.Drawing.Point(10, 10);
            this.panelRecHeader.Name = "panelRecHeader";
            this.panelRecHeader.Size = new System.Drawing.Size(932, 45);
            this.panelRecHeader.TabIndex = 0;
            // 
            // txtRecSearch
            // 
            this.txtRecSearch.Location = new System.Drawing.Point(5, 10);
            this.txtRecSearch.Name = "txtRecSearch";
            this.txtRecSearch.PlaceholderText = "Cari No Faktur / Nama Pelanggan...";
            this.txtRecSearch.Size = new System.Drawing.Size(300, 24);
            this.txtRecSearch.TabIndex = 0;
            // 
            // btnRecSearch
            // 
            this.btnRecSearch.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnRecSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecSearch.FlatAppearance.BorderSize = 0;
            this.btnRecSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecSearch.ForeColor = System.Drawing.Color.White;
            this.btnRecSearch.Location = new System.Drawing.Point(315, 8);
            this.btnRecSearch.Name = "btnRecSearch";
            this.btnRecSearch.Size = new System.Drawing.Size(90, 28);
            this.btnRecSearch.TabIndex = 1;
            this.btnRecSearch.Text = "🔍 Cari";
            this.btnRecSearch.UseVisualStyleBackColor = false;
            this.btnRecSearch.Click += new System.EventHandler(this.BtnRecSearch_Click);
            // 
            // dgvReceivables
            // 
            this.dgvReceivables.AllowUserToAddRows = false;
            this.dgvReceivables.AllowUserToDeleteRows = false;
            this.dgvReceivables.BackgroundColor = System.Drawing.Color.White;
            this.dgvReceivables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReceivables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReceivables.Location = new System.Drawing.Point(10, 55);
            this.dgvReceivables.Name = "dgvReceivables";
            this.dgvReceivables.ReadOnly = true;
            this.dgvReceivables.RowTemplate.Height = 35;
            this.dgvReceivables.Size = new System.Drawing.Size(932, 565);
            this.dgvReceivables.TabIndex = 1;
            this.dgvReceivables.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvReceivables_CellContentClick);
            // 
            // tabReturns
            // 
            this.tabReturns.Controls.Add(this.dgvReturns);
            this.tabReturns.Controls.Add(this.panelRetHeader);
            this.tabReturns.Location = new System.Drawing.Point(4, 26);
            this.tabReturns.Name = "tabReturns";
            this.tabReturns.Padding = new System.Windows.Forms.Padding(10);
            this.tabReturns.Size = new System.Drawing.Size(952, 630);
            this.tabReturns.TabIndex = 1;
            this.tabReturns.Text = "Retur Penjualan (Sales Returns)";
            this.tabReturns.UseVisualStyleBackColor = true;
            // 
            // panelRetHeader
            // 
            this.panelRetHeader.Controls.Add(this.btnCreateReturn);
            this.panelRetHeader.Controls.Add(this.btnRetSearch);
            this.panelRetHeader.Controls.Add(this.txtRetSearch);
            this.panelRetHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRetHeader.Location = new System.Drawing.Point(10, 10);
            this.panelRetHeader.Name = "panelRetHeader";
            this.panelRetHeader.Size = new System.Drawing.Size(932, 45);
            this.panelRetHeader.TabIndex = 0;
            // 
            // txtRetSearch
            // 
            this.txtRetSearch.Location = new System.Drawing.Point(5, 10);
            this.txtRetSearch.Name = "txtRetSearch";
            this.txtRetSearch.PlaceholderText = "Cari No Retur / No Faktur / Pelanggan...";
            this.txtRetSearch.Size = new System.Drawing.Size(300, 24);
            this.txtRetSearch.TabIndex = 0;
            // 
            // btnRetSearch
            // 
            this.btnRetSearch.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnRetSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetSearch.FlatAppearance.BorderSize = 0;
            this.btnRetSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetSearch.ForeColor = System.Drawing.Color.White;
            this.btnRetSearch.Location = new System.Drawing.Point(315, 8);
            this.btnRetSearch.Name = "btnRetSearch";
            this.btnRetSearch.Size = new System.Drawing.Size(90, 28);
            this.btnRetSearch.TabIndex = 1;
            this.btnRetSearch.Text = "🔍 Cari";
            this.btnRetSearch.UseVisualStyleBackColor = false;
            this.btnRetSearch.Click += new System.EventHandler(this.BtnRetSearch_Click);
            // 
            // btnCreateReturn
            // 
            this.btnCreateReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateReturn.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnCreateReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateReturn.FlatAppearance.BorderSize = 0;
            this.btnCreateReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateReturn.ForeColor = System.Drawing.Color.White;
            this.btnCreateReturn.Location = new System.Drawing.Point(740, 8);
            this.btnCreateReturn.Name = "btnCreateReturn";
            this.btnCreateReturn.Size = new System.Drawing.Size(185, 28);
            this.btnCreateReturn.TabIndex = 2;
            this.btnCreateReturn.Text = "➕ Input Retur Sales";
            this.btnCreateReturn.UseVisualStyleBackColor = false;
            this.btnCreateReturn.Click += new System.EventHandler(this.BtnCreateReturn_Click);
            // 
            // dgvReturns
            // 
            this.dgvReturns.AllowUserToAddRows = false;
            this.dgvReturns.AllowUserToDeleteRows = false;
            this.dgvReturns.BackgroundColor = System.Drawing.Color.White;
            this.dgvReturns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReturns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReturns.Location = new System.Drawing.Point(10, 55);
            this.dgvReturns.Name = "dgvReturns";
            this.dgvReturns.ReadOnly = true;
            this.dgvReturns.RowTemplate.Height = 35;
            this.dgvReturns.Size = new System.Drawing.Size(932, 565);
            this.dgvReturns.TabIndex = 1;
            // 
            // UcSalesCredit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlMain);
            this.Name = "UcSalesCredit";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabControlMain.ResumeLayout(false);
            this.tabReceivables.ResumeLayout(false);
            this.panelRecHeader.ResumeLayout(false);
            this.panelRecHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceivables)).EndInit();
            this.tabReturns.ResumeLayout(false);
            this.panelRetHeader.ResumeLayout(false);
            this.panelRetHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabReceivables;
        private System.Windows.Forms.Panel panelRecHeader;
        private System.Windows.Forms.TextBox txtRecSearch;
        private System.Windows.Forms.Button btnRecSearch;
        private System.Windows.Forms.DataGridView dgvReceivables;
        private System.Windows.Forms.TabPage tabReturns;
        private System.Windows.Forms.Panel panelRetHeader;
        private System.Windows.Forms.TextBox txtRetSearch;
        private System.Windows.Forms.Button btnRetSearch;
        private System.Windows.Forms.Button btnCreateReturn;
        private System.Windows.Forms.DataGridView dgvReturns;
    }
}
