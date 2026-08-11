/* =========================================================================
 * MODULE   : FrmStockAdjustmentInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;
using TokoGrosirDesktop.Modules.Warehouse.Presenters;

namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    public partial class FrmStockAdjustmentInput : BaseForm, IStockAdjustmentInputView
    {
        private readonly StockAdjustmentInputPresenter _presenter;
        private List<WarehouseModel> _warehouses;
        private List<ItemModel> _items;

        public FrmStockAdjustmentInput()
        {
            InitializeComponent();
            _presenter = new StockAdjustmentInputPresenter(this);

            this.Load += FrmStockAdjustmentInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmStockAdjustmentInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedWarehouseId
        {
            get
            {
                if (cmbWarehouse.SelectedIndex >= 0 && _warehouses != null && _warehouses.Count > cmbWarehouse.SelectedIndex)
                {
                    return _warehouses[cmbWarehouse.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_warehouses != null)
                {
                    int index = _warehouses.FindIndex(w => w.Id == value);
                    if (index >= 0) cmbWarehouse.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedItemId
        {
            get
            {
                if (cmbItem.SelectedIndex >= 0 && _items != null && _items.Count > cmbItem.SelectedIndex)
                {
                    return _items[cmbItem.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_items != null)
                {
                    int index = _items.FindIndex(i => i.Id == value);
                    if (index >= 0) cmbItem.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal ActualQty
        {
            get => numActualQty.Value;
            set => numActualQty.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Reason
        {
            get => txtReason.Text;
            set => txtReason.Text = value;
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
                btnSave.Text = value ? "SAVING..." : "SIMPAN OPNAME";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetWarehousesDataSource(List<WarehouseModel> warehouses)
        {
            _warehouses = warehouses ?? new List<WarehouseModel>();
            cmbWarehouse.Items.Clear();
            foreach (var w in _warehouses)
            {
                cmbWarehouse.Items.Add($"{w.Code} - {w.Name}");
            }
            if (cmbWarehouse.Items.Count > 0) cmbWarehouse.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsDataSource(List<ItemModel> items)
        {
            _items = items ?? new List<ItemModel>();
            cmbItem.Items.Clear();
            foreach (var i in _items)
            {
                cmbItem.Items.Add($"{i.Code} - {i.Name}");
            }
            if (cmbItem.Items.Count > 0) cmbItem.SelectedIndex = 0;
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
            await _presenter.SaveAdjustmentAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
