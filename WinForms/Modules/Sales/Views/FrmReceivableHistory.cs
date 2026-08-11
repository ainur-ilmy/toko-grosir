/* =========================================================================
 * MODULE   : FrmReceivableHistory
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Sales.Models;
using TokoGrosirDesktop.Modules.Sales.Presenters;

namespace TokoGrosirDesktop.Modules.Sales.Views
{
    public partial class FrmReceivableHistory : BaseForm
    {
        private readonly CustomerReceivableModel _receivable;
        private readonly SalesPresenter _presenter;

        public FrmReceivableHistory(CustomerReceivableModel receivable, SalesPresenter presenter)
        {
            InitializeComponent();
            _receivable = receivable ?? throw new ArgumentNullException(nameof(receivable));
            _presenter = presenter ?? throw new ArgumentNullException(nameof(presenter));

            SetupGrid();
            this.Load += FrmReceivableHistory_Load;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel Grid
        private void SetupGrid()
        {
            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.Columns.Clear();

            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentNumber",
                HeaderText = "No. Transaksi",
                Width = 140
            });

            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaidAtDisplay",
                HeaderText = "Tanggal & Waktu",
                Width = 130
            });

            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentMethodNameDisplay",
                HeaderText = "Metode",
                Width = 120
            });

            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FormattedAmount",
                HeaderText = "Jumlah Pembayaran",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Notes",
                HeaderText = "Catatan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmReceivableHistory_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"📜 RIWAYAT CICILAN PIUTANG - {_receivable.CustomerNameDisplay} ({_receivable.SaleNoDisplay})";
            IsLoading = true;
            var list = await _presenter.GetReceivablePaymentsAsync(_receivable.Id);
            IsLoading = false;
            dgvHistory.DataSource = list;
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
