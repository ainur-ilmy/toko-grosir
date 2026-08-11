/* =========================================================================
 * MODULE   : UcSalesCredit
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.SalesCredit.Models;
using TokoGrosirDesktop.Modules.SalesCredit.Presenters;

namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    public partial class UcSalesCredit : UserControl, ISalesCreditView
    {
        private readonly SalesCreditPresenter _presenter;

        public UcSalesCredit()
        {
            InitializeComponent();
            _presenter = new SalesCreditPresenter(this);

            this.Load += UcSalesCredit_Load;
            SetupGridReceivables();
            SetupGridReturns();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcSalesCredit_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridReceivables
        private void SetupGridReceivables()
        {
            dgvReceivables.AutoGenerateColumns = false;
            dgvReceivables.Columns.Clear();

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "InvoiceNoDisplay",
                HeaderText = "No Faktur",
                Width = 140
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerNameDisplay",
                HeaderText = "Nama Pelanggan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Total Belanja (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaidAmountDisplay",
                HeaderText = "Sudah Dibayar (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RemainingAmount",
                HeaderText = "Sisa Piutang (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DueDate",
                HeaderText = "Jatuh Tempo",
                Width = 110
            });

            var btnPay = new DataGridViewButtonColumn
            {
                Name = "ColPayRec",
                HeaderText = "Pelunasan",
                Text = "💳 Bayar Piutang",
                UseColumnTextForButtonValue = true,
                Width = 130
            };
            dgvReceivables.Columns.Add(btnPay);
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridReturns
        private void SetupGridReturns()
        {
            dgvReturns.AutoGenerateColumns = false;
            dgvReturns.Columns.Clear();

            dgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnNoDisplay",
                HeaderText = "No Retur",
                Width = 140
            });

            dgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnDateDisplay",
                HeaderText = "Tanggal Retur",
                Width = 120
            });

            dgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "InvoiceNoDisplay",
                HeaderText = "No Faktur Rujukan",
                Width = 140
            });

            dgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerNameDisplay",
                HeaderText = "Pelanggan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalRefundAmount",
                HeaderText = "Nilai Refund (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RefundType",
                HeaderText = "Jenis Refund",
                Width = 120
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ReceivableSearchKeyword => txtRecSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ReturnSearchKeyword => txtRetSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnRecSearch.Enabled;
            set
            {
                btnRecSearch.Enabled = !value;
                btnRetSearch.Enabled = !value;
                btnCreateReturn.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetReceivablesDataSource(List<CustomerReceivableModel> list)
        {
            dgvReceivables.DataSource = null;
            dgvReceivables.DataSource = list;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetSalesReturnsDataSource(List<SalesReturnModel> list)
        {
            dgvReturns.DataSource = null;
            dgvReturns.DataSource = list;
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnRecSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadReceivablesAsync();
        }

        // Fungsi pengendali logika DgvReceivables_CellContentClick
        private async void DgvReceivables_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvReceivables.Columns[e.ColumnIndex].Name == "ColPayRec")
            {
                var rec = (CustomerReceivableModel)dgvReceivables.Rows[e.RowIndex].DataBoundItem;
                if (rec.RemainingAmount <= 0)
                {
                    ShowMessage($"Piutang faktur '{rec.InvoiceNoDisplay}' sudah lunas.", "Info", false);
                    return;
                }

                using (var frm = new FrmReceivablePaymentInput(rec.Id, rec.InvoiceNoDisplay, rec.CustomerNameDisplay, rec.RemainingAmount))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        await _presenter.LoadReceivablesAsync();
                    }
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnRetSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadSalesReturnsAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateReturn_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSalesReturnInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadSalesReturnsAsync();
                }
            }
        }
    }
}
