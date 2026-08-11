/* =========================================================================
 * MODULE   : FrmUnitInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Presenters;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    public partial class FrmUnitInput : BaseForm, IUnitInputView
    {
        private readonly UnitInputPresenter _presenter;
        private readonly int? _unitId;

        public FrmUnitInput(int? unitId = null)
        {
            InitializeComponent();
            _unitId = unitId;
            _presenter = new UnitInputPresenter(this);

            this.Load += FrmUnitInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmUnitInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? UnitId => _unitId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UnitName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UnitDescription
        {
            get => txtDescription.Text;
            set => txtDescription.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode
        {
            set
            {
                lblTitle.Text = value ? "Edit Satuan Kemasan" : "Tambah Satuan Kemasan";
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
                btnSave.Text = value ? "SAVING..." : "[Ctrl+S] 💾 SIMPAN";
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
            await _presenter.SaveUnitAsync();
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
            if (keyData == Keys.Escape)
            {
                BtnCancel_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
