/* =========================================================================
 * MODULE   : FrmPosPayment
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.Pos.Presenters;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.Pos.Views
{
    public partial class FrmPosPayment : BaseForm, IPosPaymentView
    {
        private readonly PosPaymentPresenter _presenter;
        private readonly decimal _grandTotal;
        private List<PaymentMethodModel> _paymentMethodsMaster;
        private readonly BindingList<PosPaymentDetailRequest> _paymentRows = new BindingList<PosPaymentDetailRequest>();
        private bool _isUpdatingCashInput = false;

        public FrmPosPayment(int customerId, int warehouseId, List<PosCartItemModel> cartItems, decimal grandTotal)
        {
            InitializeComponent();
            _grandTotal = grandTotal;
            _presenter = new PosPaymentPresenter(this, customerId, warehouseId, cartItems);

            lblGrandTotalValue.Text = $"Rp {_grandTotal:N0}";
            txtCashInput.Text = _grandTotal.ToString("N0");

            this.Load += FrmPosPayment_Load;
            SetupGridPayments();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmPosPayment_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
            txtCashInput.Focus();
            txtCashInput.SelectAll();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridPayments
        private void SetupGridPayments()
        {
            dgvPayments.AutoGenerateColumns = false;
            dgvPayments.DataSource = _paymentRows;
            dgvPayments.Columns.Clear();

            var colMethod = new DataGridViewComboBoxColumn
            {
                Name = "PaymentMethodId",
                DataPropertyName = "PaymentMethodId",
                HeaderText = "Metode Bayar ✏️",
                Width = 160,
                ValueMember = "Id",
                DisplayMember = "Name",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            };
            dgvPayments.Columns.Add(colMethod);

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Amount",
                HeaderText = "Nominal (Rp) ✏️",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReferenceNo",
                HeaderText = "No. Ref / EDC ✏️",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            _paymentRows.ListChanged += (s, e) => UpdatePaymentSummary();
            dgvPayments.CellValueChanged += (s, e) => UpdatePaymentSummary();
            dgvPayments.CellEndEdit += (s, e) => UpdatePaymentSummary();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal GrandTotal => _grandTotal;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalPaid => _paymentRows.Sum(p => p.Amount);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal ChangeAmount => TotalPaid > GrandTotal ? TotalPaid - GrandTotal : 0;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsCredit
        {
            get => chkIsCredit.Checked;
            set => chkIsCredit.Checked = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DueDate => dtpDueDate.Value.ToString("yyyy-MM-dd");

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<PosPaymentDetailRequest> Payments => new List<PosPaymentDetailRequest>(_paymentRows);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool IsLoading
        {
            set
            {
                base.IsLoading = value;
                btnFinish.Enabled = !value;
                btnCancel.Enabled = !value;
                btnFinish.Text = value ? "PROCESSING..." : "✔ BAYAR / SELESAI";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPaymentMethodsMaster(List<PaymentMethodModel> methods)
        {
            _paymentMethodsMaster = methods ?? new List<PaymentMethodModel>();
            if (dgvPayments.Columns["PaymentMethodId"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = _paymentMethodsMaster;
            }

            if (_paymentRows.Count == 0 && _paymentMethodsMaster.Count > 0)
            {
                decimal initialCash = ParseCashInput();
                _paymentRows.Add(new PosPaymentDetailRequest
                {
                    PaymentMethodId = _paymentMethodsMaster[0].Id,
                    PaymentMethodName = _paymentMethodsMaster[0].Name,
                    Amount = initialCash > 0 ? initialCash : _grandTotal,
                    ReferenceNo = string.Empty
                });
            }
        }

        // Fungsi pengendali logika ParseCashInput
        private decimal ParseCashInput()
        {
            string raw = txtCashInput.Text.Replace(".", "").Replace(",", "").Trim();
            if (decimal.TryParse(raw, out decimal val))
            {
                return val;
            }
            return 0;
        }

        // Fungsi pengendali logika TxtCashInput_TextChanged
        private void TxtCashInput_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingCashInput) return;

            decimal cashVal = ParseCashInput();
            if (_paymentRows.Count > 0)
            {
                _paymentRows[0].Amount = cashVal;
                dgvPayments.Refresh();
            }

            UpdatePaymentSummary();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnQuickCash_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                decimal targetVal = _grandTotal;
                if (btn == btn10k) targetVal = 10000;
                else if (btn == btn20k) targetVal = 20000;
                else if (btn == btn50k) targetVal = 50000;
                else if (btn == btn100k) targetVal = 100000;
                else if (btn == btnExact) targetVal = _grandTotal;

                _isUpdatingCashInput = true;
                txtCashInput.Text = targetVal.ToString("N0");
                _isUpdatingCashInput = false;

                if (_paymentRows.Count > 0)
                {
                    _paymentRows[0].Amount = targetVal;
                    dgvPayments.Refresh();
                }

                UpdatePaymentSummary();
            }
        }

        // Memperbarui perubahan data PaymentSummary yang telah disunting pengguna
        public void UpdatePaymentSummary()
        {
            lblTotalPaid.Text = $"Total Dibayar: Rp {TotalPaid:N0}";
            lblChange.Text = $"Kembalian: Rp {ChangeAmount:N0}";
        }

        // Fungsi pengendali logika CloseView
        public void CloseView(bool isSuccess)
        {
            this.DialogResult = isSuccess ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        // Fungsi pengendali logika ChkIsCredit_CheckedChanged
        private void ChkIsCredit_CheckedChanged(object sender, EventArgs e)
        {
            lblDueDate.Visible = chkIsCredit.Checked;
            dtpDueDate.Visible = chkIsCredit.Checked;
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnAddPaymentRow_Click(object sender, EventArgs e)
        {
            if (_paymentMethodsMaster != null && _paymentMethodsMaster.Count > 0)
            {
                decimal remaining = _grandTotal > TotalPaid ? _grandTotal - TotalPaid : 0;
                _paymentRows.Add(new PosPaymentDetailRequest
                {
                    PaymentMethodId = _paymentMethodsMaster[0].Id,
                    PaymentMethodName = _paymentMethodsMaster[0].Name,
                    Amount = remaining,
                    ReferenceNo = string.Empty
                });
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnFinish_Click(object sender, EventArgs e)
        {
            await _presenter.ProcessCheckoutAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1) { BtnQuickCash_Click(btnExact, EventArgs.Empty); return true; }
            if (keyData == Keys.F2) { BtnQuickCash_Click(btn10k, EventArgs.Empty); return true; }
            if (keyData == Keys.F3) { BtnQuickCash_Click(btn20k, EventArgs.Empty); return true; }
            if (keyData == Keys.F4) { BtnQuickCash_Click(btn50k, EventArgs.Empty); return true; }
            if (keyData == Keys.F5) { BtnQuickCash_Click(btn100k, EventArgs.Empty); return true; }
            if (keyData == Keys.F12 || keyData == (Keys.Control | Keys.Enter)) { BtnFinish_Click(this, EventArgs.Empty); return true; }
            if (keyData == Keys.Escape) { BtnCancel_Click(this, EventArgs.Empty); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
