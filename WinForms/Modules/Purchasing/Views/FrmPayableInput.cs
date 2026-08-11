/* =========================================================================
 * MODULE   : FrmPayableInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Purchasing.Presenters;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public partial class FrmPayableInput : BaseForm, IPayableInputView
    {
        private readonly PayableInputPresenter _presenter;
        private readonly int _payableId;

        public FrmPayableInput(int payableId, string invoiceNo, string supplierName, decimal remainingAmount)
        {
            InitializeComponent();
            _payableId = payableId;
            _presenter = new PayableInputPresenter(this);

            txtInvoiceNo.Text = invoiceNo;
            txtSupplierName.Text = supplierName;

            numRemaining.Maximum = 999999999999m;
            numPayAmount.Maximum = 999999999999m;

            if (remainingAmount > numRemaining.Maximum) numRemaining.Maximum = remainingAmount * 2m;
            if (remainingAmount > numPayAmount.Maximum) numPayAmount.Maximum = remainingAmount * 2m;

            numRemaining.Value = Math.Max(0m, Math.Min(numRemaining.Maximum, remainingAmount));
            numPayAmount.Value = Math.Max(0m, Math.Min(numPayAmount.Maximum, remainingAmount));
            cmbMethod.SelectedIndex = 0;

            this.Load += FrmPayableInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmPayableInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PayableId => _payableId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InvoiceNo
        {
            set => txtInvoiceNo.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SupplierName
        {
            set => txtSupplierName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal RemainingAmount
        {
            set
            {
                if (value > numRemaining.Maximum) numRemaining.Maximum = value * 2m;
                numRemaining.Value = Math.Max(0m, Math.Min(numRemaining.Maximum, value));
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal PayAmount
        {
            get => numPayAmount.Value;
            set
            {
                if (value > numPayAmount.Maximum) numPayAmount.Maximum = value * 2m;
                numPayAmount.Value = Math.Max(0m, Math.Min(numPayAmount.Maximum, value));
            }
        }

        private System.Collections.Generic.List<TokoGrosirDesktop.Modules.Purchasing.Models.PaymentMethodModel> _paymentMethods;

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPaymentMethodsDataSource(System.Collections.Generic.List<TokoGrosirDesktop.Modules.Purchasing.Models.PaymentMethodModel> methods)
        {
            _paymentMethods = methods ?? new System.Collections.Generic.List<TokoGrosirDesktop.Modules.Purchasing.Models.PaymentMethodModel>();
            if (_paymentMethods.Count > 0)
            {
                cmbMethod.Items.Clear();
                foreach (var m in _paymentMethods)
                {
                    cmbMethod.Items.Add($"{m.Code} - {m.Name}");
                }
                cmbMethod.SelectedIndex = 0;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPaymentMethodId
        {
            get
            {
                if (_paymentMethods != null && cmbMethod.SelectedIndex >= 0 && cmbMethod.SelectedIndex < _paymentMethods.Count)
                {
                    return _paymentMethods[cmbMethod.SelectedIndex].Id;
                }
                return 1;
            }
            set
            {
                if (_paymentMethods != null)
                {
                    int index = _paymentMethods.FindIndex(m => m.Id == value);
                    if (index >= 0) cmbMethod.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PaymentMethod
        {
            get => cmbMethod.SelectedItem?.ToString() ?? "CASH";
            set => cmbMethod.SelectedItem = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes
        {
            get => txtNotes.Text;
            set => txtNotes.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool IsLoading
        {
            set
            {
                base.IsLoading = value;
                btnSave.Enabled = !value;
                btnCancel.Enabled = !value;
                btnSave.Text = value ? "SAVING..." : "BAYAR UTANG";
            }
        }

        // Fungsi pengendali logika CloseView
        public void CloseView(bool isSuccess)
        {
            this.DialogResult = isSuccess ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            await _presenter.ProcessPaymentAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
