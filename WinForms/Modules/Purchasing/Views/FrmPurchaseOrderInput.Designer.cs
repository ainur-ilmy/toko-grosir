namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    partial class FrmPurchaseOrderInput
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
            lblTitle = new Label();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblWarehouse = new Label();
            cmbWarehouse = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            dgvOrderItems = new DataGridView();
            btnAddItem = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            lblTotalAmount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(13, 110, 253);
            lblTitle.Location = new Point(29, 33);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Form Purchase Order (PO)";
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSupplier.Location = new Point(33, 100);
            lblSupplier.Margin = new Padding(4, 0, 4, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(82, 25);
            lblSupplier.TabIndex = 1;
            lblSupplier.Text = "Supplier";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(33, 133);
            cmbSupplier.Margin = new Padding(4, 5, 4, 5);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(427, 33);
            cmbSupplier.TabIndex = 2;
            // 
            // lblWarehouse
            // 
            lblWarehouse.AutoSize = true;
            lblWarehouse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWarehouse.Location = new Point(493, 100);
            lblWarehouse.Margin = new Padding(4, 0, 4, 0);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(142, 25);
            lblWarehouse.TabIndex = 3;
            lblWarehouse.Text = "Gudang Tujuan";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouse.FormattingEnabled = true;
            cmbWarehouse.Location = new Point(493, 133);
            cmbWarehouse.Margin = new Padding(4, 5, 4, 5);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(455, 33);
            cmbWarehouse.TabIndex = 4;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNotes.Location = new Point(33, 182);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(179, 25);
            lblNotes.TabIndex = 5;
            lblNotes.Text = "Catatan Pemesanan";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(33, 212);
            txtNotes.Margin = new Padding(4, 5, 4, 5);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(721, 31);
            txtNotes.TabIndex = 6;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Location = new Point(31, 261);
            dgvOrderItems.Margin = new Padding(4, 5, 4, 5);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.RowHeadersWidth = 62;
            dgvOrderItems.RowTemplate.Height = 35;
            dgvOrderItems.Size = new Size(917, 422);
            dgvOrderItems.TabIndex = 7;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.FromArgb(25, 135, 84);
            btnAddItem.Cursor = Cursors.Hand;
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(762, 204);
            btnAddItem.Margin = new Padding(4, 5, 4, 5);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(186, 47);
            btnAddItem.TabIndex = 8;
            btnAddItem.Text = "➕ Tambah Row";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += BtnAddItem_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(13, 110, 253);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(734, 747);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(214, 63);
            btnSave.TabIndex = 9;
            btnSave.Text = "[Ctrl+S] 💾 SIMPAN";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(33, 747);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(186, 63);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "[Esc] ❌ BATAL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(25, 135, 84);
            lblTotalAmount.Location = new Point(498, 688);
            lblTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(450, 43);
            lblTotalAmount.TabIndex = 11;
            lblTotalAmount.Text = "Total Belanja: Rp 0";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FrmPurchaseOrderInput
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(986, 825);
            Controls.Add(lblTotalAmount);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnAddItem);
            Controls.Add(dgvOrderItems);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(cmbWarehouse);
            Controls.Add(lblWarehouse);
            Controls.Add(cmbSupplier);
            Controls.Add(lblSupplier);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPurchaseOrderInput";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Input Purchase Order (PO)";
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblWarehouse;
        private System.Windows.Forms.ComboBox cmbWarehouse;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTotalAmount;
    }
}
