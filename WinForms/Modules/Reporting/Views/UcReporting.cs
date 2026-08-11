/* =========================================================================
 * MODULE   : UcReporting
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.Reporting.Models;
using TokoGrosirDesktop.Modules.Reporting.Presenters;

namespace TokoGrosirDesktop.Modules.Reporting.Views
{
    public partial class UcReporting : UserControl, IReportingView
    {
        private readonly ReportingPresenter _presenter;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<ItemMovementReportModel> _moveGridHelper;

        public UcReporting()
        {
            InitializeComponent();
            _presenter = new ReportingPresenter(this);

            dtpStart.Value = DateTime.Now.AddDays(-30);
            dtpEnd.Value = DateTime.Now;

            this.Load += UcReporting_Load;
            SetupGridMovements();
            _moveGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<ItemMovementReportModel>(dgvMovements);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcReporting_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridMovements
        private void SetupGridMovements()
        {
            dgvMovements.AutoGenerateColumns = false;
            dgvMovements.Columns.Clear();

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemCode",
                HeaderText = "Kode Barang",
                Width = 130
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemName",
                HeaderText = "Nama Barang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "QtySoldDisplay",
                HeaderText = "Total Qty Terjual",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalTurnoverAmount",
                HeaderText = "Total Omset Item (Rp)",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvMovements.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MovementCategory",
                HeaderText = "Kategori Perputaran",
                Width = 160
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StartDate => dtpStart.Value.ToString("yyyy-MM-dd");

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EndDate => dtpEnd.Value.ToString("yyyy-MM-dd");

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnRefresh.Enabled;
            set
            {
                btnRefresh.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetSalesOverview(List<SalesOverviewItemModel> salesList)
        {
            if (salesList == null) return;
            decimal totalOmset = salesList.Sum(s => s.TotalOmset);
            int totalTx = salesList.Sum(s => s.TotalTransactions);

            lblOmset.Text = $"Total Omset (Gross): Rp {totalOmset:N0}";
            lblTxCount.Text = $"Jumlah Transaksi POS: {totalTx}";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetSalesSummary(SalesReportSummaryModel sales)
        {
            if (sales == null) return;
            lblOmset.Text = $"Total Omset (Gross): Rp {sales.TotalSalesAmount:N0}";
            lblTxCount.Text = $"Jumlah Transaksi POS: {sales.TotalTransactions}";
            lblCashSales.Text = $"Penjualan Tunai: Rp {sales.CashSales:N0}";
            lblCreditSales.Text = $"Penjualan Tempo (Credit): Rp {sales.CreditSales:N0}";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetProfitLossSummary(ProfitLossReportModel pl)
        {
            if (pl == null) return;
            lblCogs.Text = $"Total HPP (Harga Pokok): Rp {pl.CogsDisplay:N0}";
            lblMargin.Text = $"Margin Keuntungan: {pl.GrossMarginDisplay:N2}%";
            lblGrossProfit.Text = $"Laba Kotor (Gross Profit): Rp {pl.GrossProfitDisplay:N0}";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetReceivableAging(AgingReportModel aging)
        {
            if (aging == null) return;
            lblRec0_30.Text = $"0 - 30 Hari: Rp {aging.Bucket0To30:N0}";
            lblRec31_60.Text = $"31 - 60 Hari: Rp {aging.Bucket31To60:N0}";
            lblRec61_90.Text = $"61 - 90 Hari: Rp {aging.Bucket61To90:N0}";
            lblRecOver90.Text = $"> 90 Hari: Rp {aging.BucketOver90:N0}";
            lblRecTotal.Text = $"Total Piutang (Macet): Rp {aging.TotalOutstanding:N0}";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetReceivableAgingList(List<AgingItemModel> list)
        {
            if (list == null) return;
            decimal total = list.Sum(x => x.RemainingAmount);
            lblRecTotal.Text = $"Total Piutang Berjalan: Rp {total:N0} ({list.Count} Transaksi)";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPayableAging(AgingReportModel aging)
        {
            if (aging == null) return;
            lblPay0_30.Text = $"0 - 30 Hari: Rp {aging.Bucket0To30:N0}";
            lblPay31_60.Text = $"31 - 60 Hari: Rp {aging.Bucket31To60:N0}";
            lblPay61_90.Text = $"61 - 90 Hari: Rp {aging.Bucket61To90:N0}";
            lblPayOver90.Text = $"> 90 Hari: Rp {aging.BucketOver90:N0}";
            lblPayTotal.Text = $"Total Utang Dagang: Rp {aging.TotalOutstanding:N0}";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPayableAgingList(List<AgingItemModel> list)
        {
            if (list == null) return;
            decimal total = list.Sum(x => x.RemainingAmount);
            lblPayTotal.Text = $"Total Utang Dagang: Rp {total:N0} ({list.Count} Faktur)";
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemMovementsDataSource(List<ItemMovementReportModel> movements)
        {
            if (_moveGridHelper != null) _moveGridHelper.SetData(movements);
            else { dgvMovements.DataSource = null; dgvMovements.DataSource = movements; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCashFlowSummary(CashFlowReportModel cashFlow)
        {
            if (cashFlow == null) return;
            if (cashFlow.Flows != null && cashFlow.Flows.Count > 0)
            {
                decimal totalIn = cashFlow.Flows.Sum(f => f.Received);
                decimal totalOut = cashFlow.Flows.Sum(f => f.Spent);
                decimal net = totalIn - totalOut;

                lblInflow.Text = $"Arus Kas Masuk: Rp {totalIn:N0}";
                lblOutflow.Text = $"Arus Kas Keluar: Rp {totalOut:N0}";
                lblNetCash.Text = $"ARUS KAS BERSIH: Rp {net:N0}";
            }
            else
            {
                lblInflow.Text = $"Arus Kas Masuk: Rp {cashFlow.CashInflow:N0}";
                lblOutflow.Text = $"Arus Kas Keluar: Rp {cashFlow.CashOutflow:N0}";
                lblNetCash.Text = $"ARUS KAS BERSIH: Rp {cashFlow.NetCashFlow:N0}";
            }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            await _presenter.LoadAllReportsAsync();
        }
    }
}
