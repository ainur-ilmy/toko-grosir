/* =========================================================================
 * MODULE   : FrmItemPriceInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Presenters;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Views
{
    public partial class FrmItemPriceInput : BaseForm, IItemPriceInputView
    {
        private readonly ItemPriceInputPresenter _presenter;
        private readonly int _itemId;
        private readonly ItemPriceModel _existingPrice;
        private List<ItemUnitModel> _units;
        private List<PriceLevelModel> _levels;

        public FrmItemPriceInput(int itemId, ItemPriceModel existingPrice = null)
        {
            InitializeComponent();
            _itemId = itemId;
            _existingPrice = existingPrice;
            _presenter = new ItemPriceInputPresenter(this);

            this.Load += FrmItemPriceInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmItemPriceInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();

            if (_existingPrice != null)
            {
                if (lblTitle != null) lblTitle.Text = "✏️ EDIT MATRIX HARGA TIERING BARANG";
                SelectedItemUnitId = _existingPrice.ItemUnitId;
                SelectedPriceLevelId = _existingPrice.PriceLevelId;
                MinQty = (decimal)_existingPrice.MinQty;
                UnitPrice = _existingPrice.SellingPriceDisplay;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedItemId => _itemId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedItemUnitId
        {
            get
            {
                if (cmbItemUnit.SelectedIndex >= 0 && _units != null && _units.Count > cmbItemUnit.SelectedIndex)
                {
                    return _units[cmbItemUnit.SelectedIndex].Id ?? 0;
                }
                return 0;
            }
            set
            {
                if (_units != null)
                {
                    int index = _units.FindIndex(u => u.Id == value);
                    if (index >= 0) cmbItemUnit.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPriceLevelId
        {
            get
            {
                if (cmbPriceLevel.SelectedIndex >= 0 && _levels != null && _levels.Count > cmbPriceLevel.SelectedIndex)
                {
                    return _levels[cmbPriceLevel.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_levels != null)
                {
                    int index = _levels.FindIndex(l => l.Id == value);
                    if (index >= 0) cmbPriceLevel.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal MinQty
        {
            get => numMinQty.Value;
            set => numMinQty.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal UnitPrice
        {
            get => numUnitPrice.Value;
            set => numUnitPrice.Value = value;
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
                btnSave.Text = value ? "SAVING..." : "SIMPAN TIER";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemUnitsDataSource(List<ItemUnitModel> units)
        {
            _units = units ?? new List<ItemUnitModel>();
            cmbItemUnit.Items.Clear();
            foreach (var u in _units)
            {
                string label = !string.IsNullOrEmpty(u.UnitNameDisplay) ? u.UnitNameDisplay : u.UnitName;
                if (string.IsNullOrEmpty(label) && u.Unit != null) label = u.Unit.Name;
                cmbItemUnit.Items.Add($"{label} (Faktor: {u.ConversionFactor})");
            }
            if (cmbItemUnit.Items.Count > 0) cmbItemUnit.SelectedIndex = 0;

            if (_existingPrice != null && _units.Count > 0)
            {
                int index = _units.FindIndex(u => (u.Id.HasValue && u.Id.Value == _existingPrice.ItemUnitId) ||
                                                  (u.UnitId > 0 && _existingPrice.ItemUnit != null && u.UnitId == _existingPrice.ItemUnit.UnitId) ||
                                                  (!string.IsNullOrEmpty(u.UnitNameDisplay) && !string.IsNullOrEmpty(_existingPrice.UnitNameDisplay) && u.UnitNameDisplay.Equals(_existingPrice.UnitNameDisplay, StringComparison.OrdinalIgnoreCase)));
                if (index >= 0) cmbItemUnit.SelectedIndex = index;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPriceLevelsDataSource(List<PriceLevelModel> levels)
        {
            _levels = levels ?? new List<PriceLevelModel>();
            cmbPriceLevel.Items.Clear();
            foreach (var l in _levels)
            {
                cmbPriceLevel.Items.Add($"{l.Code} - {l.Name}");
            }
            if (cmbPriceLevel.Items.Count > 0) cmbPriceLevel.SelectedIndex = 0;

            if (_existingPrice != null && _levels.Count > 0)
            {
                int index = _levels.FindIndex(l => l.Id == _existingPrice.PriceLevelId);
                if (index >= 0) cmbPriceLevel.SelectedIndex = index;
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
            await _presenter.SaveItemPriceAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
