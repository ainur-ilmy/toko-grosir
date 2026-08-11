/* =========================================================================
 * MODULE   : UcSales
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Sales.Models;
using TokoGrosirDesktop.Modules.Sales.Presenters;

namespace TokoGrosirDesktop.Modules.Sales.Views
{
    public partial class UcSales : UserControl, ISalesView
    {
        private readonly SalesPresenter _presenter;
        private List<CustomerReceivableModel> _allReceivables = new List<CustomerReceivableModel>();
        private List<SalesReturnModel> _allSalesReturns = new List<SalesReturnModel>();
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<CustomerReceivableModel> _recGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<SalesReturnModel> _retGridHelper;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnRecSearch.Enabled;
            set
            {
                btnRecSearch.Enabled = !value;
                btnRetSearch.Enabled = !value;
                btnPayDebt.Enabled = !value;
                btnCreateReturn.Enabled = !value;
            }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title = "Informasi", bool isError = false)
        {
            MessageBoxIcon icon = isError ? MessageBoxIcon.Error : MessageBoxIcon.Information;
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }

        public UcSales()
        {
            InitializeComponent();
            _presenter = new SalesPresenter(this);

            SetupGridReceivables();
            SetupGridReturns();

            _recGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<CustomerReceivableModel>(dgvReceivables);
            _retGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<SalesReturnModel>(dgvSalesReturns);

            this.Load += UcSales_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcSales_Load(object sender, EventArgs e)
        {
            IsLoading = true;
            await _presenter.InitializeAsync();
            IsLoading = false;
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (tabControlMain.SelectedTab == tabReceivables)
            {
                if (keyData == Keys.F2)
                {
                    BtnPayDebt_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F5)
                {
                    BtnPayHistory_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            if (tabControlMain.SelectedTab == tabReturns)
            {
                if (keyData == Keys.F2)
                {
                    BtnCreateReturn_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F3)
                {
                    BtnPostReturn_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F4)
                {
                    BtnEditReturn_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F5)
                {
                    BtnViewReturn_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F6)
                {
                    BtnReopenDraft_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F8)
                {
                    BtnDeleteReturn_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridReceivables
        private void SetupGridReceivables()
        {
            dgvReceivables.AutoGenerateColumns = false;
            dgvReceivables.Columns.Clear();

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerNameDisplay",
                HeaderText = "Nama Pelanggan",
                Width = 200
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SaleNoDisplay",
                HeaderText = "Faktur POS Penjualan",
                Width = 160
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Total Piutang (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RemainingAmount",
                HeaderText = "Sisa Piutang (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusDisplay",
                HeaderText = "Status Kelunasan",
                Width = 120
            });

            dgvReceivables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DueDateDisplay",
                HeaderText = "Jatuh Tempo",
                Width = 120
            });

            dgvReceivables.CellDoubleClick += DgvReceivables_CellDoubleClick;
            dgvReceivables.CellFormatting += DgvReceivables_CellFormatting;
        }

        // Fungsi pengendali logika DgvReceivables_CellFormatting
        private void DgvReceivables_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvReceivables.Columns[e.ColumnIndex].DataPropertyName == "StatusDisplay")
            {
                var val = e.Value?.ToString();
                if (val == "LUNAS")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.ForestGreen;
                    e.CellStyle.Font = new System.Drawing.Font(dgvReceivables.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "SEBAGIAN")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                    e.CellStyle.Font = new System.Drawing.Font(dgvReceivables.Font, System.Drawing.FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.Red;
                    e.CellStyle.Font = new System.Drawing.Font(dgvReceivables.Font, System.Drawing.FontStyle.Bold);
                }
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridReturns
        private void SetupGridReturns()
        {
            dgvSalesReturns.AutoGenerateColumns = false;
            dgvSalesReturns.Columns.Clear();

            dgvSalesReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnNoDisplay",
                HeaderText = "No Retur",
                Width = 140
            });

            dgvSalesReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnDateDisplay",
                HeaderText = "Tanggal Retur",
                Width = 130
            });

            dgvSalesReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SaleNoDisplay",
                HeaderText = "Faktur POS Rujukan",
                Width = 150
            });

            dgvSalesReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerNameDisplay",
                HeaderText = "Pelanggan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvSalesReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalRefundAmount",
                HeaderText = "Nilai Retur (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvSalesReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusDisplay",
                HeaderText = "Status Workflow",
                Width = 120
            });

            dgvSalesReturns.CellDoubleClick += DgvSalesReturns_CellDoubleClick;
            dgvSalesReturns.CellFormatting += DgvSalesReturns_CellFormatting;
        }

        // Fungsi pengendali logika DgvSalesReturns_CellFormatting
        private void DgvSalesReturns_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSalesReturns.Columns[e.ColumnIndex].DataPropertyName == "StatusDisplay")
            {
                var val = e.Value?.ToString();
                if (val == "DRAFT")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                    e.CellStyle.Font = new System.Drawing.Font(dgvSalesReturns.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "POSTED")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.ForestGreen;
                    e.CellStyle.Font = new System.Drawing.Font(dgvSalesReturns.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "CANCELLED")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.Red;
                    e.CellStyle.Font = new System.Drawing.Font(dgvSalesReturns.Font, System.Drawing.FontStyle.Bold);
                }
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void BindReceivables(List<CustomerReceivableModel> receivables)
        {
            _allReceivables = receivables ?? new List<CustomerReceivableModel>();
            if (_recGridHelper != null) _recGridHelper.SetData(_allReceivables);
            else FilterReceivables();
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void BindSalesReturns(List<SalesReturnModel> returns)
        {
            _allSalesReturns = returns ?? new List<SalesReturnModel>();
            if (_retGridHelper != null) _retGridHelper.SetData(_allSalesReturns);
            else FilterReturns();
        }

        // Menyaring baris data tabel berdasarkan kata kunci pencarian secara real-time
        private void FilterReceivables()
        {
            string q = txtRecSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(q))
            {
                dgvReceivables.DataSource = _allReceivables;
            }
            else
            {
                dgvReceivables.DataSource = _allReceivables.Where(r =>
                    (r.CustomerNameDisplay != null && r.CustomerNameDisplay.ToLower().Contains(q)) ||
                    (r.SaleNoDisplay != null && r.SaleNoDisplay.ToLower().Contains(q))
                ).ToList();
            }
        }

        // Menyaring baris data tabel berdasarkan kata kunci pencarian secara real-time
        private void FilterReturns()
        {
            string q = txtRetSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(q))
            {
                dgvSalesReturns.DataSource = _allSalesReturns;
            }
            else
            {
                dgvSalesReturns.DataSource = _allSalesReturns.Where(r =>
                    (r.ReturnNoDisplay != null && r.ReturnNoDisplay.ToLower().Contains(q)) ||
                    (r.SaleNoDisplay != null && r.SaleNoDisplay.ToLower().Contains(q)) ||
                    (r.CustomerNameDisplay != null && r.CustomerNameDisplay.ToLower().Contains(q))
                ).ToList();
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnRecSearch_Click(object sender, EventArgs e)
        {
            FilterReceivables();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnRetSearch_Click(object sender, EventArgs e)
        {
            FilterReturns();
        }

        // Fungsi pengendali logika GetSelectedReceivable
        private CustomerReceivableModel GetSelectedReceivable()
        {
            if (dgvReceivables.CurrentRow != null && dgvReceivables.CurrentRow.DataBoundItem is CustomerReceivableModel rec)
            {
                return rec;
            }
            return null;
        }

        // Fungsi pengendali logika GetSelectedSalesReturn
        private SalesReturnModel GetSelectedSalesReturn()
        {
            if (dgvSalesReturns.CurrentRow != null && dgvSalesReturns.CurrentRow.DataBoundItem is SalesReturnModel ret)
            {
                return ret;
            }
            return null;
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPayDebt_Click(object sender, EventArgs e)
        {
            var rec = GetSelectedReceivable();
            if (rec == null)
            {
                ShowMessage("Silakan pilih data piutang pelanggan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (rec.Status == "PAID" || rec.RemainingAmount <= 0)
            {
                ShowMessage($"Piutang pelanggan {rec.CustomerNameDisplay} ({rec.SaleNoDisplay}) sudah lunas.", "Informasi", false);
                return;
            }

            using (var frm = new FrmPayReceivable(rec, _presenter))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadReceivablesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnPayHistory_Click(object sender, EventArgs e)
        {
            var rec = GetSelectedReceivable();
            if (rec == null)
            {
                ShowMessage("Silakan pilih data piutang pelanggan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            using (var frm = new FrmReceivableHistory(rec, _presenter))
            {
                frm.ShowDialog();
            }
        }

        // Fungsi pengendali logika DgvReceivables_CellDoubleClick
        private void DgvReceivables_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnPayHistory_Click(sender, e);
            }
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

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPostReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedSalesReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur penjualan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (ret.StatusDisplay != "DRAFT")
            {
                ShowMessage($"Transaksi retur {ret.ReturnNoDisplay} sudah dalam status {ret.StatusDisplay}.", "Peringatan", false);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin memposting transaksi retur {ret.ReturnNoDisplay}?\n\nStok barang akan ditambahkan ke gudang dan piutang pelanggan/kas akan dipotong.", "Konfirmasi Posting Retur", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _presenter.PostSalesReturnAsync(ret.Id);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedSalesReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur penjualan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (!ret.IsEditable)
            {
                ShowMessage($"Transaksi retur {ret.ReturnNoDisplay} berstatus {ret.StatusDisplay} (Read-Only) dan tidak dapat di-edit. Silakan gunakan tombol [F6] Revisi jika terdapat kesalahan.", "Peringatan Akses", false);
                return;
            }

            using (var frm = new FrmSalesReturnInput(ret, isReadOnly: false))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadSalesReturnsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnReopenDraft_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedSalesReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur penjualan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (ret.StatusDisplay != "POSTED")
            {
                ShowMessage($"Hanya transaksi retur berstatus POSTED yang dapat direvisi. Transaksi retur {ret.ReturnNoDisplay} berstatus {ret.StatusDisplay}.", "Peringatan", false);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin merevisi transaksi retur {ret.ReturnNoDisplay} kembali ke status DRAFT?\n\nStok gudang & piutang pelanggan akan dipulihkan sementara, dan Anda dapat langsung meng-edit detail barang retur.", "Konfirmasi Revisi ke Draft", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var reopened = await _presenter.ReopenSalesReturnDraftAsync(ret.Id);
                if (reopened != null)
                {
                    using (var frm = new FrmSalesReturnInput(reopened, isReadOnly: false))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            await _presenter.LoadSalesReturnsAsync();
                        }
                    }
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedSalesReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur penjualan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin membatalkan & menghapus transaksi retur {ret.ReturnNoDisplay}?\n\nStok barang akan dikurangi kembali dari gudang dan piutang pelanggan akan dipulihkan.", "Konfirmasi Hapus Retur", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _presenter.DeleteSalesReturnAsync(ret.Id);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnViewReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedSalesReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur penjualan pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            using (var frm = new FrmSalesReturnInput(ret, isReadOnly: true))
            {
                frm.ShowDialog();
            }
        }

        // Fungsi pengendali logika DgvSalesReturns_CellDoubleClick
        private void DgvSalesReturns_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnViewReturn_Click(sender, e);
            }
        }
    }
}
