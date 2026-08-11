namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    partial class UcMasterKategoriSatuan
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabCategories = new System.Windows.Forms.TabPage();
            this.lblCatTitle = new System.Windows.Forms.Label();
            this.btnCreateCategory = new System.Windows.Forms.Button();
            this.btnEditCategory = new System.Windows.Forms.Button();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.tabUnits = new System.Windows.Forms.TabPage();
            this.lblUnitTitle = new System.Windows.Forms.Label();
            this.btnCreateUnit = new System.Windows.Forms.Button();
            this.btnEditUnit = new System.Windows.Forms.Button();
            this.btnDeleteUnit = new System.Windows.Forms.Button();
            this.dgvUnits = new System.Windows.Forms.DataGridView();

            this.tabMain.SuspendLayout();
            this.tabCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.tabUnits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnits)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabCategories);
            this.tabMain.Controls.Add(this.tabUnits);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabMain.Location = new System.Drawing.Point(10, 10);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(960, 660);
            this.tabMain.TabIndex = 0;
            // 
            // tabCategories
            // 
            this.tabCategories.BackColor = System.Drawing.Color.White;
            this.tabCategories.Controls.Add(this.lblCatTitle);
            this.tabCategories.Controls.Add(this.btnCreateCategory);
            this.tabCategories.Controls.Add(this.btnEditCategory);
            this.tabCategories.Controls.Add(this.btnDeleteCategory);
            this.tabCategories.Controls.Add(this.dgvCategories);
            this.tabCategories.Location = new System.Drawing.Point(4, 26);
            this.tabCategories.Name = "tabCategories";
            this.tabCategories.Padding = new System.Windows.Forms.Padding(15);
            this.tabCategories.Size = new System.Drawing.Size(952, 630);
            this.tabCategories.TabIndex = 0;
            this.tabCategories.Text = "Kategori & Sub-Kategori";
            // 
            // lblCatTitle
            // 
            this.lblCatTitle.AutoSize = true;
            this.lblCatTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCatTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblCatTitle.Location = new System.Drawing.Point(15, 15);
            this.lblCatTitle.Name = "lblCatTitle";
            this.lblCatTitle.Size = new System.Drawing.Size(360, 30);
            this.lblCatTitle.TabIndex = 0;
            this.lblCatTitle.Text = "Master Kategori & Sub-Kategori";
            // 
            // btnCreateCategory
            // 
            this.btnCreateCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateCategory.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateCategory.FlatAppearance.BorderSize = 0;
            this.btnCreateCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCreateCategory.ForeColor = System.Drawing.Color.White;
            this.btnCreateCategory.Location = new System.Drawing.Point(460, 15);
            this.btnCreateCategory.Name = "btnCreateCategory";
            this.btnCreateCategory.Size = new System.Drawing.Size(150, 35);
            this.btnCreateCategory.TabIndex = 1;
            this.btnCreateCategory.Text = "[F2] ➕ Tambah";
            this.btnCreateCategory.UseVisualStyleBackColor = false;
            this.btnCreateCategory.Click += new System.EventHandler(this.BtnCreateCategory_Click);
            // 
            // btnEditCategory
            // 
            this.btnEditCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditCategory.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditCategory.FlatAppearance.BorderSize = 0;
            this.btnEditCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEditCategory.ForeColor = System.Drawing.Color.Black;
            this.btnEditCategory.Location = new System.Drawing.Point(620, 15);
            this.btnEditCategory.Name = "btnEditCategory";
            this.btnEditCategory.Size = new System.Drawing.Size(150, 35);
            this.btnEditCategory.TabIndex = 3;
            this.btnEditCategory.Text = "[F4] ✏️ Edit";
            this.btnEditCategory.UseVisualStyleBackColor = false;
            this.btnEditCategory.Click += new System.EventHandler(this.BtnEditCategory_Click);
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteCategory.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteCategory.FlatAppearance.BorderSize = 0;
            this.btnDeleteCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDeleteCategory.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCategory.Location = new System.Drawing.Point(780, 15);
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Size = new System.Drawing.Size(155, 35);
            this.btnDeleteCategory.TabIndex = 4;
            this.btnDeleteCategory.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteCategory.UseVisualStyleBackColor = false;
            this.btnDeleteCategory.Click += new System.EventHandler(this.BtnDeleteCategory_Click);
            // 
            // dgvCategories
            // 
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategories.Location = new System.Drawing.Point(15, 65);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.RowTemplate.Height = 35;
            this.dgvCategories.Size = new System.Drawing.Size(920, 550);
            this.dgvCategories.TabIndex = 2;
            // 
            // tabUnits
            // 
            this.tabUnits.BackColor = System.Drawing.Color.White;
            this.tabUnits.Controls.Add(this.lblUnitTitle);
            this.tabUnits.Controls.Add(this.btnCreateUnit);
            this.tabUnits.Controls.Add(this.btnEditUnit);
            this.tabUnits.Controls.Add(this.btnDeleteUnit);
            this.tabUnits.Controls.Add(this.dgvUnits);
            this.tabUnits.Location = new System.Drawing.Point(4, 26);
            this.tabUnits.Name = "tabUnits";
            this.tabUnits.Padding = new System.Windows.Forms.Padding(15);
            this.tabUnits.Size = new System.Drawing.Size(952, 630);
            this.tabUnits.TabIndex = 1;
            this.tabUnits.Text = "Satuan Kemasan (Units)";
            // 
            // lblUnitTitle
            // 
            this.lblUnitTitle.AutoSize = true;
            this.lblUnitTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUnitTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblUnitTitle.Location = new System.Drawing.Point(15, 15);
            this.lblUnitTitle.Name = "lblUnitTitle";
            this.lblUnitTitle.Size = new System.Drawing.Size(438, 30);
            this.lblUnitTitle.TabIndex = 0;
            this.lblUnitTitle.Text = "Master Satuan Kemasan (PCS, PACK, DUS)";
            // 
            // btnCreateUnit
            // 
            this.btnCreateUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateUnit.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnCreateUnit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateUnit.FlatAppearance.BorderSize = 0;
            this.btnCreateUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCreateUnit.ForeColor = System.Drawing.Color.White;
            this.btnCreateUnit.Location = new System.Drawing.Point(460, 15);
            this.btnCreateUnit.Name = "btnCreateUnit";
            this.btnCreateUnit.Size = new System.Drawing.Size(150, 35);
            this.btnCreateUnit.TabIndex = 1;
            this.btnCreateUnit.Text = "[F2] ➕ Tambah";
            this.btnCreateUnit.UseVisualStyleBackColor = false;
            this.btnCreateUnit.Click += new System.EventHandler(this.BtnCreateUnit_Click);
            // 
            // btnEditUnit
            // 
            this.btnEditUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditUnit.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnEditUnit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditUnit.FlatAppearance.BorderSize = 0;
            this.btnEditUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEditUnit.ForeColor = System.Drawing.Color.Black;
            this.btnEditUnit.Location = new System.Drawing.Point(620, 15);
            this.btnEditUnit.Name = "btnEditUnit";
            this.btnEditUnit.Size = new System.Drawing.Size(150, 35);
            this.btnEditUnit.TabIndex = 3;
            this.btnEditUnit.Text = "[F4] ✏️ Edit";
            this.btnEditUnit.UseVisualStyleBackColor = false;
            this.btnEditUnit.Click += new System.EventHandler(this.BtnEditUnit_Click);
            // 
            // btnDeleteUnit
            // 
            this.btnDeleteUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteUnit.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDeleteUnit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteUnit.FlatAppearance.BorderSize = 0;
            this.btnDeleteUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDeleteUnit.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUnit.Location = new System.Drawing.Point(780, 15);
            this.btnDeleteUnit.Name = "btnDeleteUnit";
            this.btnDeleteUnit.Size = new System.Drawing.Size(155, 35);
            this.btnDeleteUnit.TabIndex = 4;
            this.btnDeleteUnit.Text = "[F8] 🗑️ Hapus";
            this.btnDeleteUnit.UseVisualStyleBackColor = false;
            this.btnDeleteUnit.Click += new System.EventHandler(this.BtnDeleteUnit_Click);
            // 
            // dgvUnits
            // 
            this.dgvUnits.AllowUserToAddRows = false;
            this.dgvUnits.AllowUserToDeleteRows = false;
            this.dgvUnits.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUnits.BackgroundColor = System.Drawing.Color.White;
            this.dgvUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUnits.Location = new System.Drawing.Point(15, 65);
            this.dgvUnits.Name = "dgvUnits";
            this.dgvUnits.ReadOnly = true;
            this.dgvUnits.RowTemplate.Height = 35;
            this.dgvUnits.Size = new System.Drawing.Size(920, 550);
            this.dgvUnits.TabIndex = 2;
            // 
            // UcMasterKategoriSatuan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabMain);
            this.Name = "UcMasterKategoriSatuan";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.tabMain.ResumeLayout(false);
            this.tabCategories.ResumeLayout(false);
            this.tabCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.tabUnits.ResumeLayout(false);
            this.tabUnits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnits)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.TabPage tabUnits;
        private System.Windows.Forms.Label lblCatTitle;
        private System.Windows.Forms.Button btnCreateCategory;
        private System.Windows.Forms.Button btnEditCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Label lblUnitTitle;
        private System.Windows.Forms.Button btnCreateUnit;
        private System.Windows.Forms.Button btnEditUnit;
        private System.Windows.Forms.Button btnDeleteUnit;
        private System.Windows.Forms.DataGridView dgvUnits;
    }
}
