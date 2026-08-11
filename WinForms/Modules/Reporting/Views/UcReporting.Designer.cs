namespace TokoGrosirDesktop.Modules.Reporting.Views
{
    partial class UcReporting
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
            this.panelFilter = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabSalesProfit = new System.Windows.Forms.TabPage();
            this.lblOmset = new System.Windows.Forms.Label();
            this.lblTxCount = new System.Windows.Forms.Label();
            this.lblCashSales = new System.Windows.Forms.Label();
            this.lblCreditSales = new System.Windows.Forms.Label();
            this.lblGrossProfit = new System.Windows.Forms.Label();
            this.lblMargin = new System.Windows.Forms.Label();
            this.lblCogs = new System.Windows.Forms.Label();
            this.tabAging = new System.Windows.Forms.TabPage();
            this.lblRecAgingTitle = new System.Windows.Forms.Label();
            this.lblRec0_30 = new System.Windows.Forms.Label();
            this.lblRec31_60 = new System.Windows.Forms.Label();
            this.lblRec61_90 = new System.Windows.Forms.Label();
            this.lblRecOver90 = new System.Windows.Forms.Label();
            this.lblRecTotal = new System.Windows.Forms.Label();
            this.lblPayAgingTitle = new System.Windows.Forms.Label();
            this.lblPay0_30 = new System.Windows.Forms.Label();
            this.lblPay31_60 = new System.Windows.Forms.Label();
            this.lblPay61_90 = new System.Windows.Forms.Label();
            this.lblPayOver90 = new System.Windows.Forms.Label();
            this.lblPayTotal = new System.Windows.Forms.Label();
            this.tabItemMovement = new System.Windows.Forms.TabPage();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.tabCashFlow = new System.Windows.Forms.TabPage();
            this.lblInflow = new System.Windows.Forms.Label();
            this.lblOutflow = new System.Windows.Forms.Label();
            this.lblNetCash = new System.Windows.Forms.Label();

            this.panelFilter.SuspendLayout();
            this.tabControlReports.SuspendLayout();
            this.tabSalesProfit.SuspendLayout();
            this.tabAging.SuspendLayout();
            this.tabItemMovement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.tabCashFlow.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.btnRefresh);
            this.panelFilter.Controls.Add(this.dtpEnd);
            this.panelFilter.Controls.Add(this.lblEnd);
            this.panelFilter.Controls.Add(this.dtpStart);
            this.panelFilter.Controls.Add(this.lblStart);
            this.panelFilter.Controls.Add(this.lblTitle);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(10, 10);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(960, 60);
            this.panelFilter.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblTitle.Location = new System.Drawing.Point(5, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(262, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "EXECUTIVE ANALYTICS REPORT";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStart.Location = new System.Drawing.Point(320, 20);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(56, 15);
            this.lblStart.TabIndex = 1;
            this.lblStart.Text = "Periode:";
            // 
            // dtpStart
            // 
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(380, 16);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(110, 23);
            this.dtpStart.TabIndex = 2;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblEnd.Location = new System.Drawing.Point(500, 20);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(24, 15);
            this.lblEnd.TabIndex = 3;
            this.lblEnd.Text = "s/d";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(530, 16);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(110, 23);
            this.dtpEnd.TabIndex = 4;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(660, 14);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 28);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "🔄 Filter Laporan";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // tabControlReports
            // 
            this.tabControlReports.Controls.Add(this.tabSalesProfit);
            this.tabControlReports.Controls.Add(this.tabAging);
            this.tabControlReports.Controls.Add(this.tabItemMovement);
            this.tabControlReports.Controls.Add(this.tabCashFlow);
            this.tabControlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tabControlReports.Location = new System.Drawing.Point(10, 70);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(960, 600);
            this.tabControlReports.TabIndex = 1;
            // 
            // tabSalesProfit
            // 
            this.tabSalesProfit.Controls.Add(this.lblGrossProfit);
            this.tabSalesProfit.Controls.Add(this.lblMargin);
            this.tabSalesProfit.Controls.Add(this.lblCogs);
            this.tabSalesProfit.Controls.Add(this.lblCreditSales);
            this.tabSalesProfit.Controls.Add(this.lblCashSales);
            this.tabSalesProfit.Controls.Add(this.lblTxCount);
            this.tabSalesProfit.Controls.Add(this.lblOmset);
            this.tabSalesProfit.Location = new System.Drawing.Point(4, 26);
            this.tabSalesProfit.Name = "tabSalesProfit";
            this.tabSalesProfit.Padding = new System.Windows.Forms.Padding(20);
            this.tabSalesProfit.Size = new System.Drawing.Size(952, 570);
            this.tabSalesProfit.TabIndex = 0;
            this.tabSalesProfit.Text = "Omset Penjualan & Laba/Rugi (HPP)";
            this.tabSalesProfit.UseVisualStyleBackColor = true;
            // 
            // lblOmset
            // 
            this.lblOmset.AutoSize = true;
            this.lblOmset.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOmset.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblOmset.Location = new System.Drawing.Point(20, 25);
            this.lblOmset.Name = "lblOmset";
            this.lblOmset.Size = new System.Drawing.Size(185, 21);
            this.lblOmset.TabIndex = 0;
            this.lblOmset.Text = "Total Omset (Gross): Rp 0";
            // 
            // lblTxCount
            // 
            this.lblTxCount.AutoSize = true;
            this.lblTxCount.Location = new System.Drawing.Point(20, 60);
            this.lblTxCount.Name = "lblTxCount";
            this.lblTxCount.Size = new System.Drawing.Size(147, 17);
            this.lblTxCount.TabIndex = 1;
            this.lblTxCount.Text = "Jumlah Transaksi POS: 0";
            // 
            // lblCashSales
            // 
            this.lblCashSales.AutoSize = true;
            this.lblCashSales.Location = new System.Drawing.Point(20, 90);
            this.lblCashSales.Name = "lblCashSales";
            this.lblCashSales.Size = new System.Drawing.Size(161, 17);
            this.lblCashSales.TabIndex = 2;
            this.lblCashSales.Text = "Penjualan Tunai: Rp 0";
            // 
            // lblCreditSales
            // 
            this.lblCreditSales.AutoSize = true;
            this.lblCreditSales.Location = new System.Drawing.Point(20, 120);
            this.lblCreditSales.Name = "lblCreditSales";
            this.lblCreditSales.Size = new System.Drawing.Size(176, 17);
            this.lblCreditSales.TabIndex = 3;
            this.lblCreditSales.Text = "Penjualan Tempo (Credit): Rp 0";
            // 
            // lblGrossProfit
            // 
            this.lblGrossProfit.AutoSize = true;
            this.lblGrossProfit.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblGrossProfit.ForeColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.lblGrossProfit.Location = new System.Drawing.Point(20, 230);
            this.lblGrossProfit.Name = "lblGrossProfit";
            this.lblGrossProfit.Size = new System.Drawing.Size(206, 25);
            this.lblGrossProfit.TabIndex = 6;
            this.lblGrossProfit.Text = "Laba Kotor (Gross Profit): Rp 0";
            // 
            // lblMargin
            // 
            this.lblMargin.AutoSize = true;
            this.lblMargin.Location = new System.Drawing.Point(20, 200);
            this.lblMargin.Name = "lblMargin";
            this.lblMargin.Size = new System.Drawing.Size(163, 17);
            this.lblMargin.TabIndex = 5;
            this.lblMargin.Text = "Margin Keuntungan: 0%";
            // 
            // lblCogs
            // 
            this.lblCogs.AutoSize = true;
            this.lblCogs.Location = new System.Drawing.Point(20, 170);
            this.lblCogs.Name = "lblCogs";
            this.lblCogs.Size = new System.Drawing.Size(203, 17);
            this.lblCogs.TabIndex = 4;
            this.lblCogs.Text = "Total HPP (Harga Pokok): Rp 0";
            // 
            // tabAging
            // 
            this.tabAging.Controls.Add(this.lblPayTotal);
            this.tabAging.Controls.Add(this.lblPayOver90);
            this.tabAging.Controls.Add(this.lblPay61_90);
            this.tabAging.Controls.Add(this.lblPay31_60);
            this.tabAging.Controls.Add(this.lblPay0_30);
            this.tabAging.Controls.Add(this.lblPayAgingTitle);
            this.tabAging.Controls.Add(this.lblRecTotal);
            this.tabAging.Controls.Add(this.lblRecOver90);
            this.tabAging.Controls.Add(this.lblRec61_90);
            this.tabAging.Controls.Add(this.lblRec31_60);
            this.tabAging.Controls.Add(this.lblRec0_30);
            this.tabAging.Controls.Add(this.lblRecAgingTitle);
            this.tabAging.Location = new System.Drawing.Point(4, 26);
            this.tabAging.Name = "tabAging";
            this.tabAging.Padding = new System.Windows.Forms.Padding(20);
            this.tabAging.Size = new System.Drawing.Size(952, 570);
            this.tabAging.TabIndex = 1;
            this.tabAging.Text = "Aging Utang & Piutang";
            this.tabAging.UseVisualStyleBackColor = true;
            // 
            // lblRecAgingTitle
            // 
            this.lblRecAgingTitle.AutoSize = true;
            this.lblRecAgingTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRecAgingTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblRecAgingTitle.Location = new System.Drawing.Point(20, 20);
            this.lblRecAgingTitle.Name = "lblRecAgingTitle";
            this.lblRecAgingTitle.Size = new System.Drawing.Size(262, 21);
            this.lblRecAgingTitle.TabIndex = 0;
            this.lblRecAgingTitle.Text = "📌 AGING PIUTANG PELANGGAN";
            // 
            // lblRec0_30
            // 
            this.lblRec0_30.AutoSize = true;
            this.lblRec0_30.Location = new System.Drawing.Point(20, 50);
            this.lblRec0_30.Name = "lblRec0_30";
            this.lblRec0_30.Size = new System.Drawing.Size(126, 17);
            this.lblRec0_30.TabIndex = 1;
            this.lblRec0_30.Text = "0 - 30 Hari: Rp 0";
            // 
            // lblRec31_60
            // 
            this.lblRec31_60.AutoSize = true;
            this.lblRec31_60.Location = new System.Drawing.Point(20, 75);
            this.lblRec31_60.Name = "lblRec31_60";
            this.lblRec31_60.Size = new System.Drawing.Size(134, 17);
            this.lblRec31_60.TabIndex = 2;
            this.lblRec31_60.Text = "31 - 60 Hari: Rp 0";
            // 
            // lblRec61_90
            // 
            this.lblRec61_90.AutoSize = true;
            this.lblRec61_90.Location = new System.Drawing.Point(20, 100);
            this.lblRec61_90.Name = "lblRec61_90";
            this.lblRec61_90.Size = new System.Drawing.Size(134, 17);
            this.lblRec61_90.TabIndex = 3;
            this.lblRec61_90.Text = "61 - 90 Hari: Rp 0";
            // 
            // lblRecOver90
            // 
            this.lblRecOver90.AutoSize = true;
            this.lblRecOver90.Location = new System.Drawing.Point(20, 125);
            this.lblRecOver90.Name = "lblRecOver90";
            this.lblRecOver90.Size = new System.Drawing.Size(129, 17);
            this.lblRecOver90.TabIndex = 4;
            this.lblRecOver90.Text = "> 90 Hari: Rp 0";
            // 
            // lblRecTotal
            // 
            this.lblRecTotal.AutoSize = true;
            this.lblRecTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRecTotal.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.lblRecTotal.Location = new System.Drawing.Point(20, 155);
            this.lblRecTotal.Name = "lblRecTotal";
            this.lblRecTotal.Size = new System.Drawing.Size(176, 19);
            this.lblRecTotal.TabIndex = 5;
            this.lblRecTotal.Text = "Total Piutang (Macet): Rp 0";
            // 
            // lblPayAgingTitle
            // 
            this.lblPayAgingTitle.AutoSize = true;
            this.lblPayAgingTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPayAgingTitle.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblPayAgingTitle.Location = new System.Drawing.Point(400, 20);
            this.lblPayAgingTitle.Name = "lblPayAgingTitle";
            this.lblPayAgingTitle.Size = new System.Drawing.Size(252, 21);
            this.lblPayAgingTitle.TabIndex = 6;
            this.lblPayAgingTitle.Text = "📌 AGING UTANG KE SUPPLIER";
            // 
            // lblPay0_30
            // 
            this.lblPay0_30.AutoSize = true;
            this.lblPay0_30.Location = new System.Drawing.Point(400, 50);
            this.lblPay0_30.Name = "lblPay0_30";
            this.lblPay0_30.Size = new System.Drawing.Size(126, 17);
            this.lblPay0_30.TabIndex = 7;
            this.lblPay0_30.Text = "0 - 30 Hari: Rp 0";
            // 
            // lblPay31_60
            // 
            this.lblPay31_60.AutoSize = true;
            this.lblPay31_60.Location = new System.Drawing.Point(400, 75);
            this.lblPay31_60.Name = "lblPay31_60";
            this.lblPay31_60.Size = new System.Drawing.Size(134, 17);
            this.lblPay31_60.TabIndex = 8;
            this.lblPay31_60.Text = "31 - 60 Hari: Rp 0";
            // 
            // lblPay61_90
            // 
            this.lblPay61_90.AutoSize = true;
            this.lblPay61_90.Location = new System.Drawing.Point(400, 100);
            this.lblPay61_90.Name = "lblPay61_90";
            this.lblPay61_90.Size = new System.Drawing.Size(134, 17);
            this.lblPay61_90.TabIndex = 9;
            this.lblPay61_90.Text = "61 - 90 Hari: Rp 0";
            // 
            // lblPayOver90
            // 
            this.lblPayOver90.AutoSize = true;
            this.lblPayOver90.Location = new System.Drawing.Point(400, 125);
            this.lblPayOver90.Name = "lblPayOver90";
            this.lblPayOver90.Size = new System.Drawing.Size(129, 17);
            this.lblPayOver90.TabIndex = 10;
            this.lblPayOver90.Text = "> 90 Hari: Rp 0";
            // 
            // lblPayTotal
            // 
            this.lblPayTotal.AutoSize = true;
            this.lblPayTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPayTotal.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.lblPayTotal.Location = new System.Drawing.Point(400, 155);
            this.lblPayTotal.Name = "lblPayTotal";
            this.lblPayTotal.Size = new System.Drawing.Size(193, 19);
            this.lblPayTotal.TabIndex = 11;
            this.lblPayTotal.Text = "Total Utang Dagang: Rp 0";
            // 
            // tabItemMovement
            // 
            this.tabItemMovement.Controls.Add(this.dgvMovements);
            this.tabItemMovement.Location = new System.Drawing.Point(4, 26);
            this.tabItemMovement.Name = "tabItemMovement";
            this.tabItemMovement.Padding = new System.Windows.Forms.Padding(10);
            this.tabItemMovement.Size = new System.Drawing.Size(952, 570);
            this.tabItemMovement.TabIndex = 2;
            this.tabItemMovement.Text = "Analisis Fast / Slow Moving Barang";
            this.tabItemMovement.UseVisualStyleBackColor = true;
            // 
            // dgvMovements
            // 
            this.dgvMovements.AllowUserToAddRows = false;
            this.dgvMovements.AllowUserToDeleteRows = false;
            this.dgvMovements.BackgroundColor = System.Drawing.Color.White;
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovements.Location = new System.Drawing.Point(10, 10);
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.ReadOnly = true;
            this.dgvMovements.RowTemplate.Height = 35;
            this.dgvMovements.Size = new System.Drawing.Size(932, 550);
            this.dgvMovements.TabIndex = 0;
            // 
            // tabCashFlow
            // 
            this.tabCashFlow.Controls.Add(this.lblNetCash);
            this.tabCashFlow.Controls.Add(this.lblOutflow);
            this.tabCashFlow.Controls.Add(this.lblInflow);
            this.tabCashFlow.Location = new System.Drawing.Point(4, 26);
            this.tabCashFlow.Name = "tabCashFlow";
            this.tabCashFlow.Padding = new System.Windows.Forms.Padding(20);
            this.tabCashFlow.Size = new System.Drawing.Size(952, 570);
            this.tabCashFlow.TabIndex = 3;
            this.tabCashFlow.Text = "Laporan Arus Kas (Cash Flow)";
            this.tabCashFlow.UseVisualStyleBackColor = true;
            // 
            // lblInflow
            // 
            this.lblInflow.AutoSize = true;
            this.lblInflow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblInflow.ForeColor = System.Drawing.Color.FromArgb(25, 135, 84);
            this.lblInflow.Location = new System.Drawing.Point(20, 25);
            this.lblInflow.Name = "lblInflow";
            this.lblInflow.Size = new System.Drawing.Size(184, 20);
            this.lblInflow.TabIndex = 0;
            this.lblInflow.Text = "Arus Kas Masuk: Rp 0";
            // 
            // lblOutflow
            // 
            this.lblOutflow.AutoSize = true;
            this.lblOutflow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOutflow.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.lblOutflow.Location = new System.Drawing.Point(20, 65);
            this.lblOutflow.Name = "lblOutflow";
            this.lblOutflow.Size = new System.Drawing.Size(193, 20);
            this.lblOutflow.TabIndex = 1;
            this.lblOutflow.Text = "Arus Kas Keluar: Rp 0";
            // 
            // lblNetCash
            // 
            this.lblNetCash.AutoSize = true;
            this.lblNetCash.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNetCash.ForeColor = System.Drawing.Color.FromArgb(13, 110, 253);
            this.lblNetCash.Location = new System.Drawing.Point(20, 115);
            this.lblNetCash.Name = "lblNetCash";
            this.lblNetCash.Size = new System.Drawing.Size(262, 25);
            this.lblNetCash.TabIndex = 2;
            this.lblNetCash.Text = "ARUS KAS BERSIH: Rp 0";
            // 
            // UcReporting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlReports);
            this.Controls.Add(this.panelFilter);
            this.Name = "UcReporting";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(980, 680);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.tabControlReports.ResumeLayout(false);
            this.tabSalesProfit.ResumeLayout(false);
            this.tabSalesProfit.PerformLayout();
            this.tabAging.ResumeLayout(false);
            this.tabAging.PerformLayout();
            this.tabItemMovement.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.tabCashFlow.ResumeLayout(false);
            this.tabCashFlow.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabSalesProfit;
        private System.Windows.Forms.Label lblOmset;
        private System.Windows.Forms.Label lblTxCount;
        private System.Windows.Forms.Label lblCashSales;
        private System.Windows.Forms.Label lblCreditSales;
        private System.Windows.Forms.Label lblGrossProfit;
        private System.Windows.Forms.Label lblMargin;
        private System.Windows.Forms.Label lblCogs;
        private System.Windows.Forms.TabPage tabAging;
        private System.Windows.Forms.Label lblRecAgingTitle;
        private System.Windows.Forms.Label lblRec0_30;
        private System.Windows.Forms.Label lblRec31_60;
        private System.Windows.Forms.Label lblRec61_90;
        private System.Windows.Forms.Label lblRecOver90;
        private System.Windows.Forms.Label lblRecTotal;
        private System.Windows.Forms.Label lblPayAgingTitle;
        private System.Windows.Forms.Label lblPay0_30;
        private System.Windows.Forms.Label lblPay31_60;
        private System.Windows.Forms.Label lblPay61_90;
        private System.Windows.Forms.Label lblPayOver90;
        private System.Windows.Forms.Label lblPayTotal;
        private System.Windows.Forms.TabPage tabItemMovement;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.TabPage tabCashFlow;
        private System.Windows.Forms.Label lblInflow;
        private System.Windows.Forms.Label lblOutflow;
        private System.Windows.Forms.Label lblNetCash;
    }
}
