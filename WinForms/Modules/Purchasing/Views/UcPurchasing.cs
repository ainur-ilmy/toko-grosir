/* =========================================================================
 * MODULE   : UcPurchasing
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Presenters;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public partial class UcPurchasing : UserControl, IPurchasingView
    {
        private readonly PurchasingPresenter _presenter;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<PurchaseOrderModel> _poGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<SupplierPayableModel> _payGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<PurchaseReturnModel> _retGridHelper;

        public UcPurchasing()
        {
            InitializeComponent();
            _presenter = new PurchasingPresenter(this);

            this.Load += UcPurchasing_Load;
            SetupGridOrders();
            SetupGridPayables();
            SetupGridReturns();

            _poGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<PurchaseOrderModel>(dgvPurchaseOrders);
            _payGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<SupplierPayableModel>(dgvPayables);
            _retGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<PurchaseReturnModel>(dgvPurchaseReturns);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcPurchasing_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridOrders
        private void SetupGridOrders()
        {
            dgvPurchaseOrders.AutoGenerateColumns = false;
            dgvPurchaseOrders.Columns.Clear();

            dgvPurchaseOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PoNoDisplay",
                HeaderText = "No PO",
                Width = 140
            });

            dgvPurchaseOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderDateDisplay",
                HeaderText = "Tanggal PO",
                Width = 130
            });

            dgvPurchaseOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SupplierNameDisplay",
                HeaderText = "Nama Supplier",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPurchaseOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "WarehouseNameDisplay",
                HeaderText = "Gudang Tujuan",
                Width = 150
            });

            dgvPurchaseOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Total Belanja (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPurchaseOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                Width = 110
            });

            dgvPurchaseOrders.CellDoubleClick += DgvPurchaseOrders_CellDoubleClick;
        }

        // Fungsi pengendali logika DgvPurchaseOrders_CellDoubleClick
        private void DgvPurchaseOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnEditPo_Click(sender, e);
            }
        }

        // Fungsi pengendali logika GetSelectedPurchaseOrder
        public PurchaseOrderModel GetSelectedPurchaseOrder()
        {
            if (dgvPurchaseOrders.CurrentRow != null && dgvPurchaseOrders.CurrentRow.DataBoundItem is PurchaseOrderModel item)
            {
                return item;
            }
            return null;
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (tabControlMain.SelectedTab == tabOrders)
            {
                if (keyData == Keys.F2)
                {
                    BtnCreatePo_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F4)
                {
                    BtnEditPo_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F8)
                {
                    BtnDeletePo_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F5)
                {
                    BtnReceivePo_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            if (tabControlMain.SelectedTab == tabPayables)
            {
                if (keyData == Keys.F2)
                {
                    BtnPayDebt_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F4)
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

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridPayables
        private void SetupGridPayables()
        {
            dgvPayables.AutoGenerateColumns = false;
            dgvPayables.Columns.Clear();

            dgvPayables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "InvoiceNoDisplay",
                HeaderText = "No Faktur PO",
                Width = 140
            });

            dgvPayables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SupplierNameDisplay",
                HeaderText = "Supplier / Vendor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPayables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Total Tagihan (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPayables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaidAmount",
                HeaderText = "Sudah Dibayar (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPayables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RemainingAmount",
                HeaderText = "Sisa Utang (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPayables.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusDisplay",
                HeaderText = "Status Pelunasan",
                Width = 130
            });

            dgvPayables.CellDoubleClick += DgvPayables_CellDoubleClick;
            dgvPayables.CellFormatting += DgvPayables_CellFormatting;
        }

        private void DgvPayables_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPayables.Columns[e.ColumnIndex].DataPropertyName == "StatusDisplay")
            {
                var val = e.Value?.ToString();
                if (val == "UNPAID")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.Red;
                    e.CellStyle.Font = new System.Drawing.Font(dgvPayables.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "PARTIAL")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                    e.CellStyle.Font = new System.Drawing.Font(dgvPayables.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "PAID")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.ForestGreen;
                    e.CellStyle.Font = new System.Drawing.Font(dgvPayables.Font, System.Drawing.FontStyle.Bold);
                }
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridReturns
        private void SetupGridReturns()
        {
            dgvPurchaseReturns.AutoGenerateColumns = false;
            dgvPurchaseReturns.Columns.Clear();

            dgvPurchaseReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnNoDisplay",
                HeaderText = "No Retur",
                Width = 140
            });

            dgvPurchaseReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnDateDisplay",
                HeaderText = "Tanggal Retur",
                Width = 130
            });

            dgvPurchaseReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PoNoDisplay",
                HeaderText = "No PO Rujukan",
                Width = 140
            });

            dgvPurchaseReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SupplierNameDisplay",
                HeaderText = "Supplier / Vendor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPurchaseReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalRefundAmount",
                HeaderText = "Nilai Retur (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPurchaseReturns.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusDisplay",
                HeaderText = "Status Workflow",
                Width = 120
            });

            dgvPurchaseReturns.CellDoubleClick += DgvPurchaseReturns_CellDoubleClick;
            dgvPurchaseReturns.CellFormatting += DgvPurchaseReturns_CellFormatting;
        }

        // Fungsi pengendali logika DgvPurchaseReturns_CellFormatting
        private void DgvPurchaseReturns_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPurchaseReturns.Columns[e.ColumnIndex].DataPropertyName == "StatusDisplay")
            {
                var val = e.Value?.ToString();
                if (val == "DRAFT")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                    e.CellStyle.Font = new System.Drawing.Font(dgvPurchaseReturns.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "POSTED")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.ForestGreen;
                    e.CellStyle.Font = new System.Drawing.Font(dgvPurchaseReturns.Font, System.Drawing.FontStyle.Bold);
                }
                else if (val == "CANCELLED")
                {
                    e.CellStyle.ForeColor = System.Drawing.Color.Red;
                    e.CellStyle.Font = new System.Drawing.Font(dgvPurchaseReturns.Font, System.Drawing.FontStyle.Bold);
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PoSearchKeyword => txtPoSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PayableSearchKeyword => txtPaySearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ReturnSearchKeyword => txtRetSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnPoSearch.Enabled;
            set
            {
                btnPoSearch.Enabled = !value;
                btnCreatePo.Enabled = !value;
                btnPaySearch.Enabled = !value;
                btnRetSearch.Enabled = !value;
                btnCreateReturn.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPurchaseOrdersDataSource(List<PurchaseOrderModel> list)
        {
            if (_poGridHelper != null) _poGridHelper.SetData(list);
            else { dgvPurchaseOrders.DataSource = null; dgvPurchaseOrders.DataSource = list; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPayablesDataSource(List<SupplierPayableModel> list)
        {
            if (_payGridHelper != null) _payGridHelper.SetData(list);
            else { dgvPayables.DataSource = null; dgvPayables.DataSource = list; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPurchaseReturnsDataSource(List<PurchaseReturnModel> list)
        {
            if (_retGridHelper != null) _retGridHelper.SetData(list);
            else { dgvPurchaseReturns.DataSource = null; dgvPurchaseReturns.DataSource = list; }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPoSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadPurchaseOrdersAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreatePo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmPurchaseOrderInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPurchaseOrdersAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditPo_Click(object sender, EventArgs e)
        {
            var po = GetSelectedPurchaseOrder();
            if (po == null)
            {
                ShowMessage("Silakan pilih nota PO pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            bool isReadOnly = (po.Status == "POSTED" || po.Status == "RECEIVED" || po.Status == "CANCELLED");

            using (var frm = new FrmPurchaseOrderInput(po, isReadOnly))
            {
                if (frm.ShowDialog() == DialogResult.OK && !isReadOnly)
                {
                    await _presenter.LoadPurchaseOrdersAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeletePo_Click(object sender, EventArgs e)
        {
            var po = GetSelectedPurchaseOrder();
            if (po == null)
            {
                ShowMessage("Silakan pilih nota PO pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (po.Status != "DRAFT")
            {
                ShowMessage($"Akses Ditolak!\n\nNota PO '{po.PoNoDisplay}' sudah berstatus '{po.Status}' (Barang sudah diterima/diposting ke gudang).\n\nNota PO berstatus {po.Status} tidak dapat dihapus demi menjaga konsistensi stok & akuntansi.", "Hapus PO Ditolak", true);
                return;
            }

            var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus draft Purchase Order '{po.PoNoDisplay}'?",
                "Konfirmasi Hapus Draft PO", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                await _presenter.DeletePurchaseOrderAsync(po.Id);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnReceivePo_Click(object sender, EventArgs e)
        {
            var po = GetSelectedPurchaseOrder();
            if (po == null)
            {
                ShowMessage("Silakan pilih nota PO pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (po.Status == "POSTED" || po.Status == "RECEIVED")
            {
                ShowMessage($"PO '{po.PoNoDisplay}' sudah berstatus POSTED / RECEIVED.", "Informasi", false);
                return;
            }

            var confirm = MessageBox.Show($"Apakah Anda yakin ingin memposting penerimaan barang untuk PO '{po.PoNoDisplay}'?\n\nPosting akan menambahkan stok barang ke gudang dan mencatat kartu stok.",
                "Konfirmasi Penerimaan Barang", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                await _presenter.ReceivePurchaseOrderAsync(po.Id);
            }
        }

        // Fungsi pengendali logika GetSelectedPayable
        public SupplierPayableModel GetSelectedPayable()
        {
            if (dgvPayables.SelectedRows.Count > 0)
            {
                return dgvPayables.SelectedRows[0].DataBoundItem as SupplierPayableModel;
            }
            if (dgvPayables.CurrentRow != null && dgvPayables.CurrentRow.Index >= 0)
            {
                return dgvPayables.CurrentRow.DataBoundItem as SupplierPayableModel;
            }
            return null;
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPaySearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadPayablesAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPayDebt_Click(object sender, EventArgs e)
        {
            var pay = GetSelectedPayable();
            if (pay == null)
            {
                ShowMessage("Silakan pilih faktur utang pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (pay.RemainingAmount <= 0)
            {
                ShowMessage($"Utang faktur '{pay.InvoiceNoDisplay}' sudah lunas.", "Informasi", false);
                return;
            }

            using (var frm = new FrmPayableInput(pay.Id, pay.InvoiceNoDisplay, pay.SupplierNameDisplay, pay.RemainingAmount))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPayablesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPayHistory_Click(object sender, EventArgs e)
        {
            var pay = GetSelectedPayable();
            if (pay == null)
            {
                ShowMessage("Silakan pilih faktur utang pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            using (var frm = new FrmPayableHistory(pay))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPayablesAsync();
                }
            }
        }

        // Fungsi pengendali logika DgvPayables_CellDoubleClick
        private void DgvPayables_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnPayDebt_Click(sender, e);
            }
        }

        // Fungsi pengendali logika GetSelectedPurchaseReturn
        public PurchaseReturnModel GetSelectedPurchaseReturn()
        {
            if (dgvPurchaseReturns.SelectedRows.Count > 0)
            {
                return dgvPurchaseReturns.SelectedRows[0].DataBoundItem as PurchaseReturnModel;
            }
            if (dgvPurchaseReturns.CurrentRow != null && dgvPurchaseReturns.CurrentRow.Index >= 0)
            {
                return dgvPurchaseReturns.CurrentRow.DataBoundItem as PurchaseReturnModel;
            }
            return null;
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnRetSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadPurchaseReturnsAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateReturn_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmPurchaseReturnInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPurchaseReturnsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPostReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedPurchaseReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (ret.StatusDisplay != "DRAFT")
            {
                ShowMessage($"Transaksi retur {ret.ReturnNoDisplay} sudah dalam status {ret.StatusDisplay}.", "Peringatan", false);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin memposting transaksi retur {ret.ReturnNoDisplay}?\n\nStok gudang akan dipotong dan saldo utang supplier akan dikurangi.", "Konfirmasi Posting Retur", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _presenter.PostPurchaseReturnAsync(ret.Id);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedPurchaseReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (!ret.IsEditable)
            {
                ShowMessage($"Transaksi retur {ret.ReturnNoDisplay} berstatus {ret.StatusDisplay} (Read-Only) dan tidak dapat di-edit. Silakan batalkan transaksi jika terdapat kesalahan.", "Peringatan Akses", false);
                return;
            }

            using (var frm = new FrmPurchaseReturnInput(ret, isReadOnly: false))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPurchaseReturnsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnReopenDraft_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedPurchaseReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (ret.StatusDisplay != "POSTED")
            {
                ShowMessage($"Hanya transaksi retur berstatus POSTED yang dapat direvisi. Transaksi retur {ret.ReturnNoDisplay} berstatus {ret.StatusDisplay}.", "Peringatan", false);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin merevisi transaksi retur {ret.ReturnNoDisplay} kembali ke status DRAFT?\n\nStok gudang & utang supplier akan dipulihkan sementara, dan Anda dapat langsung meng-edit detail barang retur.", "Konfirmasi Revisi ke Draft", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var reopened = await _presenter.ReopenPurchaseReturnDraftAsync(ret.Id);
                if (reopened != null)
                {
                    using (var frm = new FrmPurchaseReturnInput(reopened, isReadOnly: false))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            await _presenter.LoadPurchaseReturnsAsync();
                        }
                    }
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedPurchaseReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin membatalkan & menghapus transaksi retur {ret.ReturnNoDisplay}?\n\nStok barang akan dikembalikan ke gudang dan saldo utang supplier akan dipulihkan.", "Konfirmasi Hapus Retur", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _presenter.DeletePurchaseReturnAsync(ret.Id);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnViewReturn_Click(object sender, EventArgs e)
        {
            var ret = GetSelectedPurchaseReturn();
            if (ret == null)
            {
                ShowMessage("Silakan pilih transaksi retur pada tabel terlebih dahulu.", "Peringatan", false);
                return;
            }

            using (var frm = new FrmPurchaseReturnInput(ret, isReadOnly: true))
            {
                frm.ShowDialog();
            }
        }

        // Fungsi pengendali logika DgvPurchaseReturns_CellDoubleClick
        private void DgvPurchaseReturns_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnViewReturn_Click(sender, e);
            }
        }
    }
}
