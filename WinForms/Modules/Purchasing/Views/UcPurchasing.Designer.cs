namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    partial class UcPurchasing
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
            tabControlMain = new TabControl();
            tabOrders = new TabPage();
            lblPoSearch = new Label();
            txtPoSearch = new TextBox();
            btnPoSearch = new Button();
            btnCreatePo = new Button();
            btnEditPo = new Button();
            btnDeletePo = new Button();
            btnReceivePo = new Button();
            dgvPurchaseOrders = new DataGridView();
            tabPayables = new TabPage();
            lblPaySearch = new Label();
            txtPaySearch = new TextBox();
            btnPaySearch = new Button();
            btnPayDebt = new Button();
            btnPayHistory = new Button();
            dgvPayables = new DataGridView();
            tabReturns = new TabPage();
            lblRetSearch = new Label();
            txtRetSearch = new TextBox();
            btnRetSearch = new Button();
            btnCreateReturn = new Button();
            btnPostReturn = new Button();
            btnEditReturn = new Button();
            btnReopenDraft = new Button();
            btnDeleteReturn = new Button();
            btnViewReturn = new Button();
            dgvPurchaseReturns = new DataGridView();
            tabControlMain.SuspendLayout();
            tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrders).BeginInit();
            tabPayables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayables).BeginInit();
            tabReturns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseReturns).BeginInit();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabOrders);
            tabControlMain.Controls.Add(tabPayables);
            tabControlMain.Controls.Add(tabReturns);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            tabControlMain.Location = new Point(14, 17);
            tabControlMain.Margin = new Padding(4, 5, 4, 5);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1372, 1099);
            tabControlMain.TabIndex = 0;
            // 
            // tabOrders
            // 
            tabOrders.Controls.Add(lblPoSearch);
            tabOrders.Controls.Add(txtPoSearch);
            tabOrders.Controls.Add(btnPoSearch);
            tabOrders.Controls.Add(btnCreatePo);
            tabOrders.Controls.Add(btnEditPo);
            tabOrders.Controls.Add(btnDeletePo);
            tabOrders.Controls.Add(btnReceivePo);
            tabOrders.Controls.Add(dgvPurchaseOrders);
            tabOrders.Location = new Point(4, 34);
            tabOrders.Margin = new Padding(4, 5, 4, 5);
            tabOrders.Name = "tabOrders";
            tabOrders.Padding = new Padding(14, 17, 14, 17);
            tabOrders.Size = new Size(1364, 1061);
            tabOrders.TabIndex = 0;
            tabOrders.Text = "Purchase Orders (PO)";
            tabOrders.UseVisualStyleBackColor = true;
            // 
            // lblPoSearch
            // 
            lblPoSearch.AutoSize = true;
            lblPoSearch.Location = new Point(14, 25);
            lblPoSearch.Margin = new Padding(4, 0, 4, 0);
            lblPoSearch.Name = "lblPoSearch";
            lblPoSearch.Size = new Size(83, 25);
            lblPoSearch.TabIndex = 0;
            lblPoSearch.Text = "Cari PO:";
            // 
            // txtPoSearch
            // 
            txtPoSearch.Location = new Point(107, 20);
            txtPoSearch.Margin = new Padding(4, 5, 4, 5);
            txtPoSearch.Name = "txtPoSearch";
            txtPoSearch.Size = new Size(313, 33);
            txtPoSearch.TabIndex = 1;
            // 
            // btnPoSearch
            // 
            btnPoSearch.BackColor = Color.FromArgb(108, 117, 125);
            btnPoSearch.Cursor = Cursors.Hand;
            btnPoSearch.FlatAppearance.BorderSize = 0;
            btnPoSearch.FlatStyle = FlatStyle.Flat;
            btnPoSearch.ForeColor = Color.White;
            btnPoSearch.Location = new Point(431, 17);
            btnPoSearch.Margin = new Padding(4, 5, 4, 5);
            btnPoSearch.Name = "btnPoSearch";
            btnPoSearch.Size = new Size(114, 45);
            btnPoSearch.TabIndex = 2;
            btnPoSearch.Text = "🔍 Cari";
            btnPoSearch.UseVisualStyleBackColor = false;
            btnPoSearch.Click += BtnPoSearch_Click;
            // 
            // btnCreatePo
            // 
            btnCreatePo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreatePo.BackColor = Color.FromArgb(13, 110, 253);
            btnCreatePo.Cursor = Cursors.Hand;
            btnCreatePo.FlatAppearance.BorderSize = 0;
            btnCreatePo.FlatStyle = FlatStyle.Flat;
            btnCreatePo.ForeColor = Color.White;
            btnCreatePo.Location = new Point(551, 17);
            btnCreatePo.Margin = new Padding(4, 5, 4, 5);
            btnCreatePo.Name = "btnCreatePo";
            btnCreatePo.Size = new Size(179, 53);
            btnCreatePo.TabIndex = 3;
            btnCreatePo.Text = "[F2] ➕ Tambah";
            btnCreatePo.UseVisualStyleBackColor = false;
            btnCreatePo.Click += BtnCreatePo_Click;
            // 
            // btnEditPo
            // 
            btnEditPo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditPo.BackColor = Color.FromArgb(255, 193, 7);
            btnEditPo.Cursor = Cursors.Hand;
            btnEditPo.FlatAppearance.BorderSize = 0;
            btnEditPo.FlatStyle = FlatStyle.Flat;
            btnEditPo.ForeColor = Color.Black;
            btnEditPo.Location = new Point(737, 17);
            btnEditPo.Margin = new Padding(4, 5, 4, 5);
            btnEditPo.Name = "btnEditPo";
            btnEditPo.Size = new Size(150, 53);
            btnEditPo.TabIndex = 4;
            btnEditPo.Text = "[F4] ✏️ Edit";
            btnEditPo.UseVisualStyleBackColor = false;
            btnEditPo.Click += BtnEditPo_Click;
            // 
            // btnDeletePo
            // 
            btnDeletePo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeletePo.BackColor = Color.FromArgb(220, 53, 69);
            btnDeletePo.Cursor = Cursors.Hand;
            btnDeletePo.FlatAppearance.BorderSize = 0;
            btnDeletePo.FlatStyle = FlatStyle.Flat;
            btnDeletePo.ForeColor = Color.White;
            btnDeletePo.Location = new Point(894, 17);
            btnDeletePo.Margin = new Padding(4, 5, 4, 5);
            btnDeletePo.Name = "btnDeletePo";
            btnDeletePo.Size = new Size(164, 53);
            btnDeletePo.TabIndex = 5;
            btnDeletePo.Text = "[F8] 🗑️ Hapus";
            btnDeletePo.UseVisualStyleBackColor = false;
            btnDeletePo.Click += BtnDeletePo_Click;
            // 
            // btnReceivePo
            // 
            btnReceivePo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReceivePo.BackColor = Color.FromArgb(25, 135, 84);
            btnReceivePo.Cursor = Cursors.Hand;
            btnReceivePo.FlatAppearance.BorderSize = 0;
            btnReceivePo.FlatStyle = FlatStyle.Flat;
            btnReceivePo.ForeColor = Color.White;
            btnReceivePo.Location = new Point(1065, 17);
            btnReceivePo.Margin = new Padding(4, 5, 4, 5);
            btnReceivePo.Name = "btnReceivePo";
            btnReceivePo.Size = new Size(281, 53);
            btnReceivePo.TabIndex = 6;
            btnReceivePo.Text = "[F5] 📦 Terima Barang";
            btnReceivePo.UseVisualStyleBackColor = false;
            btnReceivePo.Click += BtnReceivePo_Click;
            // 
            // dgvPurchaseOrders
            // 
            dgvPurchaseOrders.AllowUserToAddRows = false;
            dgvPurchaseOrders.AllowUserToDeleteRows = false;
            dgvPurchaseOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPurchaseOrders.BackgroundColor = Color.White;
            dgvPurchaseOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPurchaseOrders.Location = new Point(14, 83);
            dgvPurchaseOrders.Margin = new Padding(4, 5, 4, 5);
            dgvPurchaseOrders.Name = "dgvPurchaseOrders";
            dgvPurchaseOrders.ReadOnly = true;
            dgvPurchaseOrders.RowHeadersWidth = 62;
            dgvPurchaseOrders.RowTemplate.Height = 35;
            dgvPurchaseOrders.Size = new Size(1332, 949);
            dgvPurchaseOrders.TabIndex = 4;
            // 
            // tabPayables
            // 
            tabPayables.Controls.Add(lblPaySearch);
            tabPayables.Controls.Add(txtPaySearch);
            tabPayables.Controls.Add(btnPaySearch);
            tabPayables.Controls.Add(btnPayDebt);
            tabPayables.Controls.Add(btnPayHistory);
            tabPayables.Controls.Add(dgvPayables);
            tabPayables.Location = new Point(4, 34);
            tabPayables.Margin = new Padding(4, 5, 4, 5);
            tabPayables.Name = "tabPayables";
            tabPayables.Padding = new Padding(14, 17, 14, 17);
            tabPayables.Size = new Size(1364, 1061);
            tabPayables.TabIndex = 1;
            tabPayables.Text = "Utang Usaha Supplier";
            tabPayables.UseVisualStyleBackColor = true;
            // 
            // lblPaySearch
            // 
            lblPaySearch.AutoSize = true;
            lblPaySearch.Location = new Point(14, 25);
            lblPaySearch.Margin = new Padding(4, 0, 4, 0);
            lblPaySearch.Name = "lblPaySearch";
            lblPaySearch.Size = new Size(112, 25);
            lblPaySearch.TabIndex = 0;
            lblPaySearch.Text = "Cari Utang:";
            // 
            // txtPaySearch
            // 
            txtPaySearch.Location = new Point(129, 20);
            txtPaySearch.Margin = new Padding(4, 5, 4, 5);
            txtPaySearch.Name = "txtPaySearch";
            txtPaySearch.Size = new Size(298, 33);
            txtPaySearch.TabIndex = 1;
            // 
            // btnPaySearch
            // 
            btnPaySearch.BackColor = Color.FromArgb(108, 117, 125);
            btnPaySearch.Cursor = Cursors.Hand;
            btnPaySearch.FlatAppearance.BorderSize = 0;
            btnPaySearch.FlatStyle = FlatStyle.Flat;
            btnPaySearch.ForeColor = Color.White;
            btnPaySearch.Location = new Point(440, 17);
            btnPaySearch.Margin = new Padding(4, 5, 4, 5);
            btnPaySearch.Name = "btnPaySearch";
            btnPaySearch.Size = new Size(121, 45);
            btnPaySearch.TabIndex = 2;
            btnPaySearch.Text = "🔍 Cari";
            btnPaySearch.UseVisualStyleBackColor = false;
            btnPaySearch.Click += BtnPaySearch_Click;
            // 
            // btnPayDebt
            // 
            btnPayDebt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPayDebt.BackColor = Color.FromArgb(25, 135, 84);
            btnPayDebt.Cursor = Cursors.Hand;
            btnPayDebt.FlatAppearance.BorderSize = 0;
            btnPayDebt.FlatStyle = FlatStyle.Flat;
            btnPayDebt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPayDebt.ForeColor = Color.White;
            btnPayDebt.Location = new Point(858, 17);
            btnPayDebt.Margin = new Padding(4, 5, 4, 5);
            btnPayDebt.Name = "btnPayDebt";
            btnPayDebt.Size = new Size(207, 53);
            btnPayDebt.TabIndex = 3;
            btnPayDebt.Text = "[F2] 💳 Bayar Utang";
            btnPayDebt.UseVisualStyleBackColor = false;
            btnPayDebt.Click += BtnPayDebt_Click;
            // 
            // btnPayHistory
            // 
            btnPayHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPayHistory.BackColor = Color.FromArgb(13, 110, 253);
            btnPayHistory.Cursor = Cursors.Hand;
            btnPayHistory.FlatAppearance.BorderSize = 0;
            btnPayHistory.FlatStyle = FlatStyle.Flat;
            btnPayHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPayHistory.ForeColor = Color.White;
            btnPayHistory.Location = new Point(1075, 17);
            btnPayHistory.Margin = new Padding(4, 5, 4, 5);
            btnPayHistory.Name = "btnPayHistory";
            btnPayHistory.Size = new Size(271, 53);
            btnPayHistory.TabIndex = 4;
            btnPayHistory.Text = "[F4] 📜 Riwayat Bayar";
            btnPayHistory.UseVisualStyleBackColor = false;
            btnPayHistory.Click += BtnPayHistory_Click;
            // 
            // dgvPayables
            // 
            dgvPayables.AllowUserToAddRows = false;
            dgvPayables.AllowUserToDeleteRows = false;
            dgvPayables.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPayables.BackgroundColor = Color.White;
            dgvPayables.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayables.Location = new Point(14, 83);
            dgvPayables.Margin = new Padding(4, 5, 4, 5);
            dgvPayables.Name = "dgvPayables";
            dgvPayables.ReadOnly = true;
            dgvPayables.RowHeadersWidth = 62;
            dgvPayables.RowTemplate.Height = 35;
            dgvPayables.Size = new Size(1332, 949);
            dgvPayables.TabIndex = 3;
            // 
            // tabReturns
            // 
            tabReturns.Controls.Add(lblRetSearch);
            tabReturns.Controls.Add(txtRetSearch);
            tabReturns.Controls.Add(btnRetSearch);
            tabReturns.Controls.Add(btnCreateReturn);
            tabReturns.Controls.Add(btnPostReturn);
            tabReturns.Controls.Add(btnEditReturn);
            tabReturns.Controls.Add(btnReopenDraft);
            tabReturns.Controls.Add(btnDeleteReturn);
            tabReturns.Controls.Add(btnViewReturn);
            tabReturns.Controls.Add(dgvPurchaseReturns);
            tabReturns.Location = new Point(4, 34);
            tabReturns.Margin = new Padding(4, 5, 4, 5);
            tabReturns.Name = "tabReturns";
            tabReturns.Padding = new Padding(14, 17, 14, 17);
            tabReturns.Size = new Size(1364, 1061);
            tabReturns.TabIndex = 2;
            tabReturns.Text = "Retur Pembelian Supplier";
            tabReturns.UseVisualStyleBackColor = true;
            // 
            // lblRetSearch
            // 
            lblRetSearch.AutoSize = true;
            lblRetSearch.Location = new Point(18, 45);
            lblRetSearch.Margin = new Padding(4, 0, 4, 0);
            lblRetSearch.Name = "lblRetSearch";
            lblRetSearch.Size = new Size(52, 25);
            lblRetSearch.TabIndex = 0;
            lblRetSearch.Text = "Cari:";
            // 
            // txtRetSearch
            // 
            txtRetSearch.Location = new Point(78, 37);
            txtRetSearch.Margin = new Padding(4, 5, 4, 5);
            txtRetSearch.Name = "txtRetSearch";
            txtRetSearch.Size = new Size(273, 33);
            txtRetSearch.TabIndex = 1;
            // 
            // btnRetSearch
            // 
            btnRetSearch.BackColor = Color.FromArgb(108, 117, 125);
            btnRetSearch.Cursor = Cursors.Hand;
            btnRetSearch.FlatAppearance.BorderSize = 0;
            btnRetSearch.FlatStyle = FlatStyle.Flat;
            btnRetSearch.ForeColor = Color.White;
            btnRetSearch.Location = new Point(359, 25);
            btnRetSearch.Margin = new Padding(4, 5, 4, 5);
            btnRetSearch.Name = "btnRetSearch";
            btnRetSearch.Size = new Size(93, 45);
            btnRetSearch.TabIndex = 2;
            btnRetSearch.Text = "🔍 Cari";
            btnRetSearch.UseVisualStyleBackColor = false;
            btnRetSearch.Click += BtnRetSearch_Click;
            // 
            // btnCreateReturn
            // 
            btnCreateReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateReturn.BackColor = Color.FromArgb(25, 135, 84);
            btnCreateReturn.Cursor = Cursors.Hand;
            btnCreateReturn.FlatAppearance.BorderSize = 0;
            btnCreateReturn.FlatStyle = FlatStyle.Flat;
            btnCreateReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCreateReturn.ForeColor = Color.White;
            btnCreateReturn.Location = new Point(994, 17);
            btnCreateReturn.Margin = new Padding(4, 5, 4, 5);
            btnCreateReturn.Name = "btnCreateReturn";
            btnCreateReturn.Size = new Size(112, 53);
            btnCreateReturn.TabIndex = 3;
            btnCreateReturn.Text = "[F2] Baru";
            btnCreateReturn.UseVisualStyleBackColor = false;
            btnCreateReturn.Click += BtnCreateReturn_Click;
            // 
            // btnPostReturn
            // 
            btnPostReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPostReturn.BackColor = Color.FromArgb(13, 202, 240);
            btnPostReturn.Cursor = Cursors.Hand;
            btnPostReturn.FlatAppearance.BorderSize = 0;
            btnPostReturn.FlatStyle = FlatStyle.Flat;
            btnPostReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPostReturn.ForeColor = Color.Black;
            btnPostReturn.Location = new Point(874, 17);
            btnPostReturn.Margin = new Padding(4, 5, 4, 5);
            btnPostReturn.Name = "btnPostReturn";
            btnPostReturn.Size = new Size(112, 53);
            btnPostReturn.TabIndex = 4;
            btnPostReturn.Text = "[F3] Post";
            btnPostReturn.UseVisualStyleBackColor = false;
            btnPostReturn.Click += BtnPostReturn_Click;
            // 
            // btnEditReturn
            // 
            btnEditReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditReturn.BackColor = Color.FromArgb(255, 193, 7);
            btnEditReturn.Cursor = Cursors.Hand;
            btnEditReturn.FlatAppearance.BorderSize = 0;
            btnEditReturn.FlatStyle = FlatStyle.Flat;
            btnEditReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditReturn.ForeColor = Color.Black;
            btnEditReturn.Location = new Point(1114, 17);
            btnEditReturn.Margin = new Padding(4, 5, 4, 5);
            btnEditReturn.Name = "btnEditReturn";
            btnEditReturn.Size = new Size(112, 53);
            btnEditReturn.TabIndex = 5;
            btnEditReturn.Text = "[F4] Edit";
            btnEditReturn.UseVisualStyleBackColor = false;
            btnEditReturn.Click += BtnEditReturn_Click;
            // 
            // btnReopenDraft
            // 
            btnReopenDraft.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReopenDraft.BackColor = Color.FromArgb(111, 66, 193);
            btnReopenDraft.Cursor = Cursors.Hand;
            btnReopenDraft.FlatAppearance.BorderSize = 0;
            btnReopenDraft.FlatStyle = FlatStyle.Flat;
            btnReopenDraft.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReopenDraft.ForeColor = Color.White;
            btnReopenDraft.Location = new Point(754, 17);
            btnReopenDraft.Margin = new Padding(4, 5, 4, 5);
            btnReopenDraft.Name = "btnReopenDraft";
            btnReopenDraft.Size = new Size(112, 53);
            btnReopenDraft.TabIndex = 6;
            btnReopenDraft.Text = "[F6] Revisi";
            btnReopenDraft.UseVisualStyleBackColor = false;
            btnReopenDraft.Click += BtnReopenDraft_Click;
            // 
            // btnDeleteReturn
            // 
            btnDeleteReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteReturn.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteReturn.Cursor = Cursors.Hand;
            btnDeleteReturn.FlatAppearance.BorderSize = 0;
            btnDeleteReturn.FlatStyle = FlatStyle.Flat;
            btnDeleteReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteReturn.ForeColor = Color.White;
            btnDeleteReturn.Location = new Point(1234, 17);
            btnDeleteReturn.Margin = new Padding(4, 5, 4, 5);
            btnDeleteReturn.Name = "btnDeleteReturn";
            btnDeleteReturn.Size = new Size(112, 53);
            btnDeleteReturn.TabIndex = 7;
            btnDeleteReturn.Text = "[F8] Hapus";
            btnDeleteReturn.UseVisualStyleBackColor = false;
            btnDeleteReturn.Click += BtnDeleteReturn_Click;
            // 
            // btnViewReturn
            // 
            btnViewReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewReturn.BackColor = Color.FromArgb(13, 110, 253);
            btnViewReturn.Cursor = Cursors.Hand;
            btnViewReturn.FlatAppearance.BorderSize = 0;
            btnViewReturn.FlatStyle = FlatStyle.Flat;
            btnViewReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewReturn.ForeColor = Color.White;
            btnViewReturn.Location = new Point(634, 17);
            btnViewReturn.Margin = new Padding(4, 5, 4, 5);
            btnViewReturn.Name = "btnViewReturn";
            btnViewReturn.Size = new Size(112, 53);
            btnViewReturn.TabIndex = 8;
            btnViewReturn.Text = "[F5] Detail";
            btnViewReturn.UseVisualStyleBackColor = false;
            btnViewReturn.Click += BtnViewReturn_Click;
            // 
            // dgvPurchaseReturns
            // 
            dgvPurchaseReturns.AllowUserToAddRows = false;
            dgvPurchaseReturns.AllowUserToDeleteRows = false;
            dgvPurchaseReturns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPurchaseReturns.BackgroundColor = Color.White;
            dgvPurchaseReturns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPurchaseReturns.Location = new Point(14, 80);
            dgvPurchaseReturns.Margin = new Padding(4, 5, 4, 5);
            dgvPurchaseReturns.Name = "dgvPurchaseReturns";
            dgvPurchaseReturns.ReadOnly = true;
            dgvPurchaseReturns.RowHeadersWidth = 62;
            dgvPurchaseReturns.RowTemplate.Height = 35;
            dgvPurchaseReturns.Size = new Size(1332, 952);
            dgvPurchaseReturns.TabIndex = 4;
            // 
            // UcPurchasing
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(tabControlMain);
            Margin = new Padding(4, 5, 4, 5);
            Name = "UcPurchasing";
            Padding = new Padding(14, 17, 14, 17);
            Size = new Size(1400, 1133);
            tabControlMain.ResumeLayout(false);
            tabOrders.ResumeLayout(false);
            tabOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrders).EndInit();
            tabPayables.ResumeLayout(false);
            tabPayables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayables).EndInit();
            tabReturns.ResumeLayout(false);
            tabReturns.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseReturns).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.Label lblPoSearch;
        private System.Windows.Forms.TextBox txtPoSearch;
        private System.Windows.Forms.Button btnPoSearch;
        private System.Windows.Forms.Button btnCreatePo;
        private System.Windows.Forms.Button btnEditPo;
        private System.Windows.Forms.Button btnDeletePo;
        private System.Windows.Forms.Button btnReceivePo;
        private System.Windows.Forms.DataGridView dgvPurchaseOrders;
        private System.Windows.Forms.TabPage tabPayables;
        private System.Windows.Forms.Label lblPaySearch;
        private System.Windows.Forms.TextBox txtPaySearch;
        private System.Windows.Forms.Button btnPaySearch;
        private System.Windows.Forms.Button btnPayDebt;
        private System.Windows.Forms.Button btnPayHistory;
        private System.Windows.Forms.DataGridView dgvPayables;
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
        private System.Windows.Forms.DataGridView dgvPurchaseReturns;
    }
}
