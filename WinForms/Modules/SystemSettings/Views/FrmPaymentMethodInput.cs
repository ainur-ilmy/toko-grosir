/* =========================================================================
 * MODULE   : FrmPaymentMethodInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.SystemSettings.Presenters;

namespace TokoGrosirDesktop.Modules.SystemSettings.Views
{
    public partial class FrmPaymentMethodInput : BaseForm, IPaymentMethodInputView
    {
        private readonly PaymentMethodInputPresenter _presenter;
        private readonly int? _paymentMethodId;

        public FrmPaymentMethodInput(int? paymentMethodId = null)
        {
            InitializeComponent();
            _paymentMethodId = paymentMethodId;
            _presenter = new PaymentMethodInputPresenter(this);

            this.Load += FrmPaymentMethodInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmPaymentMethodInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? PaymentMethodId => _paymentMethodId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MethodCode
        {
            get => txtCode.Text;
            set => txtCode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MethodName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsActive
        {
            get => chkIsActive.Checked;
            set => chkIsActive.Checked = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RequiresReference
        {
            get => chkRequiresRef.Checked;
            set => chkRequiresRef.Checked = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode
        {
            set
            {
                txtCode.Enabled = !value;
                lblTitle.Text = value ? "Edit Metode Pembayaran" : "Tambah Metode Pembayaran";
            }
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
                btnSave.Text = value ? "SAVING..." : "SIMPAN";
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
            await _presenter.SavePaymentMethodAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
