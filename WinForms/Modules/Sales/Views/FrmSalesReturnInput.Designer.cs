namespace TokoGrosirDesktop.Modules.Sales.Views
{
    partial class FrmSalesReturnInput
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSale = new System.Windows.Forms.Label();
            this.cmbSale = new System.Windows.Forms.ComboBox();
            this.lblRefundType = new System.Windows.Forms.Label();
            this.cmbRefundType = new System.Windows.Forms.ComboBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.dgvReturnItems = new System.Windows.Forms.DataGridView();
            this.lblTotalRefund = new System.Windows.Forms.Label();
            this.btnSaveDraft = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnItems)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔁 FORM RETUR PENJUALAN PELANGGAN";
            // 
            // lblSale
            // 
            this.lblSale.AutoSize = true;
            this.lblSale.Location = new System.Drawing.Point(20, 55);
            this.lblSale.Name = "lblSale";
            this.lblSale.Size = new System.Drawing.Size(125, 15);
            this.lblSale.TabIndex = 1;
            this.lblSale.Text = "Rujukan Faktur POS:";
            // 
            // cmbSale
            // 
            this.cmbSale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSale.FormattingEnabled = true;
            this.cmbSale.Location = new System.Drawing.Point(150, 52);
            this.cmbSale.Name = "cmbSale";
            this.cmbSale.Size = new System.Drawing.Size(320, 23);
            this.cmbSale.TabIndex = 2;
            this.cmbSale.SelectedIndexChanged += new System.EventHandler(this.CmbSale_SelectedIndexChanged);
            // 
            // lblRefundType
            // 
            this.lblRefundType.AutoSize = true;
            this.lblRefundType.Location = new System.Drawing.Point(490, 55);
            this.lblRefundType.Name = "lblRefundType";
            this.lblRefundType.Size = new System.Drawing.Size(95, 15);
            this.lblRefundType.TabIndex = 3;
            this.lblRefundType.Text = "Jenis Pengembalian:";
            // 
            // cmbRefundType
            // 
            this.cmbRefundType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRefundType.FormattingEnabled = true;
            this.cmbRefundType.Location = new System.Drawing.Point(590, 52);
            this.cmbRefundType.Name = "cmbRefundType";
            this.cmbRefundType.Size = new System.Drawing.Size(240, 23);
            this.cmbRefundType.TabIndex = 4;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 95);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(110, 15);
            this.lblNotes.TabIndex = 5;
            this.lblNotes.Text = "Alasan Retur / Ket:";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(150, 92);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(680, 23);
            this.txtNotes.TabIndex = 6;
            // 
            // dgvReturnItems
            // 
            this.dgvReturnItems.AllowUserToAddRows = false;
            this.dgvReturnItems.AllowUserToDeleteRows = false;
            this.dgvReturnItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvReturnItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReturnItems.Location = new System.Drawing.Point(20, 130);
            this.dgvReturnItems.Name = "dgvReturnItems";
            this.dgvReturnItems.RowHeadersVisible = false;
            this.dgvReturnItems.RowTemplate.Height = 25;
            this.dgvReturnItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReturnItems.Size = new System.Drawing.Size(810, 280);
            this.dgvReturnItems.TabIndex = 7;
            // 
            // lblTotalRefund
            // 
            this.lblTotalRefund.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalRefund.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTotalRefund.Location = new System.Drawing.Point(400, 418);
            this.lblTotalRefund.Name = "lblTotalRefund";
            this.lblTotalRefund.Size = new System.Drawing.Size(430, 25);
            this.lblTotalRefund.TabIndex = 8;
            this.lblTotalRefund.Text = "Total Retur Penjualan: Rp 0";
            this.lblTotalRefund.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnSaveDraft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveDraft.FlatAppearance.BorderSize = 0;
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSaveDraft.ForeColor = System.Drawing.Color.White;
            this.btnSaveDraft.Location = new System.Drawing.Point(460, 455);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(170, 40);
            this.btnSaveDraft.TabIndex = 9;
            this.btnSaveDraft.Text = "[F2] 💾 SIMPAN DRAFT";
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.Click += new System.EventHandler(this.BtnSaveDraft_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(640, 455);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 40);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "[F3] 🚀 POSTING RETUR";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(20, 455);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "❌ BATAL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // FrmSalesReturnInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(850, 515);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveDraft);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblTotalRefund);
            this.Controls.Add(this.dgvReturnItems);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.cmbRefundType);
            this.Controls.Add(this.lblRefundType);
            this.Controls.Add(this.cmbSale);
            this.Controls.Add(this.lblSale);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmSalesReturnInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Form Retur Penjualan Pelanggan";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSale;
        private System.Windows.Forms.ComboBox cmbSale;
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
