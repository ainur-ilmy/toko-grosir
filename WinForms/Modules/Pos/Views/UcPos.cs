/* =========================================================================
 * MODULE   : UcPos
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.Pos.Presenters;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Pos.Views
{
    public partial class UcPos : UserControl, IPosView
    {
        private readonly PosPresenter _presenter;
        private List<CustomerModel> _customers;
        private List<WarehouseModel> _warehouses;
        private readonly BindingList<PosCartItemModel> _cartList = new BindingList<PosCartItemModel>();
        private bool _isUpdatingCart = false;

        public UcPos()
        {
            InitializeComponent();
            _presenter = new PosPresenter(this);

            this.Load += UcPos_Load;
            SetupGridCart();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcPos_Load(object sender, EventArgs e)
        {
            try
            {
                await _presenter.InitializeAsync();
                txtBarcode?.Focus();
            }
            catch (Exception ex)
            {
                ShowMessage($"Gagal memuat data Kasir POS: {ex.Message}", "Error Modul POS", true);
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridCart
        private void SetupGridCart()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.DataSource = _cartList;
            dgvCart.Columns.Clear();
            dgvCart.EditingControlShowing += DgvCart_EditingControlShowing;
            dgvCart.DataError += (s, e) => { e.Cancel = true; e.ThrowException = false; };

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Barang",
                Width = 120,
                ReadOnly = true
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Barang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });

            var colPriceLevel = new DataGridViewComboBoxColumn
            {
                Name = "ColPriceLevelName",
                DataPropertyName = "PriceLevelName",
                HeaderText = "Level Harga ✏️",
                Width = 115,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            };
            colPriceLevel.Items.AddRange(new object[] { "ECER", "GROSIR", "PARTAI" });
            dgvCart.Columns.Add(colPriceLevel);

            var colUnit = new DataGridViewComboBoxColumn
            {
                Name = "ColUnitName",
                DataPropertyName = "UnitName",
                HeaderText = "Satuan ✏️",
                Width = 110,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            };
            colUnit.Items.AddRange(new object[] { "PCS", "PACK", "DUS", "BTL", "KARUNG", "BOX", "BAL", "SLOP", "KG", "GRAM", "LITER", "BUNGKUS", "RENTENG", "PAX", "KTK", "SASET" });
            dgvCart.Columns.Add(colUnit);

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Qty",
                HeaderText = "Qty Belanja ✏️",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Harga Satuan ✏️",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DiscountAmount",
                HeaderText = "Diskon (Rp) ✏️",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SubTotal",
                HeaderText = "SubTotal (Rp)",
                Width = 140,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            var btnDel = new DataGridViewButtonColumn
            {
                Name = "ColDeleteCart",
                HeaderText = "Hapus",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvCart.Columns.Add(btnDel);

            dgvCart.CellFormatting += DgvCart_CellFormatting;
            _cartList.ListChanged += (s, e) => UpdateTotalLabel();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BarcodeScanInput
        {
            get => txtBarcode.Text;
            set => txtBarcode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedCustomerId
        {
            get
            {
                if (cmbCustomer.SelectedIndex > 0 && _customers != null && (cmbCustomer.SelectedIndex - 1) < _customers.Count)
                {
                    return _customers[cmbCustomer.SelectedIndex - 1].Id;
                }
                return 0; // 0 = Pelanggan Umum / Eceran (Tanpa Diskon)
            }
            set
            {
                if (value == 0)
                {
                    if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
                }
                else if (_customers != null)
                {
                    int index = _customers.FindIndex(c => c.Id == value);
                    if (index >= 0 && (index + 1) < cmbCustomer.Items.Count)
                    {
                        cmbCustomer.SelectedIndex = index + 1;
                    }
                }
            }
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
        public List<PosCartItemModel> CartItems => new List<PosCartItemModel>(_cartList);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal GrandTotal => _cartList.Sum(c => c.SubTotal);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnScan.Enabled;
            set
            {
                btnScan.Enabled = !value;
                btnSearchItem.Enabled = !value;
                btnCheckout.Enabled = !value;
                btnClearCart.Enabled = !value;
            }
        }

        // Fungsi pengendali logika AddOrUpdateCartItem
        public void AddOrUpdateCartItem(PosCartItemModel newItem)
        {
            var existing = _cartList.FirstOrDefault(c => (newItem.ItemUnitId > 0 && c.ItemUnitId == newItem.ItemUnitId) || (c.Code == newItem.Code && c.UnitName == newItem.UnitName));
            if (existing != null)
            {
                existing.Qty += 1;
            }
            else
            {
                _cartList.Add(newItem);
            }
            UpdateCartGrid();
        }

        // Fungsi pengendali logika DgvCart_CellFormatting
        private void DgvCart_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvCart.Rows.Count && dgvCart.Rows[e.RowIndex].DataBoundItem is PosCartItemModel cartItem)
            {
                var colName = dgvCart.Columns[e.ColumnIndex].Name;

                if (colName == "ColPriceLevelName" && dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell comboLevelCell)
                {
                    var availableLevels = cartItem.GetAvailablePriceLevelNames();
                    foreach (var lvl in availableLevels)
                    {
                        if (!comboLevelCell.Items.Contains(lvl)) comboLevelCell.Items.Add(lvl);
                    }
                    if (!string.IsNullOrEmpty(cartItem.PriceLevelName) && !comboLevelCell.Items.Contains(cartItem.PriceLevelName))
                    {
                        comboLevelCell.Items.Add(cartItem.PriceLevelName);
                    }
                }
                else if (colName == "ColUnitName" && dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell comboUnitCell)
                {
                    var availableUnits = cartItem.GetAvailableUnitsForPriceLevel(cartItem.PriceLevelName);
                    foreach (var uName in availableUnits)
                    {
                        if (!string.IsNullOrEmpty(uName) && !comboUnitCell.Items.Contains(uName)) comboUnitCell.Items.Add(uName);
                    }
                    if (!string.IsNullOrEmpty(cartItem.UnitName) && !comboUnitCell.Items.Contains(cartItem.UnitName))
                    {
                        comboUnitCell.Items.Add(cartItem.UnitName);
                    }
                }
            }
        }

        // Fungsi pengendali logika PopulateRowUnitComboBoxes
        private void PopulateRowUnitComboBoxes()
        {
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.DataBoundItem is PosCartItemModel cartItem)
                {
                    if (row.Cells["ColPriceLevelName"] is DataGridViewComboBoxCell comboLevelCell)
                    {
                        comboLevelCell.Items.Clear();
                        var availableLevels = cartItem.GetAvailablePriceLevelNames();
                        foreach (var lvl in availableLevels) comboLevelCell.Items.Add(lvl);
                        if (!string.IsNullOrEmpty(cartItem.PriceLevelName) && !comboLevelCell.Items.Contains(cartItem.PriceLevelName))
                        {
                            comboLevelCell.Items.Add(cartItem.PriceLevelName);
                        }
                    }

                    if (row.Cells["ColUnitName"] is DataGridViewComboBoxCell comboUnitCell)
                    {
                        comboUnitCell.Items.Clear();
                        var availableUnits = cartItem.GetAvailableUnitsForPriceLevel(cartItem.PriceLevelName);
                        foreach (var uName in availableUnits) comboUnitCell.Items.Add(uName);
                        if (!string.IsNullOrEmpty(cartItem.UnitName) && !comboUnitCell.Items.Contains(cartItem.UnitName))
                        {
                            comboUnitCell.Items.Add(cartItem.UnitName);
                        }
                    }
                }
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCustomersDataSource(List<CustomerModel> customers)
        {
            _customers = customers ?? new List<CustomerModel>();
            cmbCustomer.Items.Clear();
            cmbCustomer.Items.Add("👤 Pelanggan Umum / Eceran (Tanpa Diskon)");

            foreach (var c in _customers)
            {
                cmbCustomer.Items.Add($"{c.Code} - {c.Name}");
            }
            cmbCustomer.SelectedIndex = 0; // Default to Pelanggan Umum
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetWarehousesDataSource(List<WarehouseModel> warehouses)
        {
            _warehouses = warehouses ?? new List<WarehouseModel>();
            cmbWarehouse.Items.Clear();
            foreach (var w in _warehouses)
            {
                string label = !string.IsNullOrEmpty(w.Code) ? $"{w.Code} - {w.Name}" : w.Name;
                cmbWarehouse.Items.Add(label);
            }
            if (cmbWarehouse.Items.Count > 0) cmbWarehouse.SelectedIndex = 0;
        }

        // Memperbarui perubahan data CartGrid yang telah disunting pengguna
        public void UpdateCartGrid()
        {
            if (_isUpdatingCart) return;
            try
            {
                _isUpdatingCart = true;
                dgvCart.Refresh();
                UpdateTotalLabel();
            }
            finally
            {
                _isUpdatingCart = false;
            }
        }

        // Fungsi pengendali logika ClearCart
        public void ClearCart()
        {
            _cartList.Clear();
            UpdateTotalLabel();
        }

        // Memperbarui perubahan data TotalLabel yang telah disunting pengguna
        private void UpdateTotalLabel()
        {
            lblTotalValue.Text = $"Rp {GrandTotal:N0}";
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnScan_Click(object sender, EventArgs e)
        {
            await _presenter.ScanBarcodeAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSearchItem_Click(object sender, EventArgs e)
        {
            string keyword = txtBarcode.Text?.Trim() ?? "";
            using (var frm = new FrmItemSearch(keyword))
            {
                if (frm.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(frm.SelectedBarcodeOrCode))
                {
                    txtBarcode.Text = frm.SelectedBarcodeOrCode;
                    await _presenter.ScanBarcodeAsync();
                }
            }
        }

        // Fungsi pengendali logika TxtBarcode_KeyDown
        private async void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await _presenter.ScanBarcodeAsync();
            }
            else if (e.KeyCode == Keys.F3)
            {
                e.SuppressKeyPress = true;
                BtnSearchItem_Click(this, EventArgs.Empty);
            }
        }

        // Fungsi pengendali logika CmbCustomer_SelectedIndexChanged
        private async void CmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            await _presenter.RecalculatePricesAsync();
        }

        // Fungsi pengendali logika DgvCart_CellContentClick
        private void DgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "ColDeleteCart")
            {
                _cartList.RemoveAt(e.RowIndex);
            }
        }

        // Fungsi pengendali logika DgvCart_CellValueChanged
        private async void DgvCart_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isUpdatingCart) return;
            if (e.RowIndex >= 0 && dgvCart.Rows[e.RowIndex].DataBoundItem is PosCartItemModel cartItem)
            {
                string colName = dgvCart.Columns[e.ColumnIndex].DataPropertyName;
                if (colName == "Qty")
                {
                    await _presenter.OnCartItemQtyChangedAsync(cartItem);
                }
                else
                {
                    UpdateTotalLabel();
                }
            }
        }

        // Fungsi pengendali logika DgvCart_EditingControlShowing
        private void DgvCart_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvCart.CurrentCell == null || dgvCart.CurrentRow == null || !(dgvCart.CurrentRow.DataBoundItem is PosCartItemModel cartItem)) return;

            string colName = dgvCart.Columns[dgvCart.CurrentCell.ColumnIndex].Name;

            if (colName == "ColPriceLevelName" && e.Control is ComboBox comboLevel)
            {
                comboLevel.SelectedIndexChanged -= ComboLevel_SelectedIndexChanged;
                comboLevel.Items.Clear();

                var availableLevels = cartItem.GetAvailablePriceLevelNames();
                foreach (var lvl in availableLevels)
                {
                    comboLevel.Items.Add(lvl);
                }

                if (comboLevel.Items.Contains(cartItem.PriceLevelName))
                {
                    comboLevel.SelectedItem = cartItem.PriceLevelName;
                }
                else if (comboLevel.Items.Count > 0)
                {
                    comboLevel.SelectedIndex = 0;
                }

                comboLevel.SelectedIndexChanged += ComboLevel_SelectedIndexChanged;
            }
            else if (colName == "ColUnitName" && e.Control is ComboBox comboUnit)
            {
                comboUnit.SelectedIndexChanged -= ComboUnit_SelectedIndexChanged;
                comboUnit.Items.Clear();

                var availableUnits = cartItem.GetAvailableUnitsForPriceLevel(cartItem.PriceLevelName);
                foreach (var u in availableUnits)
                {
                    comboUnit.Items.Add(u);
                }

                if (comboUnit.Items.Contains(cartItem.UnitName))
                {
                    comboUnit.SelectedItem = cartItem.UnitName;
                }
                else if (comboUnit.Items.Count > 0)
                {
                    comboUnit.SelectedIndex = 0;
                }

                comboUnit.SelectedIndexChanged += ComboUnit_SelectedIndexChanged;
            }

            if (e.Control is TextBox txtCell)
            {
                txtCell.TextChanged -= TxtCell_TextChanged;
                txtCell.TextChanged += TxtCell_TextChanged;
            }
        }

        // Fungsi pengendali logika TxtCell_TextChanged
        private void TxtCell_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingCart) return;
            if (sender is TextBox txt && dgvCart.CurrentCell != null && dgvCart.CurrentRow != null && dgvCart.CurrentRow.DataBoundItem is PosCartItemModel cartItem)
            {
                string propName = dgvCart.Columns[dgvCart.CurrentCell.ColumnIndex].DataPropertyName;
                string text = txt.Text?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    text = "0";
                }

                if (decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out decimal val) ||
                    decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out val))
                {
                    if (propName == "Qty")
                    {
                        cartItem.Qty = val;
                        cartItem.ApplyPriceTiering(false);
                    }
                    else if (propName == "UnitPrice")
                    {
                        cartItem.UnitPrice = val;
                    }
                    else if (propName == "DiscountAmount")
                    {
                        cartItem.DiscountAmount = val;
                    }

                    UpdateTotalLabel();
                    if (dgvCart.CurrentRow != null)
                    {
                        dgvCart.InvalidateRow(dgvCart.CurrentRow.Index);
                    }
                }
            }
        }

        // Fungsi pengendali logika ComboUnit_SelectedIndexChanged
        private async void ComboUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox combo && combo.SelectedItem != null && dgvCart.CurrentRow != null && dgvCart.CurrentRow.DataBoundItem is PosCartItemModel cartItem)
            {
                string selectedUnitName = combo.SelectedItem.ToString();
                if (selectedUnitName != cartItem.UnitName)
                {
                    await _presenter.ChangeItemUnitAsync(cartItem, selectedUnitName);
                }
            }
        }

        // Fungsi pengendali logika ComboLevel_SelectedIndexChanged
        private async void ComboLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox combo && combo.SelectedItem != null && dgvCart.CurrentRow != null && dgvCart.CurrentRow.DataBoundItem is PosCartItemModel cartItem)
            {
                string selectedLevelName = combo.SelectedItem.ToString();
                if (selectedLevelName != cartItem.PriceLevelName)
                {
                    await _presenter.ChangePriceLevelAsync(cartItem, selectedLevelName);
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnClearCart_Click(object sender, EventArgs e)
        {
            if (_cartList.Count > 0)
            {
                var confirm = MessageBox.Show("Apakah Anda yakin ingin mengosongkan keranjang belanja kasir?",
                    "Batal Kasir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    ClearCart();
                }
            }
        }

        // Memproses transaksi pembayaran kasir POS, menyimpan nota faktur, dan mengurangi stok gudang
        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (_cartList.Count == 0)
            {
                ShowMessage("Keranjang belanja kasir masih kosong.", "Peringatan", false);
                return;
            }

            if (SelectedWarehouseId <= 0)
            {
                ShowMessage("Gudang harus dipilih terlebih dahulu.", "Peringatan", false);
                return;
            }

            using (var frm = new FrmPosPayment(SelectedCustomerId, SelectedWarehouseId, CartItems, GrandTotal))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ClearCart();
                }
            }
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F3)
            {
                BtnSearchItem_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F12)
            {
                BtnCheckout_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F8)
            {
                BtnClearCart_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
