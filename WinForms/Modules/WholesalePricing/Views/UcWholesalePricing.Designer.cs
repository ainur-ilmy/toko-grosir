namespace TokoGrosirDesktop.Modules.WholesalePricing.Views
{
    partial class UcWholesalePricing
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
            this.tabPriceLevels = new System.Windows.Forms.TabPage();
            this.lblLevelTitle = new System.Windows.Forms.Label();
            this.btnCreateLevel = new System.Windows.Forms.Button();
            this.btnEditLevel = new System.Windows.Forms.Button();
            this.btnDeleteLevel = new System.Windows.Forms.Button();
            this.dgvPriceLevels = new System.Windows.Forms.DataGridView();
            this.tabTieringPrices = new System.Windows.Forms.TabPage();
            this.lblItemSelect = new System.Windows.Forms.Label();
            this.cmbItems = new System.Windows.Forms.ComboBox();
            this.btnCreateItemPrice = new System.Windows.Forms.Button();
            this.btnEditItemPrice = new System.Windows.Forms.Button();
            this.btnDeleteItemPrice = new System.Windows.Forms.Button();
            this.dgvItemPrices = new System.Windows.Forms.DataGridView();
            this.tabPriceHistories = new System.Windows.Forms.TabPage();
            this.dgvPriceHistories = new System.Windows.Forms.DataGridView();

            this.tabControlMain.SuspendLayout();
            this.tabPriceLevels.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPriceLevels)).BeginInit();
            this.tabTieringPrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemPrices)).BeginInit();
            this.tabPriceHistories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPriceHistories)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPriceLevels);
            this.tabControlMain.Controls.Add(this.tabTieringPrices);
            this.tabControlMain.Controls.Add(this.tabPriceHistories);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tabControlMain.Location = new System.Drawing.Point(10, 10);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPriceLevels
            // 
            this.tabPriceLevels.Controls.Add(this.lblLevelTitle);
            this.tabPriceLevels.Controls.Add(this.btnCreateLevel);
            this.tabPriceLevels.Controls.Add(this.btnEditLevel);
            this.tabPriceLevels.Controls.Add(this.btnDeleteLevel);
            this.tabPriceLevels.Controls.Add(this.dgvPriceLevels);
            this.tabPriceLevels.Location = new System.Drawing.Point(4, 26);
            this.tabPriceLevels.Name = "tabPriceLevels";
            this.tabPriceLevels.Padding = new System.Windows.Forms.Padding(10);
            this.tabPriceLevels.Size = new System.Drawing.Size(952, 630);
            this.tabPriceLevels.TabIndex = 0;
            this.tabPriceLevels.Text = "Master Level Harga";
            this.tabPriceLevels.UseVisualStyleBackColor = true;
            // 
            // lblLevelTitle
            // 
            this.lblLevelTitle.AutoSize = true;
            this.lblLevelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLevelTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblLevelTitle.Location = new System.Drawing.Point(10, 10);
            this.lblLevelTitle.Name = "lblLevelTitle";
            this.lblLevelTitle.Size = new System.Drawing.Size(438, 30);
            this.lblLevelTitle.TabIndex = 0;
            this.lblLevelTitle.Text = "Master Level Harga (ECER, GROSIR, PARTAI)";
            // 
            // btnCreateLevel
            // 
            this.btnCreateLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateLevel.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateLevel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateLevel.FlatAppearance.BorderSize = 0;
            this.btnCreateLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCreateLevel.ForeColor = System.Drawing.Color.White;
            this.btnCreateLevel.Location = new System.Drawing.Point(460, 10);
            this.btnCreateLevel.Name = "btnCreateLevel";
            this.btnCreateLevel.Size = new System.Drawing.Size(150, 35);
            this.btnCreateLevel.TabIndex = 1;
            this.btnCreateLevel.Text = "[F2] ➕ Tambah";
            this.btnCreateLevel.UseVisualStyleBackColor = false;
            this.btnCreateLevel.Click += new System.EventHandler(this.BtnCreateLevel_Click);
            // 
            // btnEditLevel
            // 
            this.btnEditLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditLevel.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditLevel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditLevel.FlatAppearance.BorderSize = 0;
            this.btnEditLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEditLevel.ForeColor = System.Drawing.Color.Black;
            this.btnEditLevel.Location = new System.Drawing.Point(620, 10);
            this.btnEditLevel.Name = "btnEditLevel";
            this.btnEditLevel.Size = new System.Drawing.Size(150, 35);
            this.btnEditLevel.TabIndex = 2;
            this.btnEditLevel.Text = "[F4] ✏️ Edit";
            this.btnEditLevel.UseVisualStyleBackColor = false;
            this.btnEditLevel.Click += new System.EventHandler(this.BtnEditLevel_Click);
            // 
            // btnDeleteLevel
            // 
            this.btnDeleteLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteLevel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteLevel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteLevel.FlatAppearance.BorderSize = 0;
            this.btnDeleteLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDeleteLevel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteLevel.Location = new System.Drawing.Point(780, 10);
            this.btnDeleteLevel.Name = "btnDeleteLevel";
            this.btnDeleteLevel.Size = new System.Drawing.Size(155, 35);
            this.btnDeleteLevel.TabIndex = 3;
            this.btnDeleteLevel.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteLevel.UseVisualStyleBackColor = false;
            this.btnDeleteLevel.Click += new System.EventHandler(this.BtnDeleteLevel_Click);
            // 
            // dgvPriceLevels
            // 
            this.dgvPriceLevels.AllowUserToAddRows = false;
            this.dgvPriceLevels.AllowUserToDeleteRows = false;
            this.dgvPriceLevels.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPriceLevels.BackgroundColor = System.Drawing.Color.White;
            this.dgvPriceLevels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPriceLevels.Location = new System.Drawing.Point(10, 55);
            this.dgvPriceLevels.Name = "dgvPriceLevels";
            this.dgvPriceLevels.ReadOnly = true;
            this.dgvPriceLevels.RowTemplate.Height = 35;
            this.dgvPriceLevels.Size = new System.Drawing.Size(932, 565);
            this.dgvPriceLevels.TabIndex = 4;
            // 
            // tabTieringPrices
            // 
            this.tabTieringPrices.Controls.Add(this.lblItemSelect);
            this.tabTieringPrices.Controls.Add(this.cmbItems);
            this.tabTieringPrices.Controls.Add(this.btnCreateItemPrice);
            this.tabTieringPrices.Controls.Add(this.btnEditItemPrice);
            this.tabTieringPrices.Controls.Add(this.btnDeleteItemPrice);
            this.tabTieringPrices.Controls.Add(this.dgvItemPrices);
            this.tabTieringPrices.Location = new System.Drawing.Point(4, 26);
            this.tabTieringPrices.Name = "tabTieringPrices";
            this.tabTieringPrices.Padding = new System.Windows.Forms.Padding(10);
            this.tabTieringPrices.Size = new System.Drawing.Size(952, 630);
            this.tabTieringPrices.TabIndex = 1;
            this.tabTieringPrices.Text = "Matriks Harga Tiering Barang";
            this.tabTieringPrices.UseVisualStyleBackColor = true;
            // 
            // lblItemSelect
            // 
            this.lblItemSelect.AutoSize = true;
            this.lblItemSelect.Location = new System.Drawing.Point(10, 15);
            this.lblItemSelect.Name = "lblItemSelect";
            this.lblItemSelect.Size = new System.Drawing.Size(89, 17);
            this.lblItemSelect.TabIndex = 0;
            this.lblItemSelect.Text = "Pilih Barang:";
            // 
            // cmbItems
            // 
            this.cmbItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItems.FormattingEnabled = true;
            this.cmbItems.Location = new System.Drawing.Point(105, 12);
            this.cmbItems.Name = "cmbItems";
            this.cmbItems.Size = new System.Drawing.Size(340, 25);
            this.cmbItems.TabIndex = 1;
            this.cmbItems.SelectedIndexChanged += new System.EventHandler(this.CmbItems_SelectedIndexChanged);
            // 
            // btnCreateItemPrice
            // 
            this.btnCreateItemPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateItemPrice.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateItemPrice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateItemPrice.FlatAppearance.BorderSize = 0;
            this.btnCreateItemPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateItemPrice.ForeColor = System.Drawing.Color.White;
            this.btnCreateItemPrice.Location = new System.Drawing.Point(460, 10);
            this.btnCreateItemPrice.Name = "btnCreateItemPrice";
            this.btnCreateItemPrice.Size = new System.Drawing.Size(150, 32);
            this.btnCreateItemPrice.TabIndex = 2;
            this.btnCreateItemPrice.Text = "[F2] ➕ Tambah Tier";
            this.btnCreateItemPrice.UseVisualStyleBackColor = false;
            this.btnCreateItemPrice.Click += new System.EventHandler(this.BtnCreateItemPrice_Click);
            // 
            // btnEditItemPrice
            // 
            this.btnEditItemPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditItemPrice.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditItemPrice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditItemPrice.FlatAppearance.BorderSize = 0;
            this.btnEditItemPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditItemPrice.ForeColor = System.Drawing.Color.Black;
            this.btnEditItemPrice.Location = new System.Drawing.Point(620, 10);
            this.btnEditItemPrice.Name = "btnEditItemPrice";
            this.btnEditItemPrice.Size = new System.Drawing.Size(150, 32);
            this.btnEditItemPrice.TabIndex = 3;
            this.btnEditItemPrice.Text = "[F4] ✏️ Edit Tier";
            this.btnEditItemPrice.UseVisualStyleBackColor = false;
            this.btnEditItemPrice.Click += new System.EventHandler(this.BtnEditItemPrice_Click);
            // 
            // btnDeleteItemPrice
            // 
            this.btnDeleteItemPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteItemPrice.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteItemPrice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteItemPrice.FlatAppearance.BorderSize = 0;
            this.btnDeleteItemPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteItemPrice.ForeColor = System.Drawing.Color.White;
            this.btnDeleteItemPrice.Location = new System.Drawing.Point(780, 10);
            this.btnDeleteItemPrice.Name = "btnDeleteItemPrice";
            this.btnDeleteItemPrice.Size = new System.Drawing.Size(155, 32);
            this.btnDeleteItemPrice.TabIndex = 4;
            this.btnDeleteItemPrice.Text = "[F8] 🗑️ Hapus Tier";
            this.btnDeleteItemPrice.UseVisualStyleBackColor = false;
            this.btnDeleteItemPrice.Click += new System.EventHandler(this.BtnDeleteItemPrice_Click);
            // 
            // dgvItemPrices
            // 
            this.dgvItemPrices.AllowUserToAddRows = false;
            this.dgvItemPrices.AllowUserToDeleteRows = false;
            this.dgvItemPrices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItemPrices.BackgroundColor = System.Drawing.Color.White;
            this.dgvItemPrices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemPrices.Location = new System.Drawing.Point(10, 50);
            this.dgvItemPrices.Name = "dgvItemPrices";
            this.dgvItemPrices.ReadOnly = true;
            this.dgvItemPrices.RowTemplate.Height = 35;
            this.dgvItemPrices.Size = new System.Drawing.Size(932, 570);
            this.dgvItemPrices.TabIndex = 5;
            // 
            // tabPriceHistories
            // 
            this.tabPriceHistories.Controls.Add(this.dgvPriceHistories);
            this.tabPriceHistories.Location = new System.Drawing.Point(4, 26);
            this.tabPriceHistories.Name = "tabPriceHistories";
            this.tabPriceHistories.Padding = new System.Windows.Forms.Padding(10);
            this.tabPriceHistories.Size = new System.Drawing.Size(952, 630);
            this.tabPriceHistories.TabIndex = 2;
            this.tabPriceHistories.Text = "Histori Fluktuasi Harga";
            this.tabPriceHistories.UseVisualStyleBackColor = true;
            // 
            // dgvPriceHistories
            // 
            this.dgvPriceHistories.AllowUserToAddRows = false;
            this.dgvPriceHistories.AllowUserToDeleteRows = false;
            this.dgvPriceHistories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPriceHistories.BackgroundColor = System.Drawing.Color.White;
            this.dgvPriceHistories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPriceHistories.Location = new System.Drawing.Point(10, 10);
            this.dgvPriceHistories.Name = "dgvPriceHistories";
            this.dgvPriceHistories.ReadOnly = true;
            this.dgvPriceHistories.RowTemplate.Height = 35;
            this.dgvPriceHistories.Size = new System.Drawing.Size(932, 610);
            this.dgvPriceHistories.TabIndex = 0;
            // 
            // UcWholesalePricing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlMain);
            this.Name = "UcWholesalePricing";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabControlMain.ResumeLayout(false);
            this.tabPriceLevels.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPriceLevels)).EndInit();
            this.tabTieringPrices.ResumeLayout(false);
            this.tabTieringPrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemPrices)).EndInit();
            this.tabPriceHistories.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPriceHistories)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPriceLevels;
        private System.Windows.Forms.Label lblLevelTitle;
        private System.Windows.Forms.Button btnCreateLevel;
        private System.Windows.Forms.Button btnEditLevel;
        private System.Windows.Forms.Button btnDeleteLevel;
        private System.Windows.Forms.DataGridView dgvPriceLevels;
        private System.Windows.Forms.TabPage tabTieringPrices;
        private System.Windows.Forms.Label lblItemSelect;
        private System.Windows.Forms.ComboBox cmbItems;
        private System.Windows.Forms.Button btnCreateItemPrice;
        private System.Windows.Forms.Button btnEditItemPrice;
        private System.Windows.Forms.Button btnDeleteItemPrice;
        private System.Windows.Forms.DataGridView dgvItemPrices;
        private System.Windows.Forms.TabPage tabPriceHistories;
        private System.Windows.Forms.DataGridView dgvPriceHistories;
    }
}
