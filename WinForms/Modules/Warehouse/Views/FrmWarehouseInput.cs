/* =========================================================================
 * MODULE   : FrmWarehouseInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Warehouse.Models;
using TokoGrosirDesktop.Modules.Warehouse.Presenters;

namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    public partial class FrmWarehouseInput : BaseForm, IWarehouseInputView
    {
        private readonly WarehouseInputPresenter _presenter;
        private readonly WarehouseModel _warehouse;
        private readonly int? _warehouseId;

        public FrmWarehouseInput(WarehouseModel warehouse = null)
        {
            InitializeComponent();
            _warehouse = warehouse;
            _warehouseId = warehouse?.Id;
            _presenter = new WarehouseInputPresenter(this);

            this.Load += FrmWarehouseInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmWarehouseInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public WarehouseModel WarehouseToEdit => _warehouse;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? WarehouseId => _warehouseId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string WarehouseCode
        {
            get => txtCode.Text;
            set => txtCode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string WarehouseName
        {
            get => txtName.Text;
            set => txtName.Text = value;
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
        public bool IsEditMode
        {
            set
            {
                txtCode.Enabled = true;
                lblTitle.Text = value ? "Edit Lokasi Gudang" : "Tambah Lokasi Gudang Baru";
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
            await _presenter.SaveWarehouseAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
