namespace TokoGrosirDesktop.Modules.Auth.Views
{
    partial class UcProfileSettings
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
            tabSettings = new TabControl();
            tabProfile = new TabPage();
            lblTitle = new Label();
            picProfile = new PictureBox();
            btnBrowsePhoto = new Button();
            lblUsernameLabel = new Label();
            lblUsernameVal = new Label();
            lblRoleLabel = new Label();
            lblRoleVal = new Label();
            lblNewName = new Label();
            txtNewName = new TextBox();
            lblNewPassword = new Label();
            txtNewPassword = new TextBox();
            btnSaveProfile = new Button();
            tabSessions = new TabPage();
            dgvSessions = new DataGridView();
            btnRefreshSessions = new Button();
            tabActivities = new TabPage();
            dgvActivities = new DataGridView();
            btnRefreshActivities = new Button();
            tabSettings.SuspendLayout();
            tabProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            tabSessions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            tabActivities.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivities).BeginInit();
            SuspendLayout();
            // 
            // tabSettings
            // 
            tabSettings.Controls.Add(tabProfile);
            tabSettings.Controls.Add(tabSessions);
            tabSettings.Controls.Add(tabActivities);
            tabSettings.Dock = DockStyle.Fill;
            tabSettings.Font = new Font("Segoe UI", 9.5F);
            tabSettings.Location = new Point(14, 17);
            tabSettings.Margin = new Padding(4, 5, 4, 5);
            tabSettings.Name = "tabSettings";
            tabSettings.SelectedIndex = 0;
            tabSettings.Size = new Size(1372, 1099);
            tabSettings.TabIndex = 0;
            // 
            // tabProfile
            // 
            tabProfile.BackColor = Color.White;
            tabProfile.Controls.Add(lblTitle);
            tabProfile.Controls.Add(picProfile);
            tabProfile.Controls.Add(btnBrowsePhoto);
            tabProfile.Controls.Add(lblUsernameLabel);
            tabProfile.Controls.Add(lblUsernameVal);
            tabProfile.Controls.Add(lblRoleLabel);
            tabProfile.Controls.Add(lblRoleVal);
            tabProfile.Controls.Add(lblNewName);
            tabProfile.Controls.Add(txtNewName);
            tabProfile.Controls.Add(lblNewPassword);
            tabProfile.Controls.Add(txtNewPassword);
            tabProfile.Controls.Add(btnSaveProfile);
            tabProfile.Location = new Point(4, 34);
            tabProfile.Margin = new Padding(4, 5, 4, 5);
            tabProfile.Name = "tabProfile";
            tabProfile.Padding = new Padding(29, 33, 29, 33);
            tabProfile.Size = new Size(1364, 1061);
            tabProfile.TabIndex = 0;
            tabProfile.Text = "Profil & Keamanan";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(13, 110, 253);
            lblTitle.Location = new Point(29, 33);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(458, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Pengaturan Profil & Keamanan";
            // 
            // picProfile
            // 
            picProfile.BackColor = Color.FromArgb(240, 240, 240);
            picProfile.BorderStyle = BorderStyle.FixedSingle;
            picProfile.Location = new Point(36, 125);
            picProfile.Margin = new Padding(4, 5, 4, 5);
            picProfile.Name = "picProfile";
            picProfile.Size = new Size(213, 249);
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.TabIndex = 1;
            picProfile.TabStop = false;
            // 
            // btnBrowsePhoto
            // 
            btnBrowsePhoto.BackColor = Color.FromArgb(108, 117, 125);
            btnBrowsePhoto.Cursor = Cursors.Hand;
            btnBrowsePhoto.FlatAppearance.BorderSize = 0;
            btnBrowsePhoto.FlatStyle = FlatStyle.Flat;
            btnBrowsePhoto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBrowsePhoto.ForeColor = Color.White;
            btnBrowsePhoto.Location = new Point(36, 392);
            btnBrowsePhoto.Margin = new Padding(4, 5, 4, 5);
            btnBrowsePhoto.Name = "btnBrowsePhoto";
            btnBrowsePhoto.Size = new Size(214, 50);
            btnBrowsePhoto.TabIndex = 2;
            btnBrowsePhoto.Text = "Pilih Foto...";
            btnBrowsePhoto.UseVisualStyleBackColor = false;
            btnBrowsePhoto.Click += BtnBrowsePhoto_Click;
            // 
            // lblUsernameLabel
            // 
            lblUsernameLabel.AutoSize = true;
            lblUsernameLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsernameLabel.Location = new Point(300, 125);
            lblUsernameLabel.Margin = new Padding(4, 0, 4, 0);
            lblUsernameLabel.Name = "lblUsernameLabel";
            lblUsernameLabel.Size = new Size(106, 25);
            lblUsernameLabel.TabIndex = 3;
            lblUsernameLabel.Text = "Username:";
            // 
            // lblUsernameVal
            // 
            lblUsernameVal.AutoSize = true;
            lblUsernameVal.Location = new Point(457, 125);
            lblUsernameVal.Margin = new Padding(4, 0, 4, 0);
            lblUsernameVal.Name = "lblUsernameVal";
            lblUsernameVal.Size = new Size(30, 25);
            lblUsernameVal.TabIndex = 4;
            lblUsernameVal.Text = "sa";
            // 
            // lblRoleLabel
            // 
            lblRoleLabel.AutoSize = true;
            lblRoleLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoleLabel.Location = new Point(300, 183);
            lblRoleLabel.Margin = new Padding(4, 0, 4, 0);
            lblRoleLabel.Name = "lblRoleLabel";
            lblRoleLabel.Size = new Size(56, 25);
            lblRoleLabel.TabIndex = 5;
            lblRoleLabel.Text = "Role:";
            // 
            // lblRoleVal
            // 
            lblRoleVal.AutoSize = true;
            lblRoleVal.Location = new Point(457, 183);
            lblRoleVal.Margin = new Padding(4, 0, 4, 0);
            lblRoleVal.Name = "lblRoleVal";
            lblRoleVal.Size = new Size(128, 25);
            lblRoleVal.TabIndex = 6;
            lblRoleVal.Text = "SUPERADMIN";
            // 
            // lblNewName
            // 
            lblNewName.AutoSize = true;
            lblNewName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNewName.Location = new Point(300, 250);
            lblNewName.Margin = new Padding(4, 0, 4, 0);
            lblNewName.Name = "lblNewName";
            lblNewName.Size = new Size(121, 25);
            lblNewName.TabIndex = 7;
            lblNewName.Text = "Nama Anda:";
            // 
            // txtNewName
            // 
            txtNewName.Location = new Point(300, 292);
            txtNewName.Margin = new Padding(4, 5, 4, 5);
            txtNewName.Name = "txtNewName";
            txtNewName.Size = new Size(498, 33);
            txtNewName.TabIndex = 8;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNewPassword.Location = new Point(300, 358);
            lblNewPassword.Margin = new Padding(4, 0, 4, 0);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(274, 25);
            lblNewPassword.TabIndex = 9;
            lblNewPassword.Text = "Ubah Password (Kosongkan):";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(300, 400);
            txtNewPassword.Margin = new Padding(4, 5, 4, 5);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '●';
            txtNewPassword.Size = new Size(498, 33);
            txtNewPassword.TabIndex = 10;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.FromArgb(13, 110, 253);
            btnSaveProfile.Cursor = Cursors.Hand;
            btnSaveProfile.FlatAppearance.BorderSize = 0;
            btnSaveProfile.FlatStyle = FlatStyle.Flat;
            btnSaveProfile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSaveProfile.ForeColor = Color.White;
            btnSaveProfile.Location = new Point(300, 483);
            btnSaveProfile.Margin = new Padding(4, 5, 4, 5);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(257, 67);
            btnSaveProfile.TabIndex = 11;
            btnSaveProfile.Text = "SIMPAN PERUBAHAN";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += BtnSaveProfile_Click;
            // 
            // tabSessions
            // 
            tabSessions.BackColor = Color.White;
            tabSessions.Controls.Add(dgvSessions);
            tabSessions.Controls.Add(btnRefreshSessions);
            tabSessions.Location = new Point(4, 34);
            tabSessions.Margin = new Padding(4, 5, 4, 5);
            tabSessions.Name = "tabSessions";
            tabSessions.Padding = new Padding(21, 25, 21, 25);
            tabSessions.Size = new Size(1364, 1061);
            tabSessions.TabIndex = 1;
            tabSessions.Text = "Sesi Aktif";
            // 
            // dgvSessions
            // 
            dgvSessions.AllowUserToAddRows = false;
            dgvSessions.AllowUserToDeleteRows = false;
            dgvSessions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSessions.BackgroundColor = Color.White;
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSessions.Location = new Point(21, 100);
            dgvSessions.Margin = new Padding(4, 5, 4, 5);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.ReadOnly = true;
            dgvSessions.RowHeadersWidth = 62;
            dgvSessions.RowTemplate.Height = 35;
            dgvSessions.Size = new Size(1318, 924);
            dgvSessions.TabIndex = 1;
            dgvSessions.CellContentClick += DgvSessions_CellContentClick;
            // 
            // btnRefreshSessions
            // 
            btnRefreshSessions.BackColor = Color.FromArgb(13, 110, 253);
            btnRefreshSessions.Cursor = Cursors.Hand;
            btnRefreshSessions.FlatAppearance.BorderSize = 0;
            btnRefreshSessions.FlatStyle = FlatStyle.Flat;
            btnRefreshSessions.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshSessions.ForeColor = Color.White;
            btnRefreshSessions.Location = new Point(21, 25);
            btnRefreshSessions.Margin = new Padding(4, 5, 4, 5);
            btnRefreshSessions.Name = "btnRefreshSessions";
            btnRefreshSessions.Size = new Size(171, 50);
            btnRefreshSessions.TabIndex = 0;
            btnRefreshSessions.Text = "🔄 Refresh Sesi";
            btnRefreshSessions.UseVisualStyleBackColor = false;
            btnRefreshSessions.Click += BtnRefreshSessions_Click;
            // 
            // tabActivities
            // 
            tabActivities.BackColor = Color.White;
            tabActivities.Controls.Add(dgvActivities);
            tabActivities.Controls.Add(btnRefreshActivities);
            tabActivities.Location = new Point(4, 34);
            tabActivities.Margin = new Padding(4, 5, 4, 5);
            tabActivities.Name = "tabActivities";
            tabActivities.Size = new Size(1364, 1061);
            tabActivities.TabIndex = 2;
            tabActivities.Text = "Log Aktivitas";
            // 
            // dgvActivities
            // 
            dgvActivities.AllowUserToAddRows = false;
            dgvActivities.AllowUserToDeleteRows = false;
            dgvActivities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvActivities.BackgroundColor = Color.White;
            dgvActivities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivities.Location = new Point(21, 100);
            dgvActivities.Margin = new Padding(4, 5, 4, 5);
            dgvActivities.Name = "dgvActivities";
            dgvActivities.ReadOnly = true;
            dgvActivities.RowHeadersWidth = 62;
            dgvActivities.RowTemplate.Height = 30;
            dgvActivities.Size = new Size(1318, 924);
            dgvActivities.TabIndex = 1;
            // 
            // btnRefreshActivities
            // 
            btnRefreshActivities.BackColor = Color.FromArgb(13, 110, 253);
            btnRefreshActivities.Cursor = Cursors.Hand;
            btnRefreshActivities.FlatAppearance.BorderSize = 0;
            btnRefreshActivities.FlatStyle = FlatStyle.Flat;
            btnRefreshActivities.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshActivities.ForeColor = Color.White;
            btnRefreshActivities.Location = new Point(21, 25);
            btnRefreshActivities.Margin = new Padding(4, 5, 4, 5);
            btnRefreshActivities.Name = "btnRefreshActivities";
            btnRefreshActivities.Size = new Size(171, 50);
            btnRefreshActivities.TabIndex = 0;
            btnRefreshActivities.Text = "🔄 Refresh Log";
            btnRefreshActivities.UseVisualStyleBackColor = false;
            btnRefreshActivities.Click += BtnRefreshActivities_Click;
            // 
            // UcProfileSettings
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(tabSettings);
            Margin = new Padding(4, 5, 4, 5);
            Name = "UcProfileSettings";
            Padding = new Padding(14, 17, 14, 17);
            Size = new Size(1400, 1133);
            tabSettings.ResumeLayout(false);
            tabProfile.ResumeLayout(false);
            tabProfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
            tabSessions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            tabActivities.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvActivities).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabSettings;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.TabPage tabSessions;
        private System.Windows.Forms.TabPage tabActivities;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picProfile;
        private System.Windows.Forms.Button btnBrowsePhoto;
        private System.Windows.Forms.Label lblUsernameLabel;
        private System.Windows.Forms.Label lblUsernameVal;
        private System.Windows.Forms.Label lblRoleLabel;
        private System.Windows.Forms.Label lblRoleVal;
        private System.Windows.Forms.Label lblNewName;
        private System.Windows.Forms.TextBox txtNewName;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.Button btnRefreshSessions;
        private System.Windows.Forms.DataGridView dgvActivities;
        private System.Windows.Forms.Button btnRefreshActivities;
    }
}
