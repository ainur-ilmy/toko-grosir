namespace TokoGrosirDesktop.Modules.Pos.Views
{
    partial class FrmPosPayment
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
            lblGrandTotalTitle = new Label();
            lblGrandTotalValue = new Label();
            lblCashInputTitle = new Label();
            txtCashInput = new TextBox();
            btnExact = new Button();
            btn10k = new Button();
            btn20k = new Button();
            btn50k = new Button();
            btn100k = new Button();
            chkIsCredit = new CheckBox();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            lblSplitTitle = new Label();
            dgvPayments = new DataGridView();
            btnAddPaymentRow = new Button();
            lblTotalPaid = new Label();
            lblChange = new Label();
            btnFinish = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(13, 110, 253);
            lblTitle.Location = new Point(33, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(365, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Pembayaran Transaksi POS";
            // 
            // lblGrandTotalTitle
            // 
            lblGrandTotalTitle.AutoSize = true;
            lblGrandTotalTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGrandTotalTitle.Location = new Point(33, 87);
            lblGrandTotalTitle.Margin = new Padding(4, 0, 4, 0);
            lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            lblGrandTotalTitle.Size = new Size(183, 30);
            lblGrandTotalTitle.TabIndex = 1;
            lblGrandTotalTitle.Text = "TOTAL BELANJA:";
            // 
            // lblGrandTotalValue
            // 
            lblGrandTotalValue.AutoSize = true;
            lblGrandTotalValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGrandTotalValue.ForeColor = Color.FromArgb(220, 53, 69);
            lblGrandTotalValue.Location = new Point(221, 75);
            lblGrandTotalValue.Margin = new Padding(4, 0, 4, 0);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Size = new Size(97, 48);
            lblGrandTotalValue.TabIndex = 2;
            lblGrandTotalValue.Text = "Rp 0";
            // 
            // lblCashInputTitle
            // 
            lblCashInputTitle.AutoSize = true;
            lblCashInputTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCashInputTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblCashInputTitle.Location = new Point(33, 152);
            lblCashInputTitle.Margin = new Padding(4, 0, 4, 0);
            lblCashInputTitle.Name = "lblCashInputTitle";
            lblCashInputTitle.Size = new Size(247, 30);
            lblCashInputTitle.TabIndex = 3;
            lblCashInputTitle.Text = "Uang Diterima (Tunai):";
            // 
            // txtCashInput
            // 
            txtCashInput.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txtCashInput.ForeColor = Color.FromArgb(13, 110, 253);
            txtCashInput.Location = new Point(281, 142);
            txtCashInput.Margin = new Padding(4, 5, 4, 5);
            txtCashInput.Name = "txtCashInput";
            txtCashInput.Size = new Size(381, 45);
            txtCashInput.TabIndex = 4;
            txtCashInput.TextChanged += TxtCashInput_TextChanged;
            // 
            // btnExact
            // 
            btnExact.BackColor = Color.FromArgb(108, 117, 125);
            btnExact.Cursor = Cursors.Hand;
            btnExact.FlatStyle = FlatStyle.Flat;
            btnExact.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnExact.ForeColor = Color.White;
            btnExact.Location = new Point(33, 208);
            btnExact.Margin = new Padding(4, 5, 4, 5);
            btnExact.Name = "btnExact";
            btnExact.Size = new Size(114, 47);
            btnExact.TabIndex = 5;
            btnExact.Text = "[F1] Pas";
            btnExact.UseVisualStyleBackColor = false;
            btnExact.Click += BtnQuickCash_Click;
            // 
            // btn10k
            // 
            btn10k.BackColor = Color.FromArgb(13, 202, 240);
            btn10k.Cursor = Cursors.Hand;
            btn10k.FlatStyle = FlatStyle.Flat;
            btn10k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn10k.ForeColor = Color.Black;
            btn10k.Location = new Point(157, 208);
            btn10k.Margin = new Padding(4, 5, 4, 5);
            btn10k.Name = "btn10k";
            btn10k.Size = new Size(114, 47);
            btn10k.TabIndex = 6;
            btn10k.Text = "[F2] 10k";
            btn10k.UseVisualStyleBackColor = false;
            btn10k.Click += BtnQuickCash_Click;
            // 
            // btn20k
            // 
            btn20k.BackColor = Color.FromArgb(13, 202, 240);
            btn20k.Cursor = Cursors.Hand;
            btn20k.FlatStyle = FlatStyle.Flat;
            btn20k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn20k.ForeColor = Color.Black;
            btn20k.Location = new Point(281, 208);
            btn20k.Margin = new Padding(4, 5, 4, 5);
            btn20k.Name = "btn20k";
            btn20k.Size = new Size(114, 47);
            btn20k.TabIndex = 7;
            btn20k.Text = "[F3] 20k";
            btn20k.UseVisualStyleBackColor = false;
            btn20k.Click += BtnQuickCash_Click;
            // 
            // btn50k
            // 
            btn50k.BackColor = Color.FromArgb(13, 202, 240);
            btn50k.Cursor = Cursors.Hand;
            btn50k.FlatStyle = FlatStyle.Flat;
            btn50k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn50k.ForeColor = Color.Black;
            btn50k.Location = new Point(406, 208);
            btn50k.Margin = new Padding(4, 5, 4, 5);
            btn50k.Name = "btn50k";
            btn50k.Size = new Size(114, 47);
            btn50k.TabIndex = 8;
            btn50k.Text = "[F4] 50k";
            btn50k.UseVisualStyleBackColor = false;
            btn50k.Click += BtnQuickCash_Click;
            // 
            // btn100k
            // 
            btn100k.BackColor = Color.FromArgb(13, 202, 240);
            btn100k.Cursor = Cursors.Hand;
            btn100k.FlatStyle = FlatStyle.Flat;
            btn100k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn100k.ForeColor = Color.Black;
            btn100k.Location = new Point(530, 208);
            btn100k.Margin = new Padding(4, 5, 4, 5);
            btn100k.Name = "btn100k";
            btn100k.Size = new Size(134, 47);
            btn100k.TabIndex = 9;
            btn100k.Text = "[F5] 100k";
            btn100k.UseVisualStyleBackColor = false;
            btn100k.Click += BtnQuickCash_Click;
            // 
            // chkIsCredit
            // 
            chkIsCredit.AutoSize = true;
            chkIsCredit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkIsCredit.Location = new Point(33, 270);
            chkIsCredit.Margin = new Padding(4, 5, 4, 5);
            chkIsCredit.Name = "chkIsCredit";
            chkIsCredit.Size = new Size(273, 29);
            chkIsCredit.TabIndex = 10;
            chkIsCredit.Text = "Transaksi Tempo / Piutang";
            chkIsCredit.UseVisualStyleBackColor = true;
            chkIsCredit.CheckedChanged += ChkIsCredit_CheckedChanged;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDueDate.Location = new Point(371, 275);
            lblDueDate.Margin = new Padding(4, 0, 4, 0);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(126, 25);
            lblDueDate.TabIndex = 11;
            lblDueDate.Text = "Jatuh Tempo:";
            lblDueDate.Visible = false;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(493, 268);
            dtpDueDate.Margin = new Padding(4, 5, 4, 5);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(170, 31);
            dtpDueDate.TabIndex = 12;
            dtpDueDate.Visible = false;
            // 
            // lblSplitTitle
            // 
            lblSplitTitle.AutoSize = true;
            lblSplitTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSplitTitle.ForeColor = Color.FromArgb(108, 117, 125);
            lblSplitTitle.Location = new Point(33, 320);
            lblSplitTitle.Margin = new Padding(4, 0, 4, 0);
            lblSplitTitle.Name = "lblSplitTitle";
            lblSplitTitle.Size = new Size(390, 25);
            lblSplitTitle.TabIndex = 13;
            lblSplitTitle.Text = "Rincian Pembayaran / Split Payment (Multi):";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Location = new Point(33, 353);
            dgvPayments.Margin = new Padding(4, 5, 4, 5);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.RowHeadersWidth = 62;
            dgvPayments.RowTemplate.Height = 32;
            dgvPayments.Size = new Size(631, 192);
            dgvPayments.TabIndex = 14;
            // 
            // btnAddPaymentRow
            // 
            btnAddPaymentRow.BackColor = Color.FromArgb(25, 135, 84);
            btnAddPaymentRow.Cursor = Cursors.Hand;
            btnAddPaymentRow.FlatAppearance.BorderSize = 0;
            btnAddPaymentRow.FlatStyle = FlatStyle.Flat;
            btnAddPaymentRow.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAddPaymentRow.ForeColor = Color.White;
            btnAddPaymentRow.Location = new Point(407, 553);
            btnAddPaymentRow.Margin = new Padding(4, 5, 4, 5);
            btnAddPaymentRow.Name = "btnAddPaymentRow";
            btnAddPaymentRow.Size = new Size(257, 43);
            btnAddPaymentRow.TabIndex = 15;
            btnAddPaymentRow.Text = "➕ Split Metode Bayar";
            btnAddPaymentRow.UseVisualStyleBackColor = false;
            btnAddPaymentRow.Click += BtnAddPaymentRow_Click;
            // 
            // lblTotalPaid
            // 
            lblTotalPaid.AutoSize = true;
            lblTotalPaid.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalPaid.ForeColor = Color.FromArgb(13, 110, 253);
            lblTotalPaid.Location = new Point(33, 608);
            lblTotalPaid.Margin = new Padding(4, 0, 4, 0);
            lblTotalPaid.Name = "lblTotalPaid";
            lblTotalPaid.Size = new Size(233, 32);
            lblTotalPaid.TabIndex = 16;
            lblTotalPaid.Text = "Total Dibayar: Rp 0";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(25, 135, 84);
            lblChange.Location = new Point(33, 658);
            lblChange.Margin = new Padding(4, 0, 4, 0);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(213, 36);
            lblChange.TabIndex = 17;
            lblChange.Text = "Kembalian: Rp 0";
            // 
            // btnFinish
            // 
            btnFinish.BackColor = Color.FromArgb(13, 110, 253);
            btnFinish.Cursor = Cursors.Hand;
            btnFinish.FlatAppearance.BorderSize = 0;
            btnFinish.FlatStyle = FlatStyle.Flat;
            btnFinish.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnFinish.ForeColor = Color.White;
            btnFinish.Location = new Point(379, 717);
            btnFinish.Margin = new Padding(4, 5, 4, 5);
            btnFinish.Name = "btnFinish";
            btnFinish.Size = new Size(286, 80);
            btnFinish.TabIndex = 18;
            btnFinish.Text = "[F12] ✔ BAYAR";
            btnFinish.UseVisualStyleBackColor = false;
            btnFinish.Click += BtnFinish_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(33, 717);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(171, 80);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "[Esc] ❌ BATAL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // FrmPosPayment
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(700, 833);
            Controls.Add(btnCancel);
            Controls.Add(btnFinish);
            Controls.Add(lblChange);
            Controls.Add(lblTotalPaid);
            Controls.Add(btnAddPaymentRow);
            Controls.Add(dgvPayments);
            Controls.Add(lblSplitTitle);
            Controls.Add(dtpDueDate);
            Controls.Add(lblDueDate);
            Controls.Add(chkIsCredit);
            Controls.Add(btn100k);
            Controls.Add(btn50k);
            Controls.Add(btn20k);
            Controls.Add(btn10k);
            Controls.Add(btnExact);
            Controls.Add(txtCashInput);
            Controls.Add(lblCashInputTitle);
            Controls.Add(lblGrandTotalValue);
            Controls.Add(lblGrandTotalTitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPosPayment";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form Pembayaran Kasir POS";
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotalValue;
        private Label lblCashInputTitle;
        private TextBox txtCashInput;
        private Button btnExact;
        private Button btn10k;
        private Button btn20k;
        private Button btn50k;
        private Button btn100k;
        private CheckBox chkIsCredit;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Label lblSplitTitle;
        private DataGridView dgvPayments;
        private Button btnAddPaymentRow;
        private Label lblTotalPaid;
        private Label lblChange;
        private Button btnFinish;
        private Button btnCancel;
    }
}
