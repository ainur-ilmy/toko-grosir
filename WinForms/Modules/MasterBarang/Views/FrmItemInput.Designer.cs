namespace TokoGrosirDesktop.Modules.MasterBarang.Views
{
    partial class FrmItemInput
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblBaseUnit = new System.Windows.Forms.Label();
            this.cmbBaseUnit = new System.Windows.Forms.ComboBox();
            this.lblMinStock = new System.Windows.Forms.Label();
            this.numMinStock = new System.Windows.Forms.NumericUpDown();
            this.lblMaxStock = new System.Windows.Forms.Label();
            this.numMaxStock = new System.Windows.Forms.NumericUpDown();
            this.grpUnits = new System.Windows.Forms.GroupBox();
            this.dgvItemUnits = new System.Windows.Forms.DataGridView();
            this.btnAddUnitRow = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMinStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxStock)).BeginInit();
            this.grpUnits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemUnits)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(248, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Form Katalog Master Barang";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCode.Location = new System.Drawing.Point(23, 60);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(78, 15);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Kode Barang";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(23, 80);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(230, 23);
            this.txtCode.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblName.Location = new System.Drawing.Point(270, 60);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(81, 15);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Nama Barang";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(270, 80);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(320, 23);
            this.txtName.TabIndex = 4;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCategory.Location = new System.Drawing.Point(23, 115);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(54, 15);
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Kategori";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(23, 135);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(230, 23);
            this.cmbCategory.TabIndex = 6;
            // 
            // lblBaseUnit
            // 
            this.lblBaseUnit.AutoSize = true;
            this.lblBaseUnit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaseUnit.Location = new System.Drawing.Point(270, 115);
            this.lblBaseUnit.Name = "lblBaseUnit";
            this.lblBaseUnit.Size = new System.Drawing.Size(126, 15);
            this.lblBaseUnit.TabIndex = 7;
            this.lblBaseUnit.Text = "Satuan Terkecil (Base)";
            // 
            // cmbBaseUnit
            // 
            this.cmbBaseUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaseUnit.FormattingEnabled = true;
            this.cmbBaseUnit.Location = new System.Drawing.Point(270, 135);
            this.cmbBaseUnit.Name = "cmbBaseUnit";
            this.cmbBaseUnit.Size = new System.Drawing.Size(320, 23);
            this.cmbBaseUnit.TabIndex = 8;
            // 
            // lblMinStock
            // 
            this.lblMinStock.AutoSize = true;
            this.lblMinStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMinStock.Location = new System.Drawing.Point(23, 170);
            this.lblMinStock.Name = "lblMinStock";
            this.lblMinStock.Size = new System.Drawing.Size(91, 15);
            this.lblMinStock.TabIndex = 9;
            this.lblMinStock.Text = "Stok Minimal";
            // 
            // numMinStock
            // 
            this.numMinStock.Location = new System.Drawing.Point(23, 190);
            this.numMinStock.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.numMinStock.Name = "numMinStock";
            this.numMinStock.Size = new System.Drawing.Size(230, 23);
            this.numMinStock.TabIndex = 10;
            // 
            // lblMaxStock
            // 
            this.lblMaxStock.AutoSize = true;
            this.lblMaxStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMaxStock.Location = new System.Drawing.Point(270, 170);
            this.lblMaxStock.Name = "lblMaxStock";
            this.lblMaxStock.Size = new System.Drawing.Size(96, 15);
            this.lblMaxStock.TabIndex = 11;
            this.lblMaxStock.Text = "Stok Maksimal";
            // 
            // numMaxStock
            // 
            this.numMaxStock.Location = new System.Drawing.Point(270, 190);
            this.numMaxStock.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numMaxStock.Name = "numMaxStock";
            this.numMaxStock.Size = new System.Drawing.Size(320, 23);
            this.numMaxStock.TabIndex = 12;
            // 
            // grpUnits
            // 
            this.grpUnits.Controls.Add(this.dgvItemUnits);
            this.grpUnits.Controls.Add(this.btnAddUnitRow);
            this.grpUnits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpUnits.Location = new System.Drawing.Point(23, 230);
            this.grpUnits.Name = "grpUnits";
            this.grpUnits.Size = new System.Drawing.Size(567, 210);
            this.grpUnits.TabIndex = 13;
            this.grpUnits.TabStop = false;
            this.grpUnits.Text = "Multi-Satuan Kemasan & Mapping Barcode";
            // 
            // dgvItemUnits
            // 
            this.dgvItemUnits.AllowUserToAddRows = false;
            this.dgvItemUnits.AllowUserToDeleteRows = false;
            this.dgvItemUnits.BackgroundColor = System.Drawing.Color.White;
            this.dgvItemUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemUnits.Location = new System.Drawing.Point(10, 55);
            this.dgvItemUnits.Name = "dgvItemUnits";
            this.dgvItemUnits.RowTemplate.Height = 28;
            this.dgvItemUnits.Size = new System.Drawing.Size(547, 145);
            this.dgvItemUnits.TabIndex = 1;
            this.dgvItemUnits.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvItemUnits_CellContentClick);
            // 
            // btnAddUnitRow
            // 
            this.btnAddUnitRow.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnAddUnitRow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUnitRow.FlatAppearance.BorderSize = 0;
            this.btnAddUnitRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUnitRow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAddUnitRow.ForeColor = System.Drawing.Color.White;
            this.btnAddUnitRow.Location = new System.Drawing.Point(10, 22);
            this.btnAddUnitRow.Name = "btnAddUnitRow";
            this.btnAddUnitRow.Size = new System.Drawing.Size(150, 26);
            this.btnAddUnitRow.TabIndex = 0;
            this.btnAddUnitRow.Text = "➕ Tambah Satuan";
            this.btnAddUnitRow.UseVisualStyleBackColor = false;
            this.btnAddUnitRow.Click += new System.EventHandler(this.BtnAddUnitRow_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(400, 455);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 35);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "[Ctrl+S] 💾 SIMPAN";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // FrmItemInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(615, 510);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpUnits);
            this.Controls.Add(this.numMaxStock);
            this.Controls.Add(this.lblMaxStock);
            this.Controls.Add(this.numMinStock);
            this.Controls.Add(this.lblMinStock);
            this.Controls.Add(this.cmbBaseUnit);
            this.Controls.Add(this.lblBaseUnit);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmItemInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kelola Barang Katalog";
            ((System.ComponentModel.ISupportInitialize)(this.numMinStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxStock)).EndInit();
            this.grpUnits.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemUnits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblBaseUnit;
        private System.Windows.Forms.ComboBox cmbBaseUnit;
        private System.Windows.Forms.Label lblMinStock;
        private System.Windows.Forms.NumericUpDown numMinStock;
        private System.Windows.Forms.Label lblMaxStock;
        private System.Windows.Forms.NumericUpDown numMaxStock;
        private System.Windows.Forms.GroupBox grpUnits;
        private System.Windows.Forms.DataGridView dgvItemUnits;
        private System.Windows.Forms.Button btnAddUnitRow;
        private System.Windows.Forms.Button btnSave;
    }
}
