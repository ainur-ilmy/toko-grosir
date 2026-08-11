/* =========================================================================
 * MODULE   : FrmPayReceivable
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
    public partial class FrmPayReceivable : BaseForm
    {
        private readonly CustomerReceivableModel _receivable;
        private readonly SalesPresenter _presenter;

        public FrmPayReceivable(CustomerReceivableModel receivable, SalesPresenter presenter)
        {
            InitializeComponent();
            _receivable = receivable ?? throw new ArgumentNullException(nameof(receivable));
            _presenter = presenter ?? throw new ArgumentNullException(nameof(presenter));

            this.Load += FrmPayReceivable_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmPayReceivable_Load(object sender, EventArgs e)
        {
            txtCustomer.Text = _receivable.CustomerNameDisplay;
            txtSaleNo.Text = _receivable.SaleNoDisplay;
            txtTotalAmount.Text = _receivable.FormattedTotal;
            txtRemainingAmount.Text = _receivable.FormattedRemaining;

            numPayAmount.Value = _receivable.RemainingAmount;

            await InitPaymentMethodsAsync();
        }

        private async System.Threading.Tasks.Task InitPaymentMethodsAsync()
        {
            cmbPaymentMethod.Items.Clear();
            var methods = await _presenter.GetPaymentMethodsAsync();

            if (methods != null && methods.Count > 0)
            {
                foreach (var m in methods)
                {
                    if (m.Code != "TEMPO" && m.IsActive)
                    {
                        cmbPaymentMethod.Items.Add(new PaymentMethodItem { Id = m.Id, Name = $"{m.Name} ({m.Code})" });
                    }
                }
            }

            if (cmbPaymentMethod.Items.Count == 0)
            {
                cmbPaymentMethod.Items.Add(new PaymentMethodItem { Id = 1, Name = "💵 Tunai / Cash (CASH)" });
            }

            cmbPaymentMethod.SelectedIndex = 0;
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (numPayAmount.Value <= 0)
            {
                ShowMessage("Jumlah pembayaran harus lebih besar dari 0.", "Peringatan", false);
                return;
            }

            if (numPayAmount.Value > _receivable.RemainingAmount)
            {
                ShowMessage($"Jumlah pembayaran (Rp {numPayAmount.Value:N0}) melebihi sisa piutang ({_receivable.FormattedRemaining}).", "Peringatan", false);
                return;
            }

            var selectedMethod = cmbPaymentMethod.SelectedItem as PaymentMethodItem;
            int methodId = selectedMethod?.Id ?? 1;

            var req = new ReceivablePaymentRequest
            {
                Amount = numPayAmount.Value,
                PaymentMethodId = methodId,
                Notes = txtNotes.Text.Trim()
            };

            IsLoading = true;
            bool success = await _presenter.PayReceivableAsync(_receivable.Id, req);
            IsLoading = false;

            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private class PaymentMethodItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            // Fungsi pengendali logika ToString
            public override string ToString() => Name;
        }
    }
}
