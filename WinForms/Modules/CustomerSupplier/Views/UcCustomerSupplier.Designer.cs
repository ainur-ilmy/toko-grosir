namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    partial class UcCustomerSupplier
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
            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.lblCustSearch = new System.Windows.Forms.Label();
            this.txtCustSearch = new System.Windows.Forms.TextBox();
            this.btnCustSearch = new System.Windows.Forms.Button();
            this.btnCreateCustomer = new System.Windows.Forms.Button();
            this.btnEditCustomer = new System.Windows.Forms.Button();
            this.btnDeleteCustomer = new System.Windows.Forms.Button();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.tabSuppliers = new System.Windows.Forms.TabPage();
            this.lblSuppSearch = new System.Windows.Forms.Label();
            this.txtSuppSearch = new System.Windows.Forms.TextBox();
            this.btnSuppSearch = new System.Windows.Forms.Button();
            this.btnCreateSupplier = new System.Windows.Forms.Button();
            this.btnEditSupplier = new System.Windows.Forms.Button();
            this.btnDeleteSupplier = new System.Windows.Forms.Button();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();

            this.tabControlMain.SuspendLayout();
            this.tabCustomers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.tabSuppliers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabCustomers);
            this.tabControlMain.Controls.Add(this.tabSuppliers);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tabControlMain.Location = new System.Drawing.Point(10, 10);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(960, 660);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabCustomers
            // 
            this.tabCustomers.Controls.Add(this.lblCustSearch);
            this.tabCustomers.Controls.Add(this.txtCustSearch);
            this.tabCustomers.Controls.Add(this.btnCustSearch);
            this.tabCustomers.Controls.Add(this.btnCreateCustomer);
            this.tabCustomers.Controls.Add(this.btnEditCustomer);
            this.tabCustomers.Controls.Add(this.btnDeleteCustomer);
            this.tabCustomers.Controls.Add(this.dgvCustomers);
            this.tabCustomers.Location = new System.Drawing.Point(4, 26);
            this.tabCustomers.Name = "tabCustomers";
            this.tabCustomers.Padding = new System.Windows.Forms.Padding(10);
            this.tabCustomers.Size = new System.Drawing.Size(952, 630);
            this.tabCustomers.TabIndex = 0;
            this.tabCustomers.Text = "Master Customer (Pelanggan)";
            this.tabCustomers.UseVisualStyleBackColor = true;
            // 
            // lblCustSearch
            // 
            this.lblCustSearch.AutoSize = true;
            this.lblCustSearch.Location = new System.Drawing.Point(10, 15);
            this.lblCustSearch.Name = "lblCustSearch";
            this.lblCustSearch.Size = new System.Drawing.Size(102, 17);
            this.lblCustSearch.TabIndex = 0;
            this.lblCustSearch.Text = "Cari Pelanggan:";
            // 
            // txtCustSearch
            // 
            this.txtCustSearch.Location = new System.Drawing.Point(118, 12);
            this.txtCustSearch.Name = "txtCustSearch";
            this.txtCustSearch.Size = new System.Drawing.Size(250, 24);
            this.txtCustSearch.TabIndex = 1;
            // 
            // btnCustSearch
            // 
            this.btnCustSearch.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnCustSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustSearch.FlatAppearance.BorderSize = 0;
            this.btnCustSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustSearch.ForeColor = System.Drawing.Color.White;
            this.btnCustSearch.Location = new System.Drawing.Point(380, 10);
            this.btnCustSearch.Name = "btnCustSearch";
            this.btnCustSearch.Size = new System.Drawing.Size(100, 27);
            this.btnCustSearch.TabIndex = 2;
            this.btnCustSearch.Text = "[F5] 🔍 Cari";
            this.btnCustSearch.UseVisualStyleBackColor = false;
            this.btnCustSearch.Click += new System.EventHandler(this.BtnCustSearch_Click);
            // 
            // btnCreateCustomer
            // 
            this.btnCreateCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateCustomer.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateCustomer.FlatAppearance.BorderSize = 0;
            this.btnCreateCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCreateCustomer.Location = new System.Drawing.Point(460, 10);
            this.btnCreateCustomer.Name = "btnCreateCustomer";
            this.btnCreateCustomer.Size = new System.Drawing.Size(150, 32);
            this.btnCreateCustomer.TabIndex = 3;
            this.btnCreateCustomer.Text = "[F2] ➕ Tambah";
            this.btnCreateCustomer.UseVisualStyleBackColor = false;
            this.btnCreateCustomer.Click += new System.EventHandler(this.BtnCreateCustomer_Click);
            // 
            // btnEditCustomer
            // 
            this.btnEditCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditCustomer.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditCustomer.FlatAppearance.BorderSize = 0;
            this.btnEditCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditCustomer.ForeColor = System.Drawing.Color.Black;
            this.btnEditCustomer.Location = new System.Drawing.Point(620, 10);
            this.btnEditCustomer.Name = "btnEditCustomer";
            this.btnEditCustomer.Size = new System.Drawing.Size(150, 32);
            this.btnEditCustomer.TabIndex = 5;
            this.btnEditCustomer.Text = "[F4] ✏️ Edit";
            this.btnEditCustomer.UseVisualStyleBackColor = false;
            this.btnEditCustomer.Click += new System.EventHandler(this.BtnEditCustomer_Click);
            // 
            // btnDeleteCustomer
            // 
            this.btnDeleteCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteCustomer.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteCustomer.FlatAppearance.BorderSize = 0;
            this.btnDeleteCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCustomer.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCustomer.Location = new System.Drawing.Point(780, 10);
            this.btnDeleteCustomer.Name = "btnDeleteCustomer";
            this.btnDeleteCustomer.Size = new System.Drawing.Size(160, 32);
            this.btnDeleteCustomer.TabIndex = 6;
            this.btnDeleteCustomer.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteCustomer.UseVisualStyleBackColor = false;
            this.btnDeleteCustomer.Click += new System.EventHandler(this.BtnDeleteCustomer_Click);
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomers.Location = new System.Drawing.Point(10, 50);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowTemplate.Height = 35;
            this.dgvCustomers.Size = new System.Drawing.Size(932, 570);
            this.dgvCustomers.TabIndex = 4;
            // 
            // tabSuppliers
            // 
            this.tabSuppliers.Controls.Add(this.lblSuppSearch);
            this.tabSuppliers.Controls.Add(this.txtSuppSearch);
            this.tabSuppliers.Controls.Add(this.btnSuppSearch);
            this.tabSuppliers.Controls.Add(this.btnCreateSupplier);
            this.tabSuppliers.Controls.Add(this.btnEditSupplier);
            this.tabSuppliers.Controls.Add(this.btnDeleteSupplier);
            this.tabSuppliers.Controls.Add(this.dgvSuppliers);
            this.tabSuppliers.Location = new System.Drawing.Point(4, 26);
            this.tabSuppliers.Name = "tabSuppliers";
            this.tabSuppliers.Padding = new System.Windows.Forms.Padding(10);
            this.tabSuppliers.Size = new System.Drawing.Size(952, 630);
            this.tabSuppliers.TabIndex = 1;
            this.tabSuppliers.Text = "Master Supplier";
            this.tabSuppliers.UseVisualStyleBackColor = true;
            // 
            // lblSuppSearch
            // 
            this.lblSuppSearch.AutoSize = true;
            this.lblSuppSearch.Location = new System.Drawing.Point(10, 15);
            this.lblSuppSearch.Name = "lblSuppSearch";
            this.lblSuppSearch.Size = new System.Drawing.Size(90, 17);
            this.lblSuppSearch.TabIndex = 0;
            this.lblSuppSearch.Text = "Cari Supplier:";
            // 
            // txtSuppSearch
            // 
            this.txtSuppSearch.Location = new System.Drawing.Point(105, 12);
            this.txtSuppSearch.Name = "txtSuppSearch";
            this.txtSuppSearch.Size = new System.Drawing.Size(250, 24);
            this.txtSuppSearch.TabIndex = 1;
            // 
            // btnSuppSearch
            // 
            this.btnSuppSearch.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnSuppSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuppSearch.FlatAppearance.BorderSize = 0;
            this.btnSuppSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuppSearch.ForeColor = System.Drawing.Color.White;
            this.btnSuppSearch.Location = new System.Drawing.Point(365, 10);
            this.btnSuppSearch.Name = "btnSuppSearch";
            this.btnSuppSearch.Size = new System.Drawing.Size(100, 27);
            this.btnSuppSearch.TabIndex = 2;
            this.btnSuppSearch.Text = "[F5] 🔍 Cari";
            this.btnSuppSearch.UseVisualStyleBackColor = false;
            this.btnSuppSearch.Click += new System.EventHandler(this.BtnSuppSearch_Click);
            // 
            // btnCreateSupplier
            // 
            this.btnCreateSupplier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateSupplier.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateSupplier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateSupplier.FlatAppearance.BorderSize = 0;
            this.btnCreateSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateSupplier.ForeColor = System.Drawing.Color.White;
            this.btnCreateSupplier.Location = new System.Drawing.Point(460, 10);
            this.btnCreateSupplier.Name = "btnCreateSupplier";
            this.btnCreateSupplier.Size = new System.Drawing.Size(150, 32);
            this.btnCreateSupplier.TabIndex = 3;
            this.btnCreateSupplier.Text = "[F2] ➕ Tambah";
            this.btnCreateSupplier.UseVisualStyleBackColor = false;
            this.btnCreateSupplier.Click += new System.EventHandler(this.BtnCreateSupplier_Click);
            // 
            // btnEditSupplier
            // 
            this.btnEditSupplier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditSupplier.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditSupplier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditSupplier.FlatAppearance.BorderSize = 0;
            this.btnEditSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditSupplier.ForeColor = System.Drawing.Color.Black;
            this.btnEditSupplier.Location = new System.Drawing.Point(620, 10);
            this.btnEditSupplier.Name = "btnEditSupplier";
            this.btnEditSupplier.Size = new System.Drawing.Size(150, 32);
            this.btnEditSupplier.TabIndex = 5;
            this.btnEditSupplier.Text = "[F4] ✏️ Edit";
            this.btnEditSupplier.UseVisualStyleBackColor = false;
            this.btnEditSupplier.Click += new System.EventHandler(this.BtnEditSupplier_Click);
            // 
            // btnDeleteSupplier
            // 
            this.btnDeleteSupplier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSupplier.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteSupplier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSupplier.FlatAppearance.BorderSize = 0;
            this.btnDeleteSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSupplier.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSupplier.Location = new System.Drawing.Point(780, 10);
            this.btnDeleteSupplier.Name = "btnDeleteSupplier";
            this.btnDeleteSupplier.Size = new System.Drawing.Size(160, 32);
            this.btnDeleteSupplier.TabIndex = 6;
            this.btnDeleteSupplier.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteSupplier.UseVisualStyleBackColor = false;
            this.btnDeleteSupplier.Click += new System.EventHandler(this.BtnDeleteSupplier_Click);
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.AllowUserToAddRows = false;
            this.dgvSuppliers.AllowUserToDeleteRows = false;
            this.dgvSuppliers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSuppliers.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuppliers.Location = new System.Drawing.Point(10, 50);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.RowTemplate.Height = 35;
            this.dgvSuppliers.Size = new System.Drawing.Size(932, 570);
            this.dgvSuppliers.TabIndex = 4;
            // 
            // UcCustomerSupplier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlMain);
            this.Name = "UcCustomerSupplier";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabControlMain.ResumeLayout(false);
            this.tabCustomers.ResumeLayout(false);
            this.tabCustomers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.tabSuppliers.ResumeLayout(false);
            this.tabSuppliers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabCustomers;
        private System.Windows.Forms.Label lblCustSearch;
        private System.Windows.Forms.TextBox txtCustSearch;
        private System.Windows.Forms.Button btnCustSearch;
        private System.Windows.Forms.Button btnCreateCustomer;
        private System.Windows.Forms.Button btnEditCustomer;
        private System.Windows.Forms.Button btnDeleteCustomer;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.TabPage tabSuppliers;
        private System.Windows.Forms.Label lblSuppSearch;
        private System.Windows.Forms.TextBox txtSuppSearch;
        private System.Windows.Forms.Button btnSuppSearch;
        private System.Windows.Forms.Button btnCreateSupplier;
        private System.Windows.Forms.Button btnEditSupplier;
        private System.Windows.Forms.Button btnDeleteSupplier;
        private System.Windows.Forms.DataGridView dgvSuppliers;
    }
}
