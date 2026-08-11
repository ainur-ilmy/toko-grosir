/* =========================================================================
 * MODULE   : FrmPayableHistory
 * DESKRIPSI: Form Riwayat Pembayaran Utang Supplier yang terhubung ke Web API.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Services;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public partial class FrmPayableHistory : BaseForm
    {
        private readonly SupplierPayableModel _payable;
        private readonly PurchasingApiService _apiService;

        public FrmPayableHistory(SupplierPayableModel payable)
        {
            InitializeComponent();
            _payable = payable ?? throw new ArgumentNullException(nameof(payable));
            _apiService = new PurchasingApiService();

            SetupHeader();
            SetupGrid();

            this.Load += FrmPayableHistory_Load;
        }

        private async void FrmPayableHistory_Load(object sender, EventArgs e)
        {
            await LoadPaymentHistoryAsync();
        }

        private async Task LoadPaymentHistoryAsync()
        {
            try
            {
                IsLoading = true;
                var payments = await _apiService.GetPaymentHistoryAsync(_payable.Id);
                _payable.Payments = payments ?? new List<PurchasePaymentHistoryModel>();

                lblPaidAmount.Text = $"Sudah Dibayar: Rp {_payable.PaidAmount:N0}";
                lblRemainingAmount.Text = $"Sisa Utang: Rp {_payable.RemainingAmount:N0}";
                lblStatus.Text = $"Status: {_payable.StatusDisplay}";

                btnPayNew.Enabled = _payable.RemainingAmount > 0;
                if (_payable.RemainingAmount <= 0)
                {
                    btnPayNew.Text = "✅ SUDAH LUNAS";
                }

                dgvPayments.DataSource = null;
                if (_payable.Payments.Count > 0)
                {
                    dgvPayments.DataSource = _payable.Payments;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Gagal memuat riwayat pembayaran: {ex.Message}", "Error Memuat Data", true);
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel Header
        private void SetupHeader()
        {
            lblInvoiceNo.Text = $"No Faktur: {_payable.InvoiceNoDisplay}";
            lblSupplier.Text = $"Supplier: {_payable.SupplierNameDisplay}";
            lblTotalAmount.Text = $"Total Tagihan: Rp {_payable.TotalAmount:N0}";
            lblPaidAmount.Text = $"Sudah Dibayar: Rp {_payable.PaidAmount:N0}";
            lblRemainingAmount.Text = $"Sisa Utang: Rp {_payable.RemainingAmount:N0}";
            lblStatus.Text = $"Status: {_payable.StatusDisplay}";

            btnPayNew.Enabled = _payable.RemainingAmount > 0;
            if (_payable.RemainingAmount <= 0)
            {
                btnPayNew.Text = "✅ SUDAH LUNAS";
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel Grid
        private void SetupGrid()
        {
            dgvPayments.AutoGenerateColumns = false;
            dgvPayments.Columns.Clear();

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentNumber",
                HeaderText = "No Pembayaran",
                Width = 140
            });

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaidAt",
                HeaderText = "Tanggal & Waktu Bayar",
                Width = 160
            });

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentMethodName",
                HeaderText = "Metode Pembayaran",
                Width = 150
            });

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AmountPaid",
                HeaderText = "Nominal Pembayaran (Rp)",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Notes",
                HeaderText = "Catatan / Keterangan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnPayNew_Click(object sender, EventArgs e)
        {
            if (_payable.RemainingAmount <= 0)
            {
                ShowMessage($"Utang faktur '{_payable.InvoiceNoDisplay}' sudah lunas.", "Informasi", false);
                return;
            }

            using (var frm = new FrmPayableInput(_payable.Id, _payable.InvoiceNoDisplay, _payable.SupplierNameDisplay, _payable.RemainingAmount))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await LoadPaymentHistoryAsync();
                    this.DialogResult = DialogResult.OK;
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
