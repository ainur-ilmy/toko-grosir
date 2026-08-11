namespace TokoGrosirDesktop.Modules.SystemSettings.Views
{
    partial class UcSystemSettings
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
            this.tabStoreProfile = new System.Windows.Forms.TabPage();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.txtStoreName = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblFooter = new System.Windows.Forms.Label();
            this.txtFooter = new System.Windows.Forms.TextBox();
            this.btnSaveStore = new System.Windows.Forms.Button();
            this.tabPaymentMethods = new System.Windows.Forms.TabPage();
            this.btnCreatePaymentMethod = new System.Windows.Forms.Button();
            this.dgvPaymentMethods = new System.Windows.Forms.DataGridView();
            this.tabBackups = new System.Windows.Forms.TabPage();
            this.btnCreateBackup = new System.Windows.Forms.Button();
            this.dgvBackups = new System.Windows.Forms.DataGridView();

            this.tabControlMain.SuspendLayout();
            this.tabStoreProfile.SuspendLayout();
            this.tabPaymentMethods.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentMethods)).BeginInit();
            this.tabBackups.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabStoreProfile);
            this.tabControlMain.Controls.Add(this.tabPaymentMethods);
            this.tabControlMain.Controls.Add(this.tabBackups);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tabControlMain.Location = new System.Drawing.Point(10, 10);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabStoreProfile
            // 
            this.tabStoreProfile.Controls.Add(this.btnSaveStore);
            this.tabStoreProfile.Controls.Add(this.txtFooter);
            this.tabStoreProfile.Controls.Add(this.lblFooter);
            this.tabStoreProfile.Controls.Add(this.txtPhone);
            this.tabStoreProfile.Controls.Add(this.lblPhone);
            this.tabStoreProfile.Controls.Add(this.txtAddress);
            this.tabStoreProfile.Controls.Add(this.lblAddress);
            this.tabStoreProfile.Controls.Add(this.txtStoreName);
            this.tabStoreProfile.Controls.Add(this.lblStoreName);
            this.tabStoreProfile.Location = new System.Drawing.Point(4, 26);
            this.tabStoreProfile.Name = "tabStoreProfile";
            this.tabStoreProfile.Padding = new System.Windows.Forms.Padding(20);
            this.tabStoreProfile.Size = new System.Drawing.Size(952, 630);
            this.tabStoreProfile.TabIndex = 0;
            this.tabStoreProfile.Text = "Pengaturan Profil Toko";
            this.tabStoreProfile.UseVisualStyleBackColor = true;
            // 
            // lblStoreName
            // 
            this.lblStoreName.AutoSize = true;
            this.lblStoreName.Location = new System.Drawing.Point(20, 20);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Size = new System.Drawing.Size(81, 17);
            this.lblStoreName.TabIndex = 0;
            this.lblStoreName.Text = "Nama Toko:";
            // 
            // txtStoreName
            // 
            this.txtStoreName.Location = new System.Drawing.Point(20, 42);
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.Size = new System.Drawing.Size(450, 24);
            this.txtStoreName.TabIndex = 1;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(20, 80);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(89, 17);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Alamat Toko:";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(20, 102);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(450, 24);
            this.txtAddress.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 140);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(86, 17);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "No Telepon:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(20, 162);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(450, 24);
            this.txtPhone.TabIndex = 5;
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.Location = new System.Drawing.Point(20, 200);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(199, 17);
            this.lblFooter.TabIndex = 6;
            this.lblFooter.Text = "Footer / Pesan Nota Struk POS:";
            // 
            // txtFooter
            // 
            this.txtFooter.Location = new System.Drawing.Point(20, 222);
            this.txtFooter.Multiline = true;
            this.txtFooter.Name = "txtFooter";
            this.txtFooter.Size = new System.Drawing.Size(450, 80);
            this.txtFooter.TabIndex = 7;
            // 
            // btnSaveStore
            // 
            this.btnSaveStore.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnSaveStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveStore.FlatAppearance.BorderSize = 0;
            this.btnSaveStore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveStore.ForeColor = System.Drawing.Color.White;
            this.btnSaveStore.Location = new System.Drawing.Point(20, 320);
            this.btnSaveStore.Name = "btnSaveStore";
            this.btnSaveStore.Size = new System.Drawing.Size(180, 35);
            this.btnSaveStore.TabIndex = 8;
            this.btnSaveStore.Text = "💾 SIMPAN PROFIL";
            this.btnSaveStore.UseVisualStyleBackColor = false;
            this.btnSaveStore.Click += new System.EventHandler(this.BtnSaveStore_Click);
            // 
            // tabPaymentMethods
            // 
            this.tabPaymentMethods.Controls.Add(this.btnCreatePaymentMethod);
            this.tabPaymentMethods.Controls.Add(this.dgvPaymentMethods);
            this.tabPaymentMethods.Location = new System.Drawing.Point(4, 26);
            this.tabPaymentMethods.Name = "tabPaymentMethods";
            this.tabPaymentMethods.Padding = new System.Windows.Forms.Padding(10);
            this.tabPaymentMethods.Size = new System.Drawing.Size(952, 630);
            this.tabPaymentMethods.TabIndex = 1;
            this.tabPaymentMethods.Text = "Metode Pembayaran (POS)";
            this.tabPaymentMethods.UseVisualStyleBackColor = true;
            // 
            // btnCreatePaymentMethod
            // 
            this.btnCreatePaymentMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreatePaymentMethod.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreatePaymentMethod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreatePaymentMethod.FlatAppearance.BorderSize = 0;
            this.btnCreatePaymentMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatePaymentMethod.ForeColor = System.Drawing.Color.White;
            this.btnCreatePaymentMethod.Location = new System.Drawing.Point(742, 10);
            this.btnCreatePaymentMethod.Name = "btnCreatePaymentMethod";
            this.btnCreatePaymentMethod.Size = new System.Drawing.Size(200, 32);
            this.btnCreatePaymentMethod.TabIndex = 0;
            this.btnCreatePaymentMethod.Text = "➕ Tambah Metode Bayar";
            this.btnCreatePaymentMethod.UseVisualStyleBackColor = false;
            this.btnCreatePaymentMethod.Click += new System.EventHandler(this.BtnCreatePaymentMethod_Click);
            // 
            // dgvPaymentMethods
            // 
            this.dgvPaymentMethods.AllowUserToAddRows = false;
            this.dgvPaymentMethods.AllowUserToDeleteRows = false;
            this.dgvPaymentMethods.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPaymentMethods.BackgroundColor = System.Drawing.Color.White;
            this.dgvPaymentMethods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaymentMethods.Location = new System.Drawing.Point(10, 50);
            this.dgvPaymentMethods.Name = "dgvPaymentMethods";
            this.dgvPaymentMethods.ReadOnly = true;
            this.dgvPaymentMethods.RowTemplate.Height = 35;
            this.dgvPaymentMethods.Size = new System.Drawing.Size(932, 570);
            this.dgvPaymentMethods.TabIndex = 1;
            this.dgvPaymentMethods.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvPaymentMethods_CellContentClick);
            // 
            // tabBackups
            // 
            this.tabBackups.Controls.Add(this.btnCreateBackup);
            this.tabBackups.Controls.Add(this.dgvBackups);
            this.tabBackups.Location = new System.Drawing.Point(4, 26);
            this.tabBackups.Name = "tabBackups";
            this.tabBackups.Padding = new System.Windows.Forms.Padding(10);
            this.tabBackups.Size = new System.Drawing.Size(952, 630);
            this.tabBackups.TabIndex = 2;
            this.tabBackups.Text = "Backup & Restore Database";
            this.tabBackups.UseVisualStyleBackColor = true;
            // 
            // btnCreateBackup
            // 
            this.btnCreateBackup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateBackup.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnCreateBackup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateBackup.FlatAppearance.BorderSize = 0;
            this.btnCreateBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateBackup.ForeColor = System.Drawing.Color.White;
            this.btnCreateBackup.Location = new System.Drawing.Point(742, 10);
            this.btnCreateBackup.Name = "btnCreateBackup";
            this.btnCreateBackup.Size = new System.Drawing.Size(200, 32);
            this.btnCreateBackup.TabIndex = 0;
            this.btnCreateBackup.Text = "📦 Buat Backup Database";
            this.btnCreateBackup.UseVisualStyleBackColor = false;
            this.btnCreateBackup.Click += new System.EventHandler(this.BtnCreateBackup_Click);
            // 
            // dgvBackups
            // 
            this.dgvBackups.AllowUserToAddRows = false;
            this.dgvBackups.AllowUserToDeleteRows = false;
            this.dgvBackups.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBackups.BackgroundColor = System.Drawing.Color.White;
            this.dgvBackups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBackups.Location = new System.Drawing.Point(10, 50);
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.ReadOnly = true;
            this.dgvBackups.RowTemplate.Height = 35;
            this.dgvBackups.Size = new System.Drawing.Size(932, 570);
            this.dgvBackups.TabIndex = 1;
            // 
            // UcSystemSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlMain);
            this.Name = "UcSystemSettings";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabControlMain.ResumeLayout(false);
            this.tabStoreProfile.ResumeLayout(false);
            this.tabStoreProfile.PerformLayout();
            this.tabPaymentMethods.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentMethods)).EndInit();
            this.tabBackups.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabStoreProfile;
        private System.Windows.Forms.Label lblStoreName;
        private System.Windows.Forms.TextBox txtStoreName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.TextBox txtFooter;
        private System.Windows.Forms.Button btnSaveStore;
        private System.Windows.Forms.TabPage tabPaymentMethods;
        private System.Windows.Forms.Button btnCreatePaymentMethod;
        private System.Windows.Forms.DataGridView dgvPaymentMethods;
        private System.Windows.Forms.TabPage tabBackups;
        private System.Windows.Forms.Button btnCreateBackup;
        private System.Windows.Forms.DataGridView dgvBackups;
    }
}
