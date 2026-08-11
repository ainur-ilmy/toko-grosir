namespace TokoGrosirDesktop
{
    partial class FrmMain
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
            panelSidebar = new System.Windows.Forms.Panel();
            btnToggleSidebar = new System.Windows.Forms.Button();
            lblBrand = new System.Windows.Forms.Label();
            lblUserSession = new System.Windows.Forms.Label();
            btnNavPos = new System.Windows.Forms.Button();
            btnNavBarang = new System.Windows.Forms.Button();
            btnNavKategori = new System.Windows.Forms.Button();
            btnNavHarga = new System.Windows.Forms.Button();
            btnNavEntitas = new System.Windows.Forms.Button();
            btnNavWarehouse = new System.Windows.Forms.Button();
            btnNavPurchasing = new System.Windows.Forms.Button();
            btnNavSalesCredit = new System.Windows.Forms.Button();
            btnNavUsers = new System.Windows.Forms.Button();
            btnNavSettings = new System.Windows.Forms.Button();
            btnNavReports = new System.Windows.Forms.Button();
            btnLogout = new System.Windows.Forms.Button();
            panelMainContent = new System.Windows.Forms.Panel();
            panelSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            panelSidebar.Controls.Add(btnToggleSidebar);
            panelSidebar.Controls.Add(lblBrand);
            panelSidebar.Controls.Add(lblUserSession);
            panelSidebar.Controls.Add(btnNavPos);
            panelSidebar.Controls.Add(btnNavBarang);
            panelSidebar.Controls.Add(btnNavKategori);
            panelSidebar.Controls.Add(btnNavHarga);
            panelSidebar.Controls.Add(btnNavEntitas);
            panelSidebar.Controls.Add(btnNavWarehouse);
            panelSidebar.Controls.Add(btnNavPurchasing);
            panelSidebar.Controls.Add(btnNavSalesCredit);
            panelSidebar.Controls.Add(btnNavUsers);
            panelSidebar.Controls.Add(btnNavSettings);
            panelSidebar.Controls.Add(btnNavReports);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            panelSidebar.Location = new System.Drawing.Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new System.Drawing.Size(260, 800);
            panelSidebar.TabIndex = 0;
            // 
            // btnToggleSidebar
            // 
            btnToggleSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            btnToggleSidebar.BackColor = System.Drawing.Color.FromArgb(52, 58, 64);
            btnToggleSidebar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnToggleSidebar.FlatAppearance.BorderSize = 0;
            btnToggleSidebar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnToggleSidebar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnToggleSidebar.ForeColor = System.Drawing.Color.White;
            btnToggleSidebar.Location = new System.Drawing.Point(215, 10);
            btnToggleSidebar.Name = "btnToggleSidebar";
            btnToggleSidebar.Size = new System.Drawing.Size(38, 38);
            btnToggleSidebar.TabIndex = 0;
            btnToggleSidebar.Text = "◀";
            btnToggleSidebar.UseVisualStyleBackColor = false;
            btnToggleSidebar.Click += new System.EventHandler(this.BtnToggleSidebar_Click);
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblBrand.ForeColor = System.Drawing.Color.White;
            lblBrand.Location = new System.Drawing.Point(12, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new System.Drawing.Size(190, 28);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "🛒 TOKO GROSIR";
            // 
            // lblUserSession
            // 
            lblUserSession.AutoSize = true;
            lblUserSession.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblUserSession.ForeColor = System.Drawing.Color.FromArgb(173, 181, 189);
            lblUserSession.Location = new System.Drawing.Point(12, 45);
            lblUserSession.Name = "lblUserSession";
            lblUserSession.Size = new System.Drawing.Size(170, 19);
            lblUserSession.TabIndex = 2;
            lblUserSession.Text = "User: Admin (SUPERADMIN)";
            // 
            // btnNavPos
            // 
            btnNavPos.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavPos.FlatAppearance.BorderSize = 0;
            btnNavPos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavPos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavPos.ForeColor = System.Drawing.Color.White;
            btnNavPos.Location = new System.Drawing.Point(10, 80);
            btnNavPos.Name = "btnNavPos";
            btnNavPos.Size = new System.Drawing.Size(240, 42);
            btnNavPos.TabIndex = 3;
            btnNavPos.Text = "💳 Kasir POS";
            btnNavPos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavPos.UseVisualStyleBackColor = true;
            btnNavPos.Click += new System.EventHandler(this.BtnNavPos_Click);
            // 
            // btnNavBarang
            // 
            btnNavBarang.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavBarang.FlatAppearance.BorderSize = 0;
            btnNavBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavBarang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavBarang.ForeColor = System.Drawing.Color.White;
            btnNavBarang.Location = new System.Drawing.Point(10, 128);
            btnNavBarang.Name = "btnNavBarang";
            btnNavBarang.Size = new System.Drawing.Size(240, 42);
            btnNavBarang.TabIndex = 4;
            btnNavBarang.Text = "📦 Katalog Barang";
            btnNavBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavBarang.UseVisualStyleBackColor = true;
            btnNavBarang.Click += new System.EventHandler(this.BtnNavBarang_Click);
            // 
            // btnNavKategori
            // 
            btnNavKategori.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavKategori.FlatAppearance.BorderSize = 0;
            btnNavKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavKategori.ForeColor = System.Drawing.Color.White;
            btnNavKategori.Location = new System.Drawing.Point(10, 176);
            btnNavKategori.Name = "btnNavKategori";
            btnNavKategori.Size = new System.Drawing.Size(240, 42);
            btnNavKategori.TabIndex = 5;
            btnNavKategori.Text = "🏷️ Kategori & Satuan";
            btnNavKategori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavKategori.UseVisualStyleBackColor = true;
            btnNavKategori.Click += new System.EventHandler(this.BtnNavKategori_Click);
            // 
            // btnNavHarga
            // 
            btnNavHarga.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavHarga.FlatAppearance.BorderSize = 0;
            btnNavHarga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavHarga.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavHarga.ForeColor = System.Drawing.Color.White;
            btnNavHarga.Location = new System.Drawing.Point(10, 224);
            btnNavHarga.Name = "btnNavHarga";
            btnNavHarga.Size = new System.Drawing.Size(240, 42);
            btnNavHarga.TabIndex = 6;
            btnNavHarga.Text = "💲 Harga Grosir Tiering";
            btnNavHarga.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavHarga.UseVisualStyleBackColor = true;
            btnNavHarga.Click += new System.EventHandler(this.BtnNavHarga_Click);
            // 
            // btnNavEntitas
            // 
            btnNavEntitas.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavEntitas.FlatAppearance.BorderSize = 0;
            btnNavEntitas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavEntitas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavEntitas.ForeColor = System.Drawing.Color.White;
            btnNavEntitas.Location = new System.Drawing.Point(10, 272);
            btnNavEntitas.Name = "btnNavEntitas";
            btnNavEntitas.Size = new System.Drawing.Size(240, 42);
            btnNavEntitas.TabIndex = 7;
            btnNavEntitas.Text = "👥 Customer Supplier";
            btnNavEntitas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavEntitas.UseVisualStyleBackColor = true;
            btnNavEntitas.Click += new System.EventHandler(this.BtnNavEntitas_Click);
            // 
            // btnNavWarehouse
            // 
            btnNavWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavWarehouse.FlatAppearance.BorderSize = 0;
            btnNavWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavWarehouse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavWarehouse.ForeColor = System.Drawing.Color.White;
            btnNavWarehouse.Location = new System.Drawing.Point(10, 320);
            btnNavWarehouse.Name = "btnNavWarehouse";
            btnNavWarehouse.Size = new System.Drawing.Size(240, 42);
            btnNavWarehouse.TabIndex = 8;
            btnNavWarehouse.Text = "🏬 Stok Warehouse";
            btnNavWarehouse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavWarehouse.UseVisualStyleBackColor = true;
            btnNavWarehouse.Click += new System.EventHandler(this.BtnNavWarehouse_Click);
            // 
            // btnNavPurchasing
            // 
            btnNavPurchasing.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavPurchasing.FlatAppearance.BorderSize = 0;
            btnNavPurchasing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavPurchasing.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavPurchasing.ForeColor = System.Drawing.Color.White;
            btnNavPurchasing.Location = new System.Drawing.Point(10, 368);
            btnNavPurchasing.Name = "btnNavPurchasing";
            btnNavPurchasing.Size = new System.Drawing.Size(240, 42);
            btnNavPurchasing.TabIndex = 9;
            btnNavPurchasing.Text = "🛒 Purchasing PO";
            btnNavPurchasing.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavPurchasing.UseVisualStyleBackColor = true;
            btnNavPurchasing.Click += new System.EventHandler(this.BtnNavPurchasing_Click);
            // 
            // btnNavSalesCredit
            // 
            btnNavSalesCredit.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavSalesCredit.FlatAppearance.BorderSize = 0;
            btnNavSalesCredit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavSalesCredit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavSalesCredit.ForeColor = System.Drawing.Color.White;
            btnNavSalesCredit.Location = new System.Drawing.Point(10, 416);
            btnNavSalesCredit.Name = "btnNavSalesCredit";
            btnNavSalesCredit.Size = new System.Drawing.Size(240, 42);
            btnNavSalesCredit.TabIndex = 10;
            btnNavSalesCredit.Text = "📜 Piutang Retur Sales";
            btnNavSalesCredit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavSalesCredit.UseVisualStyleBackColor = true;
            btnNavSalesCredit.Click += new System.EventHandler(this.BtnNavSalesCredit_Click);
            // 
            // btnNavUsers
            // 
            btnNavUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavUsers.FlatAppearance.BorderSize = 0;
            btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavUsers.ForeColor = System.Drawing.Color.White;
            btnNavUsers.Location = new System.Drawing.Point(10, 464);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Size = new System.Drawing.Size(240, 42);
            btnNavUsers.TabIndex = 11;
            btnNavUsers.Text = "🔑 User Management";
            btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavUsers.UseVisualStyleBackColor = true;
            btnNavUsers.Click += new System.EventHandler(this.BtnNavUsers_Click);
            // 
            // btnNavSettings
            // 
            btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavSettings.FlatAppearance.BorderSize = 0;
            btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavSettings.ForeColor = System.Drawing.Color.White;
            btnNavSettings.Location = new System.Drawing.Point(10, 512);
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Size = new System.Drawing.Size(240, 42);
            btnNavSettings.TabIndex = 12;
            btnNavSettings.Text = "⚙️ System Settings";
            btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavSettings.UseVisualStyleBackColor = true;
            btnNavSettings.Click += new System.EventHandler(this.BtnNavSettings_Click);
            // 
            // btnNavReports
            // 
            btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNavReports.FlatAppearance.BorderSize = 0;
            btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNavReports.ForeColor = System.Drawing.Color.White;
            btnNavReports.Location = new System.Drawing.Point(10, 560);
            btnNavReports.Name = "btnNavReports";
            btnNavReports.Size = new System.Drawing.Size(240, 42);
            btnNavReports.TabIndex = 13;
            btnNavReports.Text = "📊 Laporan Analitik";
            btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnNavReports.UseVisualStyleBackColor = true;
            btnNavReports.Click += new System.EventHandler(this.BtnNavReports_Click);
            // 
            // btnLogout
            // 
            btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Location = new System.Drawing.Point(10, 740);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(240, 45);
            btnLogout.TabIndex = 14;
            btnLogout.Text = "🚪 KELUAR / LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // panelMainContent
            // 
            panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMainContent.Location = new System.Drawing.Point(260, 0);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Size = new System.Drawing.Size(1100, 800);
            panelMainContent.TabIndex = 1;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1360, 800);
            Controls.Add(panelMainContent);
            Controls.Add(panelSidebar);
            Name = "FrmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Toko Grosir Desktop v1.0";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnToggleSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblUserSession;
        private System.Windows.Forms.Button btnNavPos;
        private System.Windows.Forms.Button btnNavBarang;
        private System.Windows.Forms.Button btnNavKategori;
        private System.Windows.Forms.Button btnNavHarga;
        private System.Windows.Forms.Button btnNavEntitas;
        private System.Windows.Forms.Button btnNavWarehouse;
        private System.Windows.Forms.Button btnNavPurchasing;
        private System.Windows.Forms.Button btnNavSalesCredit;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavSettings;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelMainContent;
    }
}
