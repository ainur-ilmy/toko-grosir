namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    partial class FrmPurchaseReturnInput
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
            lblPo = new Label();
            cmbPo = new ComboBox();
            lblRefundType = new Label();
            cmbRefundType = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            dgvReturnItems = new DataGridView();
            btnSaveDraft = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            lblTotalRefund = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReturnItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(13, 110, 253);
            lblTitle.Location = new Point(29, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(502, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔁 FORM RETUR PEMBELIAN SUPPLIER";
            // 
            // lblPo
            // 
            lblPo.AutoSize = true;
            lblPo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPo.Location = new Point(29, 83);
            lblPo.Margin = new Padding(4, 0, 4, 0);
            lblPo.Name = "lblPo";
            lblPo.Size = new Size(276, 25);
            lblPo.TabIndex = 1;
            lblPo.Text = "Pilih Nota Purchase Order (PO)";
            // 
            // cmbPo
            // 
            cmbPo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPo.FormattingEnabled = true;
            cmbPo.Location = new Point(29, 117);
            cmbPo.Margin = new Padding(4, 5, 4, 5);
            cmbPo.Name = "cmbPo";
            cmbPo.Size = new Size(598, 33);
            cmbPo.TabIndex = 2;
            cmbPo.SelectedIndexChanged += CmbPo_SelectedIndexChanged;
            // 
            // lblRefundType
            // 
            lblRefundType.AutoSize = true;
            lblRefundType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRefundType.Location = new Point(657, 83);
            lblRefundType.Margin = new Padding(4, 0, 4, 0);
            lblRefundType.Name = "lblRefundType";
            lblRefundType.Size = new Size(284, 25);
            lblRefundType.TabIndex = 3;
            lblRefundType.Text = "Opsi Pengembalian Dana/Utang";
            // 
            // cmbRefundType
            // 
            cmbRefundType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRefundType.FormattingEnabled = true;
            cmbRefundType.Location = new Point(657, 117);
            cmbRefundType.Margin = new Padding(4, 5, 4, 5);
            cmbRefundType.Name = "cmbRefundType";
            cmbRefundType.Size = new Size(370, 33);
            cmbRefundType.TabIndex = 4;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNotes.Location = new Point(29, 162);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(223, 25);
            lblNotes.TabIndex = 5;
            lblNotes.Text = "Catatan Retur Pembelian";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(29, 195);
            txtNotes.Margin = new Padding(4, 5, 4, 5);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(998, 31);
            txtNotes.TabIndex = 6;
            // 
            // dgvReturnItems
            // 
            dgvReturnItems.AllowUserToAddRows = false;
            dgvReturnItems.BackgroundColor = Color.White;
            dgvReturnItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReturnItems.Location = new Point(29, 236);
            dgvReturnItems.Margin = new Padding(4, 5, 4, 5);
            dgvReturnItems.Name = "dgvReturnItems";
            dgvReturnItems.RowHeadersWidth = 62;
            dgvReturnItems.RowTemplate.Height = 35;
            dgvReturnItems.Size = new Size(1000, 450);
            dgvReturnItems.TabIndex = 7;
            // 
            // btnSaveDraft
            // 
            btnSaveDraft.BackColor = Color.FromArgb(255, 140, 0);
            btnSaveDraft.Cursor = Cursors.Hand;
            btnSaveDraft.FlatAppearance.BorderSize = 0;
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSaveDraft.ForeColor = Color.White;
            btnSaveDraft.Location = new Point(500, 750);
            btnSaveDraft.Margin = new Padding(4, 5, 4, 5);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Size = new Size(236, 67);
            btnSaveDraft.TabIndex = 8;
            btnSaveDraft.Text = "[F2] 💾 SIMPAN DRAFT";
            btnSaveDraft.UseVisualStyleBackColor = false;
            btnSaveDraft.Click += BtnSaveDraft_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(25, 135, 84);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(757, 750);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(271, 67);
            btnSave.TabIndex = 9;
            btnSave.Text = "[F3] 🚀 POSTING RETUR";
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
            btnCancel.Location = new Point(29, 750);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(157, 67);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "❌ BATAL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // lblTotalRefund
            // 
            lblTotalRefund.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalRefund.ForeColor = Color.FromArgb(25, 135, 84);
            lblTotalRefund.Location = new Point(572, 691);
            lblTotalRefund.Margin = new Padding(4, 0, 4, 0);
            lblTotalRefund.Name = "lblTotalRefund";
            lblTotalRefund.Size = new Size(457, 42);
            lblTotalRefund.TabIndex = 8;
            lblTotalRefund.Text = "Total Retur Pembelian: Rp 0";
            lblTotalRefund.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FrmPurchaseReturnInput
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1064, 850);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveDraft);
            Controls.Add(btnSave);
            Controls.Add(lblTotalRefund);
            Controls.Add(dgvReturnItems);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(cmbRefundType);
            Controls.Add(lblRefundType);
            Controls.Add(cmbPo);
            Controls.Add(lblPo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPurchaseReturnInput";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form Retur Pembelian Supplier";
            ((System.ComponentModel.ISupportInitialize)dgvReturnItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPo;
        private System.Windows.Forms.ComboBox cmbPo;
        private System.Windows.Forms.Label lblRefundType;
        private System.Windows.Forms.ComboBox cmbRefundType;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.DataGridView dgvReturnItems;
        private System.Windows.Forms.Label lblTotalRefund;
        private System.Windows.Forms.Button btnSaveDraft;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
