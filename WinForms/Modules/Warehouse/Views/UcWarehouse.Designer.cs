namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    partial class UcWarehouse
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
            this.tabRealtimeStocks = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblWarehouseFilter = new System.Windows.Forms.Label();
            this.cmbWarehouseFilter = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvInventoryStocks = new System.Windows.Forms.DataGridView();
            this.tabCriticalAlerts = new System.Windows.Forms.TabPage();
            this.dgvCriticalStocks = new System.Windows.Forms.DataGridView();
            this.tabStockCards = new System.Windows.Forms.TabPage();
            this.lblCardItem = new System.Windows.Forms.Label();
            this.cmbCardItems = new System.Windows.Forms.ComboBox();
            this.dgvStockCards = new System.Windows.Forms.DataGridView();
            this.tabAdjustments = new System.Windows.Forms.TabPage();
            this.btnCreateAdjustment = new System.Windows.Forms.Button();
            this.dgvStockAdjustments = new System.Windows.Forms.DataGridView();
            this.tabWarehouses = new System.Windows.Forms.TabPage();
            this.btnCreateWarehouse = new System.Windows.Forms.Button();
            this.btnEditWarehouse = new System.Windows.Forms.Button();
            this.btnDeleteWarehouse = new System.Windows.Forms.Button();
            this.dgvWarehouses = new System.Windows.Forms.DataGridView();

            this.tabControlMain.SuspendLayout();
            this.tabRealtimeStocks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryStocks)).BeginInit();
            this.tabCriticalAlerts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriticalStocks)).BeginInit();
            this.tabStockCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockCards)).BeginInit();
            this.tabAdjustments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockAdjustments)).BeginInit();
            this.tabWarehouses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWarehouses)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabRealtimeStocks);
            this.tabControlMain.Controls.Add(this.tabCriticalAlerts);
            this.tabControlMain.Controls.Add(this.tabStockCards);
            this.tabControlMain.Controls.Add(this.tabAdjustments);
            this.tabControlMain.Controls.Add(this.tabWarehouses);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tabControlMain.Location = new System.Drawing.Point(10, 10);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabRealtimeStocks
            // 
            this.tabRealtimeStocks.Controls.Add(this.lblSearch);
            this.tabRealtimeStocks.Controls.Add(this.txtSearch);
            this.tabRealtimeStocks.Controls.Add(this.lblWarehouseFilter);
            this.tabRealtimeStocks.Controls.Add(this.cmbWarehouseFilter);
            this.tabRealtimeStocks.Controls.Add(this.btnSearch);
            this.tabRealtimeStocks.Controls.Add(this.dgvInventoryStocks);
            this.tabRealtimeStocks.Location = new System.Drawing.Point(4, 26);
            this.tabRealtimeStocks.Name = "tabRealtimeStocks";
            this.tabRealtimeStocks.Padding = new System.Windows.Forms.Padding(10);
            this.tabRealtimeStocks.Size = new System.Drawing.Size(952, 630);
            this.tabRealtimeStocks.TabIndex = 0;
            this.tabRealtimeStocks.Text = "Stok Realtime Base Unit";
            this.tabRealtimeStocks.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(10, 15);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(83, 17);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Cari Barang:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(95, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 24);
            this.txtSearch.TabIndex = 1;
            // 
            // lblWarehouseFilter
            // 
            this.lblWarehouseFilter.AutoSize = true;
            this.lblWarehouseFilter.Location = new System.Drawing.Point(315, 15);
            this.lblWarehouseFilter.Name = "lblWarehouseFilter";
            this.lblWarehouseFilter.Size = new System.Drawing.Size(91, 17);
            this.lblWarehouseFilter.TabIndex = 2;
            this.lblWarehouseFilter.Text = "Filter Gudang:";
            // 
            // cmbWarehouseFilter
            // 
            this.cmbWarehouseFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWarehouseFilter.FormattingEnabled = true;
            this.cmbWarehouseFilter.Location = new System.Drawing.Point(410, 12);
            this.cmbWarehouseFilter.Name = "cmbWarehouseFilter";
            this.cmbWarehouseFilter.Size = new System.Drawing.Size(180, 25);
            this.cmbWarehouseFilter.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(605, 10);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 27);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "🔍 Cari";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // dgvInventoryStocks
            // 
            this.dgvInventoryStocks.AllowUserToAddRows = false;
            this.dgvInventoryStocks.AllowUserToDeleteRows = false;
            this.dgvInventoryStocks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventoryStocks.BackgroundColor = System.Drawing.Color.White;
            this.dgvInventoryStocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventoryStocks.Location = new System.Drawing.Point(10, 50);
            this.dgvInventoryStocks.Name = "dgvInventoryStocks";
            this.dgvInventoryStocks.ReadOnly = true;
            this.dgvInventoryStocks.RowTemplate.Height = 35;
            this.dgvInventoryStocks.Size = new System.Drawing.Size(932, 570);
            this.dgvInventoryStocks.TabIndex = 5;
            // 
            // tabCriticalAlerts
            // 
            this.tabCriticalAlerts.Controls.Add(this.dgvCriticalStocks);
            this.tabCriticalAlerts.Location = new System.Drawing.Point(4, 26);
            this.tabCriticalAlerts.Name = "tabCriticalAlerts";
            this.tabCriticalAlerts.Padding = new System.Windows.Forms.Padding(10);
            this.tabCriticalAlerts.Size = new System.Drawing.Size(952, 630);
            this.tabCriticalAlerts.TabIndex = 1;
            this.tabCriticalAlerts.Text = "🚨 Notifikasi Stok Kritis";
            this.tabCriticalAlerts.UseVisualStyleBackColor = true;
            // 
            // dgvCriticalStocks
            // 
            this.dgvCriticalStocks.AllowUserToAddRows = false;
            this.dgvCriticalStocks.AllowUserToDeleteRows = false;
            this.dgvCriticalStocks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCriticalStocks.BackgroundColor = System.Drawing.Color.White;
            this.dgvCriticalStocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCriticalStocks.Location = new System.Drawing.Point(10, 10);
            this.dgvCriticalStocks.Name = "dgvCriticalStocks";
            this.dgvCriticalStocks.ReadOnly = true;
            this.dgvCriticalStocks.RowTemplate.Height = 35;
            this.dgvCriticalStocks.Size = new System.Drawing.Size(932, 610);
            this.dgvCriticalStocks.TabIndex = 0;
            // 
            // tabStockCards
            // 
            this.tabStockCards.Controls.Add(this.lblCardItem);
            this.tabStockCards.Controls.Add(this.cmbCardItems);
            this.tabStockCards.Controls.Add(this.dgvStockCards);
            this.tabStockCards.Location = new System.Drawing.Point(4, 26);
            this.tabStockCards.Name = "tabStockCards";
            this.tabStockCards.Padding = new System.Windows.Forms.Padding(10);
            this.tabStockCards.Size = new System.Drawing.Size(952, 630);
            this.tabStockCards.TabIndex = 2;
            this.tabStockCards.Text = "Kartu Stok Digital";
            this.tabStockCards.UseVisualStyleBackColor = true;
            // 
            // lblCardItem
            // 
            this.lblCardItem.AutoSize = true;
            this.lblCardItem.Location = new System.Drawing.Point(10, 15);
            this.lblCardItem.Name = "lblCardItem";
            this.lblCardItem.Size = new System.Drawing.Size(89, 17);
            this.lblCardItem.TabIndex = 0;
            this.lblCardItem.Text = "Pilih Barang:";
            // 
            // cmbCardItems
            // 
            this.cmbCardItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCardItems.FormattingEnabled = true;
            this.cmbCardItems.Location = new System.Drawing.Point(105, 12);
            this.cmbCardItems.Name = "cmbCardItems";
            this.cmbCardItems.Size = new System.Drawing.Size(350, 25);
            this.cmbCardItems.TabIndex = 1;
            this.cmbCardItems.SelectedIndexChanged += new System.EventHandler(this.CmbCardItems_SelectedIndexChanged);
            // 
            // dgvStockCards
            // 
            this.dgvStockCards.AllowUserToAddRows = false;
            this.dgvStockCards.AllowUserToDeleteRows = false;
            this.dgvStockCards.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStockCards.BackgroundColor = System.Drawing.Color.White;
            this.dgvStockCards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockCards.Location = new System.Drawing.Point(10, 50);
            this.dgvStockCards.Name = "dgvStockCards";
            this.dgvStockCards.ReadOnly = true;
            this.dgvStockCards.RowTemplate.Height = 35;
            this.dgvStockCards.Size = new System.Drawing.Size(932, 570);
            this.dgvStockCards.TabIndex = 2;
            // 
            // tabAdjustments
            // 
            this.tabAdjustments.Controls.Add(this.btnCreateAdjustment);
            this.tabAdjustments.Controls.Add(this.dgvStockAdjustments);
            this.tabAdjustments.Location = new System.Drawing.Point(4, 26);
            this.tabAdjustments.Name = "tabAdjustments";
            this.tabAdjustments.Padding = new System.Windows.Forms.Padding(10);
            this.tabAdjustments.Size = new System.Drawing.Size(952, 630);
            this.tabAdjustments.TabIndex = 3;
            this.tabAdjustments.Text = "Stock Adjustment (Opname)";
            this.tabAdjustments.UseVisualStyleBackColor = true;
            // 
            // btnCreateAdjustment
            // 
            this.btnCreateAdjustment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateAdjustment.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateAdjustment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateAdjustment.FlatAppearance.BorderSize = 0;
            this.btnCreateAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateAdjustment.ForeColor = System.Drawing.Color.White;
            this.btnCreateAdjustment.Location = new System.Drawing.Point(762, 10);
            this.btnCreateAdjustment.Name = "btnCreateAdjustment";
            this.btnCreateAdjustment.Size = new System.Drawing.Size(180, 32);
            this.btnCreateAdjustment.TabIndex = 0;
            this.btnCreateAdjustment.Text = "📋 Input Stock Opname";
            this.btnCreateAdjustment.UseVisualStyleBackColor = false;
            this.btnCreateAdjustment.Click += new System.EventHandler(this.BtnCreateAdjustment_Click);
            // 
            // dgvStockAdjustments
            // 
            this.dgvStockAdjustments.AllowUserToAddRows = false;
            this.dgvStockAdjustments.AllowUserToDeleteRows = false;
            this.dgvStockAdjustments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStockAdjustments.BackgroundColor = System.Drawing.Color.White;
            this.dgvStockAdjustments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockAdjustments.Location = new System.Drawing.Point(10, 50);
            this.dgvStockAdjustments.Name = "dgvStockAdjustments";
            this.dgvStockAdjustments.ReadOnly = true;
            this.dgvStockAdjustments.RowTemplate.Height = 35;
            this.dgvStockAdjustments.Size = new System.Drawing.Size(932, 570);
            this.dgvStockAdjustments.TabIndex = 1;
            // 
            // tabWarehouses
                   this.tabWarehouses.Controls.Add(this.btnDeleteWarehouse);
            this.tabWarehouses.Controls.Add(this.btnEditWarehouse);
            this.tabWarehouses.Controls.Add(this.btnCreateWarehouse);
            this.tabWarehouses.Controls.Add(this.dgvWarehouses);
            this.tabWarehouses.Location = new System.Drawing.Point(4, 24);
            this.tabWarehouses.Name = "tabWarehouses";
            this.tabWarehouses.Padding = new System.Windows.Forms.Padding(10);
            this.tabWarehouses.Size = new System.Drawing.Size(952, 630);
            this.tabWarehouses.TabIndex = 4;
            this.tabWarehouses.Text = "Master Lokasi Gudang";
            this.tabWarehouses.UseVisualStyleBackColor = true;
            // 
            // btnCreateWarehouse
            // 
            this.btnCreateWarehouse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateWarehouse.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateWarehouse.FlatAppearance.BorderSize = 0;
            this.btnCreateWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateWarehouse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreateWarehouse.ForeColor = System.Drawing.Color.White;
            this.btnCreateWarehouse.Location = new System.Drawing.Point(590, 10);
            this.btnCreateWarehouse.Name = "btnCreateWarehouse";
            this.btnCreateWarehouse.Size = new System.Drawing.Size(110, 32);
            this.btnCreateWarehouse.TabIndex = 0;
            this.btnCreateWarehouse.Text = "[F2] ➕ Tambah";
            this.btnCreateWarehouse.UseVisualStyleBackColor = false;
            this.btnCreateWarehouse.Click += new System.EventHandler(this.BtnCreateWarehouse_Click);
            // 
            // btnEditWarehouse
            // 
            this.btnEditWarehouse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditWarehouse.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditWarehouse.FlatAppearance.BorderSize = 0;
            this.btnEditWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditWarehouse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditWarehouse.ForeColor = System.Drawing.Color.Black;
            this.btnEditWarehouse.Location = new System.Drawing.Point(708, 10);
            this.btnEditWarehouse.Name = "btnEditWarehouse";
            this.btnEditWarehouse.Size = new System.Drawing.Size(110, 32);
            this.btnEditWarehouse.TabIndex = 2;
            this.btnEditWarehouse.Text = "[F4] ✏️ Edit";
            this.btnEditWarehouse.UseVisualStyleBackColor = false;
            this.btnEditWarehouse.Click += new System.EventHandler(this.BtnEditWarehouse_Click);
            // 
            // btnDeleteWarehouse
            // 
            this.btnDeleteWarehouse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteWarehouse.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteWarehouse.FlatAppearance.BorderSize = 0;
            this.btnDeleteWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteWarehouse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteWarehouse.ForeColor = System.Drawing.Color.White;
            this.btnDeleteWarehouse.Location = new System.Drawing.Point(825, 10);
            this.btnDeleteWarehouse.Name = "btnDeleteWarehouse";
            this.btnDeleteWarehouse.Size = new System.Drawing.Size(115, 32);
            this.btnDeleteWarehouse.TabIndex = 3;
            this.btnDeleteWarehouse.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteWarehouse.UseVisualStyleBackColor = false;
            this.btnDeleteWarehouse.Click += new System.EventHandler(this.BtnDeleteWarehouse_Click);
            // 
            // dgvWarehouses
            // 
            this.dgvWarehouses.AllowUserToAddRows = false;
            this.dgvWarehouses.AllowUserToDeleteRows = false;
            this.dgvWarehouses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvWarehouses.BackgroundColor = System.Drawing.Color.White;
            this.dgvWarehouses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWarehouses.Location = new System.Drawing.Point(10, 50);
            this.dgvWarehouses.Name = "dgvWarehouses";
            this.dgvWarehouses.ReadOnly = true;
            this.dgvWarehouses.RowTemplate.Height = 35;
            this.dgvWarehouses.Size = new System.Drawing.Size(932, 570);
            this.dgvWarehouses.TabIndex = 1;
            this.dgvWarehouses.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvWarehouses_CellContentClick);
            // 
            // UcWarehouse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlMain);
            this.Name = "UcWarehouse";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabControlMain.ResumeLayout(false);
            this.tabRealtimeStocks.ResumeLayout(false);
            this.tabRealtimeStocks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryStocks)).EndInit();
            this.tabCriticalAlerts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriticalStocks)).EndInit();
            this.tabStockCards.ResumeLayout(false);
            this.tabStockCards.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockCards)).EndInit();
            this.tabAdjustments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockAdjustments)).EndInit();
            this.tabWarehouses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWarehouses)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabRealtimeStocks;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblWarehouseFilter;
        private System.Windows.Forms.ComboBox cmbWarehouseFilter;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvInventoryStocks;
        private System.Windows.Forms.TabPage tabCriticalAlerts;
        private System.Windows.Forms.DataGridView dgvCriticalStocks;
        private System.Windows.Forms.TabPage tabStockCards;
        private System.Windows.Forms.Label lblCardItem;
        private System.Windows.Forms.ComboBox cmbCardItems;
        private System.Windows.Forms.DataGridView dgvStockCards;
        private System.Windows.Forms.TabPage tabAdjustments;
        private System.Windows.Forms.Button btnCreateAdjustment;
        private System.Windows.Forms.DataGridView dgvStockAdjustments;
        private System.Windows.Forms.TabPage tabWarehouses;
        private System.Windows.Forms.Button btnCreateWarehouse;
        private System.Windows.Forms.Button btnEditWarehouse;
        private System.Windows.Forms.Button btnDeleteWarehouse;
        private System.Windows.Forms.DataGridView dgvWarehouses;
    }
}
