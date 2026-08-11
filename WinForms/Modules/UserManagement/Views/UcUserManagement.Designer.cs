namespace TokoGrosirDesktop.Modules.UserManagement.Views
{
    partial class UcUserManagement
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
            this.tabUserManagement = new System.Windows.Forms.TabControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilterRole = new System.Windows.Forms.Label();
            this.cmbFilterRole = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnCreateUser = new System.Windows.Forms.Button();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.tabPermissions = new System.Windows.Forms.TabPage();
            this.lblPermTitle = new System.Windows.Forms.Label();
            this.lblSelectRole = new System.Windows.Forms.Label();
            this.cmbPermRole = new System.Windows.Forms.ComboBox();
            this.dgvPermissions = new System.Windows.Forms.DataGridView();
            this.btnSavePermissions = new System.Windows.Forms.Button();
            
            this.tabUserManagement.SuspendLayout();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabPermissions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.SuspendLayout();
            // 
            // tabUserManagement
            // 
            this.tabUserManagement.Controls.Add(this.tabUsers);
            this.tabUserManagement.Controls.Add(this.tabPermissions);
            this.tabUserManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabUserManagement.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabUserManagement.Location = new System.Drawing.Point(10, 10);
            this.tabUserManagement.Name = "tabUserManagement";
            this.tabUserManagement.SelectedIndex = 0;
            this.tabUserManagement.Size = new System.Drawing.Size(960, 660);
            this.tabUserManagement.TabIndex = 0;
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.White;
            this.tabUsers.Controls.Add(this.lblTitle);
            this.tabUsers.Controls.Add(this.lblSearch);
            this.tabUsers.Controls.Add(this.txtSearch);
            this.tabUsers.Controls.Add(this.lblFilterRole);
            this.tabUsers.Controls.Add(this.cmbFilterRole);
            this.tabUsers.Controls.Add(this.lblFilterStatus);
            this.tabUsers.Controls.Add(this.cmbFilterStatus);
            this.tabUsers.Controls.Add(this.btnSearch);
            this.tabUsers.Controls.Add(this.btnCreateUser);
            this.tabUsers.Controls.Add(this.btnEditUser);
            this.tabUsers.Controls.Add(this.btnDeleteUser);
            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Location = new System.Drawing.Point(4, 26);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(15);
            this.tabUsers.Size = new System.Drawing.Size(952, 630);
            this.tabUsers.TabIndex = 0;
            this.tabUsers.Text = "Manajemen Staff";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(315, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manajemen Pengguna & Staff";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSearch.Location = new System.Drawing.Point(15, 60);
            this.lblSearch.Name = "lblSearch";

            this.lblSearch.Size = new System.Drawing.Size(89, 15);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Cari Staff:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(15, 80);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 24);
            this.txtSearch.TabIndex = 2;
            // 
            // lblFilterRole
            // 
            this.lblFilterRole.AutoSize = true;
            this.lblFilterRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblFilterRole.Location = new System.Drawing.Point(230, 60);
            this.lblFilterRole.Name = "lblFilterRole";
            this.lblFilterRole.Size = new System.Drawing.Size(35, 15);
            this.lblFilterRole.TabIndex = 3;
            this.lblFilterRole.Text = "Role:";
            // 
            // cmbFilterRole
            // 
            this.cmbFilterRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterRole.FormattingEnabled = true;
            this.cmbFilterRole.Items.AddRange(new object[] {
            "SEMUA",
            "SUPERADMIN",
            "ADMIN",
            "GUDANG",
            "KASIR"});
            this.cmbFilterRole.Location = new System.Drawing.Point(230, 80);
            this.cmbFilterRole.Name = "cmbFilterRole";
            this.cmbFilterRole.Size = new System.Drawing.Size(140, 25);
            this.cmbFilterRole.TabIndex = 4;
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblFilterStatus.Location = new System.Drawing.Point(385, 60);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(46, 15);
            this.lblFilterStatus.TabIndex = 5;
            this.lblFilterStatus.Text = "Status:";
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.FormattingEnabled = true;
            this.cmbFilterStatus.Items.AddRange(new object[] {
            "SEMUA",
            "AKTIF",
            "NONAKTIF"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(385, 80);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(120, 25);
            this.cmbFilterStatus.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(520, 78);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 27);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "🔍 Cari";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // btnCreateUser
            // 
            this.btnCreateUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateUser.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateUser.FlatAppearance.BorderSize = 0;
            this.btnCreateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCreateUser.ForeColor = System.Drawing.Color.White;
            this.btnCreateUser.Location = new System.Drawing.Point(610, 75);
            this.btnCreateUser.Name = "btnCreateUser";
            this.btnCreateUser.Size = new System.Drawing.Size(100, 32);
            this.btnCreateUser.TabIndex = 8;
            this.btnCreateUser.Text = "[F2] ➕ Tambah";
            this.btnCreateUser.UseVisualStyleBackColor = false;
            this.btnCreateUser.Click += new System.EventHandler(this.BtnCreateUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditUser.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditUser.FlatAppearance.BorderSize = 0;
            this.btnEditUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEditUser.ForeColor = System.Drawing.Color.Black;
            this.btnEditUser.Location = new System.Drawing.Point(715, 75);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(100, 32);
            this.btnEditUser.TabIndex = 9;
            this.btnEditUser.Text = "[F4] ✏️ Edit";
            this.btnEditUser.UseVisualStyleBackColor = false;
            this.btnEditUser.Click += new System.EventHandler(this.BtnEditUser_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(820, 75);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(115, 32);
            this.btnDeleteUser.TabIndex = 10;
            this.btnDeleteUser.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.BtnDeleteUser_Click);
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(15, 120);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowTemplate.Height = 35;
            this.dgvUsers.Size = new System.Drawing.Size(920, 490);
            this.dgvUsers.TabIndex = 9;
            // 
            // tabPermissions
            // 
            this.tabPermissions.BackColor = System.Drawing.Color.White;
            this.tabPermissions.Controls.Add(this.lblPermTitle);
            this.tabPermissions.Controls.Add(this.lblSelectRole);
            this.tabPermissions.Controls.Add(this.cmbPermRole);
            this.tabPermissions.Controls.Add(this.dgvPermissions);
            this.tabPermissions.Controls.Add(this.btnSavePermissions);
            this.tabPermissions.Location = new System.Drawing.Point(4, 26);
            this.tabPermissions.Name = "tabPermissions";
            this.tabPermissions.Padding = new System.Windows.Forms.Padding(15);
            this.tabPermissions.Size = new System.Drawing.Size(952, 630);
            this.tabPermissions.TabIndex = 1;
            this.tabPermissions.Text = "Pengaturan Hak Akses (Role Permissions)";
            // 
            // lblPermTitle
            // 
            this.lblPermTitle.AutoSize = true;
            this.lblPermTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPermTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblPermTitle.Location = new System.Drawing.Point(15, 15);
            this.lblPermTitle.Name = "lblPermTitle";
            this.lblPermTitle.Size = new System.Drawing.Size(347, 30);
            this.lblPermTitle.TabIndex = 0;
            this.lblPermTitle.Text = "Matriks Hak Akses Granular Role";
            // 
            // lblSelectRole
            // 
            this.lblSelectRole.AutoSize = true;
            this.lblSelectRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSelectRole.Location = new System.Drawing.Point(15, 65);
            this.lblSelectRole.Name = "lblSelectRole";
            this.lblSelectRole.Size = new System.Drawing.Size(76, 17);
            this.lblSelectRole.TabIndex = 1;
            this.lblSelectRole.Text = "Pilih Role:";
            // 
            // cmbPermRole
            // 
            this.cmbPermRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPermRole.FormattingEnabled = true;
            this.cmbPermRole.Items.AddRange(new object[] {
            "ADMIN",
            "GUDANG",
            "KASIR"});
            this.cmbPermRole.Location = new System.Drawing.Point(100, 62);
            this.cmbPermRole.Name = "cmbPermRole";
            this.cmbPermRole.Size = new System.Drawing.Size(180, 25);
            this.cmbPermRole.TabIndex = 2;
            this.cmbPermRole.SelectedIndexChanged += new System.EventHandler(this.CmbPermRole_SelectedIndexChanged);
            // 
            // dgvPermissions
            // 
            this.dgvPermissions.AllowUserToAddRows = false;
            this.dgvPermissions.AllowUserToDeleteRows = false;
            this.dgvPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermissions.BackgroundColor = System.Drawing.Color.White;
            this.dgvPermissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPermissions.Location = new System.Drawing.Point(15, 105);
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.RowTemplate.Height = 35;
            this.dgvPermissions.Size = new System.Drawing.Size(920, 450);
            this.dgvPermissions.TabIndex = 3;
            // 
            // btnSavePermissions
            // 
            this.btnSavePermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSavePermissions.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnSavePermissions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePermissions.FlatAppearance.BorderSize = 0;
            this.btnSavePermissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePermissions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSavePermissions.ForeColor = System.Drawing.Color.White;
            this.btnSavePermissions.Location = new System.Drawing.Point(15, 570);
            this.btnSavePermissions.Name = "btnSavePermissions";
            this.btnSavePermissions.Size = new System.Drawing.Size(200, 40);
            this.btnSavePermissions.TabIndex = 4;
            this.btnSavePermissions.Text = "💾 SIMPAN HAK AKSES";
            this.btnSavePermissions.UseVisualStyleBackColor = false;
            this.btnSavePermissions.Click += new System.EventHandler(this.BtnSavePermissions_Click);
            // 
            // UcUserManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabUserManagement);
            this.Name = "UcUserManagement";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabUserManagement.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabPermissions.ResumeLayout(false);
            this.tabPermissions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabUserManagement;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabPermissions;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilterRole;
        private System.Windows.Forms.ComboBox cmbFilterRole;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnCreateUser;
        private System.Windows.Forms.Button btnEditUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Label lblPermTitle;
        private System.Windows.Forms.Label lblSelectRole;
        private System.Windows.Forms.ComboBox cmbPermRole;
        private System.Windows.Forms.DataGridView dgvPermissions;
        private System.Windows.Forms.Button btnSavePermissions;
    }
}
