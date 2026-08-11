namespace TokoGrosirDesktop.Modules.Sales.Views
{
    partial class UcSales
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabReceivables = new System.Windows.Forms.TabPage();
            this.lblRecSearch = new System.Windows.Forms.Label();
            this.txtRecSearch = new System.Windows.Forms.TextBox();
            this.btnRecSearch = new System.Windows.Forms.Button();
            this.btnPayDebt = new System.Windows.Forms.Button();
            this.btnPayHistory = new System.Windows.Forms.Button();
            this.dgvReceivables = new System.Windows.Forms.DataGridView();
            this.tabReturns = new System.Windows.Forms.TabPage();
            this.lblRetSearch = new System.Windows.Forms.Label();
            this.txtRetSearch = new System.Windows.Forms.TextBox();
            this.btnRetSearch = new System.Windows.Forms.Button();
            this.btnCreateReturn = new System.Windows.Forms.Button();
            this.btnPostReturn = new System.Windows.Forms.Button();
            this.btnEditReturn = new System.Windows.Forms.Button();
            this.btnReopenDraft = new System.Windows.Forms.Button();
            this.btnDeleteReturn = new System.Windows.Forms.Button();
            this.btnViewReturn = new System.Windows.Forms.Button();
            this.dgvSalesReturns = new System.Windows.Forms.DataGridView();
            this.tabControlMain.SuspendLayout();
            this.tabReceivables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceivables)).BeginInit();
            this.tabReturns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReturns)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabReceivables);
            this.tabControlMain.Controls.Add(this.tabReturns);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabReceivables
            // 
            this.tabReceivables.Controls.Add(this.lblRecSearch);
            this.tabReceivables.Controls.Add(this.txtRecSearch);
            this.tabReceivables.Controls.Add(this.btnRecSearch);
            this.tabReceivables.Controls.Add(this.btnPayDebt);
            this.tabReceivables.Controls.Add(this.btnPayHistory);
            this.tabReceivables.Controls.Add(this.dgvReceivables);
            this.tabReceivables.Location = new System.Drawing.Point(4, 26);
            this.tabReceivables.Name = "tabReceivables";
            this.tabReceivables.Padding = new System.Windows.Forms.Padding(10);
            this.tabReceivables.Size = new System.Drawing.Size(952, 630);
            this.tabReceivables.TabIndex = 0;
            this.tabReceivables.Text = "Piutang Pelanggan";
            this.tabReceivables.UseVisualStyleBackColor = true;
            // 
            // lblRecSearch
            // 
            this.lblRecSearch.AutoSize = true;
            this.lblRecSearch.Location = new System.Drawing.Point(10, 15);
            this.lblRecSearch.Name = "lblRecSearch";
            this.lblRecSearch.Size = new System.Drawing.Size(79, 17);
            this.lblRecSearch.TabIndex = 0;
            this.lblRecSearch.Text = "Cari Piutang:";
            // 
            // txtRecSearch
            // 
            this.txtRecSearch.Location = new System.Drawing.Point(95, 12);
            this.txtRecSearch.Name = "txtRecSearch";
            this.txtRecSearch.Size = new System.Drawing.Size(160, 24);
            this.txtRecSearch.TabIndex = 1;
            // 
            // btnRecSearch
            // 
            this.btnRecSearch.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnRecSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecSearch.FlatAppearance.BorderSize = 0;
            this.btnRecSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecSearch.ForeColor = System.Drawing.Color.White;
            this.btnRecSearch.Location = new System.Drawing.Point(260, 10);
            this.btnRecSearch.Name = "btnRecSearch";
            this.btnRecSearch.Size = new System.Drawing.Size(70, 27);
            this.btnRecSearch.TabIndex = 2;
            this.btnRecSearch.Text = "🔍 Cari";
            this.btnRecSearch.UseVisualStyleBackColor = false;
            this.btnRecSearch.Click += new System.EventHandler(this.BtnRecSearch_Click);
            // 
            // btnPayDebt
            // 
            this.btnPayDebt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPayDebt.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnPayDebt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayDebt.FlatAppearance.BorderSize = 0;
            this.btnPayDebt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayDebt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPayDebt.ForeColor = System.Drawing.Color.White;
            this.btnPayDebt.Location = new System.Drawing.Point(640, 10);
            this.btnPayDebt.Name = "btnPayDebt";
            this.btnPayDebt.Size = new System.Drawing.Size(150, 32);
            this.btnPayDebt.TabIndex = 3;
            this.btnPayDebt.Text = "[F2] 💳 Bayar Piutang";
            this.btnPayDebt.UseVisualStyleBackColor = false;
            this.btnPayDebt.Click += new System.EventHandler(this.BtnPayDebt_Click);
            // 
            // btnPayHistory
            // 
            this.btnPayHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPayHistory.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnPayHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayHistory.FlatAppearance.BorderSize = 0;
            this.btnPayHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPayHistory.ForeColor = System.Drawing.Color.White;
            this.btnPayHistory.Location = new System.Drawing.Point(795, 10);
            this.btnPayHistory.Name = "btnPayHistory";
            this.btnPayHistory.Size = new System.Drawing.Size(145, 32);
            this.btnPayHistory.TabIndex = 4;
            this.btnPayHistory.Text = "[F5] 📜 Riwayat Cicilan";
            this.btnPayHistory.UseVisualStyleBackColor = false;
            this.btnPayHistory.Click += new System.EventHandler(this.BtnPayHistory_Click);
            // 
            // dgvReceivables
            // 
            this.dgvReceivables.AllowUserToAddRows = false;
            this.dgvReceivables.AllowUserToDeleteRows = false;
            this.dgvReceivables.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReceivables.BackgroundColor = System.Drawing.Color.White;
            this.dgvReceivables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReceivables.Location = new System.Drawing.Point(10, 50);
            this.dgvReceivables.Name = "dgvReceivables";
            this.dgvReceivables.ReadOnly = true;
            this.dgvReceivables.RowHeadersVisible = false;
            this.dgvReceivables.RowTemplate.Height = 25;
            this.dgvReceivables.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReceivables.Size = new System.Drawing.Size(930, 570);
            this.dgvReceivables.TabIndex = 5;
            // 
            // tabReturns
            // 
            this.tabReturns.Controls.Add(this.lblRetSearch);
            this.tabReturns.Controls.Add(this.txtRetSearch);
            this.tabReturns.Controls.Add(this.btnRetSearch);
            this.tabReturns.Controls.Add(this.btnCreateReturn);
            this.tabReturns.Controls.Add(this.btnPostReturn);
            this.tabReturns.Controls.Add(this.btnEditReturn);
            this.tabReturns.Controls.Add(this.btnReopenDraft);
            this.tabReturns.Controls.Add(this.btnDeleteReturn);
            this.tabReturns.Controls.Add(this.btnViewReturn);
            this.tabReturns.Controls.Add(this.dgvSalesReturns);
            this.tabReturns.Location = new System.Drawing.Point(4, 26);
            this.tabReturns.Name = "tabReturns";
            this.tabReturns.Padding = new System.Windows.Forms.Padding(10);
            this.tabReturns.Size = new System.Drawing.Size(952, 630);
            this.tabReturns.TabIndex = 1;
            this.tabReturns.Text = "Retur Penjualan Pelanggan";
            this.tabReturns.UseVisualStyleBackColor = true;
            // 
            // lblRetSearch
            // 
            this.lblRetSearch.AutoSize = true;
            this.lblRetSearch.Location = new System.Drawing.Point(10, 15);
            this.lblRetSearch.Name = "lblRetSearch";
            this.lblRetSearch.Size = new System.Drawing.Size(76, 17);
            this.lblRetSearch.TabIndex = 0;
            this.lblRetSearch.Text = "Cari Retur:";
            // 
            // txtRetSearch
            // 
            this.txtRetSearch.Location = new System.Drawing.Point(90, 12);
            this.txtRetSearch.Name = "txtRetSearch";
            this.txtRetSearch.Size = new System.Drawing.Size(120, 24);
            this.txtRetSearch.TabIndex = 1;
            // 
            // btnRetSearch
            // 
            this.btnRetSearch.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnRetSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetSearch.FlatAppearance.BorderSize = 0;
            this.btnRetSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetSearch.ForeColor = System.Drawing.Color.White;
            this.btnRetSearch.Location = new System.Drawing.Point(215, 10);
            this.btnRetSearch.Name = "btnRetSearch";
            this.btnRetSearch.Size = new System.Drawing.Size(65, 27);
            this.btnRetSearch.TabIndex = 2;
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
            this.btnCreateReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCreateReturn.ForeColor = System.Drawing.Color.White;
            this.btnCreateReturn.Location = new System.Drawing.Point(285, 10);
            this.btnCreateReturn.Name = "btnCreateReturn";
            this.btnCreateReturn.Size = new System.Drawing.Size(115, 32);
            this.btnCreateReturn.TabIndex = 3;
            this.btnCreateReturn.Text = "[F2] ➕ Retur Baru";
            this.btnCreateReturn.UseVisualStyleBackColor = false;
            this.btnCreateReturn.Click += new System.EventHandler(this.BtnCreateReturn_Click);
            // 
            // btnPostReturn
            // 
            this.btnPostReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPostReturn.BackColor = System.Drawing.Color.FromArgb(13, 202, 240);
            this.btnPostReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPostReturn.FlatAppearance.BorderSize = 0;
            this.btnPostReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPostReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPostReturn.ForeColor = System.Drawing.Color.Black;
            this.btnPostReturn.Location = new System.Drawing.Point(405, 10);
            this.btnPostReturn.Name = "btnPostReturn";
            this.btnPostReturn.Size = new System.Drawing.Size(85, 32);
            this.btnPostReturn.TabIndex = 4;
            this.btnPostReturn.Text = "[F3] 🚀 Post";
            this.btnPostReturn.UseVisualStyleBackColor = false;
            this.btnPostReturn.Click += new System.EventHandler(this.BtnPostReturn_Click);
            // 
            // btnEditReturn
            // 
            this.btnEditReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditReturn.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditReturn.FlatAppearance.BorderSize = 0;
            this.btnEditReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEditReturn.ForeColor = System.Drawing.Color.Black;
            this.btnEditReturn.Location = new System.Drawing.Point(495, 10);
            this.btnEditReturn.Name = "btnEditReturn";
            this.btnEditReturn.Size = new System.Drawing.Size(85, 32);
            this.btnEditReturn.TabIndex = 5;
            this.btnEditReturn.Text = "[F4] ✏️ Edit";
            this.btnEditReturn.UseVisualStyleBackColor = false;
            this.btnEditReturn.Click += new System.EventHandler(this.BtnEditReturn_Click);
            // 
            // btnReopenDraft
            // 
            this.btnReopenDraft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReopenDraft.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.btnReopenDraft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReopenDraft.FlatAppearance.BorderSize = 0;
            this.btnReopenDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReopenDraft.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReopenDraft.ForeColor = System.Drawing.Color.White;
            this.btnReopenDraft.Location = new System.Drawing.Point(585, 10);
            this.btnReopenDraft.Name = "btnReopenDraft";
            this.btnReopenDraft.Size = new System.Drawing.Size(120, 32);
            this.btnReopenDraft.TabIndex = 6;
            this.btnReopenDraft.Text = "[F6] 🔄 Revisi";
            this.btnReopenDraft.UseVisualStyleBackColor = false;
            this.btnReopenDraft.Click += new System.EventHandler(this.BtnReopenDraft_Click);
            // 
            // btnDeleteReturn
            // 
            this.btnDeleteReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteReturn.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteReturn.FlatAppearance.BorderSize = 0;
            this.btnDeleteReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDeleteReturn.ForeColor = System.Drawing.Color.White;
            this.btnDeleteReturn.Location = new System.Drawing.Point(710, 10);
            this.btnDeleteReturn.Name = "btnDeleteReturn";
            this.btnDeleteReturn.Size = new System.Drawing.Size(120, 32);
            this.btnDeleteReturn.TabIndex = 7;
            this.btnDeleteReturn.Text = "[F8] ❌ Batal/Hapus";
            this.btnDeleteReturn.UseVisualStyleBackColor = false;
            this.btnDeleteReturn.Click += new System.EventHandler(this.BtnDeleteReturn_Click);
            // 
            // btnViewReturn
            // 
            this.btnViewReturn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewReturn.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnViewReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewReturn.FlatAppearance.BorderSize = 0;
            this.btnViewReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewReturn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnViewReturn.ForeColor = System.Drawing.Color.White;
            this.btnViewReturn.Location = new System.Drawing.Point(835, 10);
            this.btnViewReturn.Name = "btnViewReturn";
            this.btnViewReturn.Size = new System.Drawing.Size(105, 32);
            this.btnViewReturn.TabIndex = 8;
            this.btnViewReturn.Text = "[F5] 👁️ Detail";
            this.btnViewReturn.UseVisualStyleBackColor = false;
            this.btnViewReturn.Click += new System.EventHandler(this.BtnViewReturn_Click);
            // 
            // dgvSalesReturns
            // 
            this.dgvSalesReturns.AllowUserToAddRows = false;
            this.dgvSalesReturns.AllowUserToDeleteRows = false;
            this.dgvSalesReturns.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSalesReturns.BackgroundColor = System.Drawing.Color.White;
            this.dgvSalesReturns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesReturns.Location = new System.Drawing.Point(10, 50);
            this.dgvSalesReturns.Name = "dgvSalesReturns";
            this.dgvSalesReturns.ReadOnly = true;
            this.dgvSalesReturns.RowHeadersVisible = false;
            this.dgvSalesReturns.RowTemplate.Height = 25;
            this.dgvSalesReturns.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalesReturns.Size = new System.Drawing.Size(930, 570);
            this.dgvSalesReturns.TabIndex = 9;
            // 
            // UcSales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControlMain);
            this.Name = "UcSales";
            this.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.ResumeLayout(false);
            this.tabReceivables.ResumeLayout(false);
            this.tabReceivables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceivables)).EndInit();
            this.tabReturns.ResumeLayout(false);
            this.tabReturns.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReturns)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabReceivables;
        private System.Windows.Forms.Label lblRecSearch;
        private System.Windows.Forms.TextBox txtRecSearch;
        private System.Windows.Forms.Button btnRecSearch;
        private System.Windows.Forms.Button btnPayDebt;
        private System.Windows.Forms.Button btnPayHistory;
        private System.Windows.Forms.DataGridView dgvReceivables;
        private System.Windows.Forms.TabPage tabReturns;
        private System.Windows.Forms.Label lblRetSearch;
        private System.Windows.Forms.TextBox txtRetSearch;
        private System.Windows.Forms.Button btnRetSearch;
        private System.Windows.Forms.Button btnCreateReturn;
        private System.Windows.Forms.Button btnPostReturn;
        private System.Windows.Forms.Button btnEditReturn;
        private System.Windows.Forms.Button btnReopenDraft;
        private System.Windows.Forms.Button btnDeleteReturn;
        private System.Windows.Forms.Button btnViewReturn;
        private System.Windows.Forms.DataGridView dgvSalesReturns;
    }
}
