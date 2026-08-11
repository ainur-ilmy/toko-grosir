/* =========================================================================
 * MODULE   : FrmReceivablePaymentInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.SalesCredit.Presenters;
using TokoGrosirDesktop.Modules.SystemSettings.Models;

namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    public partial class FrmReceivablePaymentInput : BaseForm, IReceivablePaymentInputView
    {
        private readonly ReceivablePaymentInputPresenter _presenter;
        private readonly int _receivableId;
        private List<PaymentMethodModel> _paymentMethods;

        public FrmReceivablePaymentInput(int receivableId, string invoiceNo, string customerName, decimal remainingAmount)
        {
            InitializeComponent();
            _receivableId = receivableId;
            _presenter = new ReceivablePaymentInputPresenter(this);

            txtInvoiceNo.Text = invoiceNo;
            txtCustomerName.Text = customerName;
            numRemaining.Value = remainingAmount;
            numPayAmount.Value = remainingAmount;

            this.Load += FrmReceivablePaymentInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmReceivablePaymentInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ReceivableId => _receivableId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InvoiceNo
        {
            set => txtInvoiceNo.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CustomerName
        {
            set => txtCustomerName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal RemainingAmount
        {
            set => numRemaining.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal PayAmount
        {
            get => numPayAmount.Value;
            set => numPayAmount.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPaymentMethodId
        {
            get
            {
                if (cmbMethod.SelectedIndex >= 0 && _paymentMethods != null && _paymentMethods.Count > cmbMethod.SelectedIndex)
                {
                    return _paymentMethods[cmbMethod.SelectedIndex].Id;
                }
                return 0;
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
                btnSave.Text = value ? "SAVING..." : "BAYAR PIUTANG";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPaymentMethodsDataSource(List<PaymentMethodModel> methods)
        {
            _paymentMethods = methods ?? new List<PaymentMethodModel>();
            cmbMethod.Items.Clear();
            foreach (var m in _paymentMethods)
            {
                cmbMethod.Items.Add($"{m.Code} - {m.Name}");
            }
            if (cmbMethod.Items.Count > 0) cmbMethod.SelectedIndex = 0;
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
