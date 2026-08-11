/* =========================================================================
 * MODULE   : FrmSupplierInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Presenters;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    public partial class FrmSupplierInput : BaseForm, ISupplierInputView
    {
        private readonly SupplierInputPresenter _presenter;
        private readonly int? _supplierId;

        public FrmSupplierInput(int? supplierId = null)
        {
            InitializeComponent();
            _supplierId = supplierId;
            _presenter = new SupplierInputPresenter(this);

            this.Load += FrmSupplierInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmSupplierInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SupplierId => _supplierId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SupplierCode
        {
            get => txtCode.Text;
            set => txtCode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SupplierName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Phone
        {
            get => txtPhone.Text;
            set => txtPhone.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Address
        {
            get => txtAddress.Text;
            set => txtAddress.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ContactPerson
        {
            get => txtContactPerson.Text;
            set => txtContactPerson.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode
        {
            set
            {
                lblTitle.Text = value ? "Edit Data Supplier" : "Tambah Supplier Baru";
                btnDelete.Visible = value;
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
                btnDelete.Enabled = !value;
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
            await _presenter.SaveSupplierAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_supplierId.HasValue)
            {
                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus supplier '{txtName.Text}'?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _presenter.DeleteSupplierAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S) || keyData == Keys.F10)
            {
                BtnSave_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F8)
            {
                if (btnDelete.Visible && btnDelete.Enabled)
                {
                    BtnDelete_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            if (keyData == Keys.Escape)
            {
                BtnCancel_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
