/* =========================================================================
 * MODULE   : UcWarehouse
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;
using TokoGrosirDesktop.Modules.Warehouse.Presenters;

namespace TokoGrosirDesktop.Modules.Warehouse.Views
{
    public partial class UcWarehouse : UserControl, IWarehouseView
    {
        private readonly WarehousePresenter _presenter;
        private List<WarehouseModel> _filterWarehouses;
        private List<ItemModel> _cardItems;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<InventoryStockModel> _stockGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<InventoryStockModel> _criticalGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<StockCardModel> _cardGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<StockAdjustmentModel> _adjGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<WarehouseModel> _whGridHelper;

        public UcWarehouse()
        {
            InitializeComponent();
            _presenter = new WarehousePresenter(this);

            this.Load += UcWarehouse_Load;
            SetupGridInventoryStocks();
            SetupGridCriticalStocks();
            SetupGridStockCards();
            SetupGridAdjustments();
            SetupGridWarehouses();

            _stockGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<InventoryStockModel>(dgvInventoryStocks);
            _criticalGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<InventoryStockModel>(dgvCriticalStocks);
            _cardGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<StockCardModel>(dgvStockCards);
            _adjGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<StockAdjustmentModel>(dgvStockAdjustments);
            _whGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<WarehouseModel>(dgvWarehouses);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcWarehouse_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridInventoryStocks
        private void SetupGridInventoryStocks()
        {
            dgvInventoryStocks.AutoGenerateColumns = false;
            dgvInventoryStocks.Columns.Clear();

            dgvInventoryStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemCodeDisplay",
                HeaderText = "Kode Barang",
                Width = 120
            });

            dgvInventoryStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemNameDisplay",
                HeaderText = "Nama Barang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvInventoryStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "WarehouseNameDisplay",
                HeaderText = "Lokasi Gudang",
                Width = 150
            });

            dgvInventoryStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CurrentStockDisplay",
                HeaderText = "Stok Fisik Saat Ini",
                Width = 140
            });

            dgvInventoryStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "BaseUnitName",
                HeaderText = "Satuan Terkecil",
                Width = 120
            });

            dgvInventoryStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status Stok",
                Width = 120
            });
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridCriticalStocks
        private void SetupGridCriticalStocks()
        {
            dgvCriticalStocks.AutoGenerateColumns = false;
            dgvCriticalStocks.Columns.Clear();

            dgvCriticalStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemCodeDisplay",
                HeaderText = "Kode Barang",
                Width = 120
            });

            dgvCriticalStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemNameDisplay",
                HeaderText = "Nama Barang Kritis",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvCriticalStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CurrentStockDisplay",
                HeaderText = "Sisa Stok (Fisik)",
                Width = 140
            });

            dgvCriticalStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MinStock",
                HeaderText = "Batas Min Stock",
                Width = 140
            });

            dgvCriticalStocks.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "BaseUnitName",
                HeaderText = "Satuan",
                Width = 110
            });
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridStockCards
        private void SetupGridStockCards()
        {
            dgvStockCards.AutoGenerateColumns = false;
            dgvStockCards.Columns.Clear();

            dgvStockCards.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LoggedAtDisplay",
                HeaderText = "Waktu",
                Width = 150
            });

            dgvStockCards.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RefNoDisplay",
                HeaderText = "No Ref Mutasi",
                Width = 140
            });

            dgvStockCards.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MovementTypeDisplay",
                HeaderText = "Tipe Mutasi",
                Width = 120
            });

            dgvStockCards.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "QtyDisplay",
                HeaderText = "Qty Mutasi (+/-)",
                Width = 130
            });

            dgvStockCards.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StockAfterDisplay",
                HeaderText = "Saldo Stok Akhir",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridAdjustments
        private void SetupGridAdjustments()
        {
            dgvStockAdjustments.AutoGenerateColumns = false;
            dgvStockAdjustments.Columns.Clear();

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LoggedAtDisplay",
                HeaderText = "Tanggal Opname",
                Width = 150
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AdjustmentNoDisplay",
                HeaderText = "No Opname",
                Width = 130
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "WarehouseName",
                HeaderText = "Gudang",
                Width = 140
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemName",
                HeaderText = "Nama Barang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SystemQty",
                HeaderText = "Qty Sistem",
                Width = 110
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ActualQty",
                HeaderText = "Qty Fisik",
                Width = 110
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DifferenceQty",
                HeaderText = "Selisih Qty",
                Width = 110
            });

            dgvStockAdjustments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Reason",
                HeaderText = "Alasan",
                Width = 160
            });
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridWarehouses
        private void SetupGridWarehouses()
        {
            dgvWarehouses.AutoGenerateColumns = false;
            dgvWarehouses.Columns.Clear();

            dgvWarehouses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Gudang",
                Width = 140
            });

            dgvWarehouses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Gudang",
                Width = 240
            });

            dgvWarehouses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Address",
                HeaderText = "Alamat / Lokasi",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvWarehouses.CellDoubleClick += DgvWarehouses_CellDoubleClick;
        }

        // Fungsi pengendali logika DgvWarehouses_CellDoubleClick
        private void DgvWarehouses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnEditWarehouse_Click(sender, e);
            }
        }

        // Fungsi pengendali logika GetSelectedWarehouse
        public WarehouseModel GetSelectedWarehouse()
        {
            if (dgvWarehouses.CurrentRow != null && dgvWarehouses.CurrentRow.DataBoundItem is WarehouseModel item)
            {
                return item;
            }
            return null;
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (tabControlMain.SelectedTab == tabWarehouses)
            {
                if (keyData == Keys.F2)
                {
                    BtnCreateWarehouse_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F4)
                {
                    BtnEditWarehouse_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F8)
                {
                    BtnDeleteWarehouse_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StockSearchKeyword => txtSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedWarehouseFilterId
        {
            get
            {
                if (cmbWarehouseFilter.SelectedIndex > 0 && _filterWarehouses != null)
                {
                    return _filterWarehouses[cmbWarehouseFilter.SelectedIndex - 1].Id;
                }
                return null;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedCardItemId
        {
            get
            {
                if (cmbCardItems.SelectedIndex >= 0 && _cardItems != null && _cardItems.Count > cmbCardItems.SelectedIndex)
                {
                    return _cardItems[cmbCardItems.SelectedIndex].Id;
                }
                return null;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnSearch.Enabled;
            set
            {
                btnSearch.Enabled = !value;
                btnCreateAdjustment.Enabled = !value;
                btnCreateWarehouse.Enabled = !value;
                btnEditWarehouse.Enabled = !value;
                btnDeleteWarehouse.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetWarehousesDataSource(List<WarehouseModel> warehouses)
        {
            if (_whGridHelper != null) _whGridHelper.SetData(warehouses);
            else { dgvWarehouses.DataSource = null; dgvWarehouses.DataSource = warehouses; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetWarehousesFilterDataSource(List<WarehouseModel> warehouses)
        {
            _filterWarehouses = warehouses ?? new List<WarehouseModel>();
            cmbWarehouseFilter.Items.Clear();
            cmbWarehouseFilter.Items.Add("-- Semua Gudang --");
            foreach (var w in _filterWarehouses)
            {
                cmbWarehouseFilter.Items.Add(w.Name);
            }
            cmbWarehouseFilter.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetInventoryStocksDataSource(List<InventoryStockModel> stocks)
        {
            if (_stockGridHelper != null) _stockGridHelper.SetData(stocks);
            else { dgvInventoryStocks.DataSource = null; dgvInventoryStocks.DataSource = stocks; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCriticalStocksDataSource(List<InventoryStockModel> stocks)
        {
            if (_criticalGridHelper != null) _criticalGridHelper.SetData(stocks);
            else { dgvCriticalStocks.DataSource = null; dgvCriticalStocks.DataSource = stocks; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsComboDataSource(List<ItemModel> items)
        {
            _cardItems = items ?? new List<ItemModel>();
            cmbCardItems.Items.Clear();
            foreach (var i in _cardItems)
            {
                cmbCardItems.Items.Add($"{i.Code} - {i.Name}");
            }
            if (cmbCardItems.Items.Count > 0) cmbCardItems.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetStockCardsDataSource(List<StockCardModel> cards)
        {
            if (_cardGridHelper != null) _cardGridHelper.SetData(cards);
            else { dgvStockCards.DataSource = null; dgvStockCards.DataSource = cards; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetStockAdjustmentsDataSource(List<StockAdjustmentModel> adjustments)
        {
            if (_adjGridHelper != null) _adjGridHelper.SetData(adjustments);
            else { dgvStockAdjustments.DataSource = null; dgvStockAdjustments.DataSource = adjustments; }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadInventoryStocksAsync();
        }

        // Fungsi pengendali logika CmbCardItems_SelectedIndexChanged
        private async void CmbCardItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            await _presenter.LoadStockCardsAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateAdjustment_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmStockAdjustmentInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadInventoryStocksAsync();
                    await _presenter.LoadCriticalStocksAsync();
                    await _presenter.LoadStockAdjustmentsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateWarehouse_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmWarehouseInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadWarehousesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditWarehouse_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedWarehouse();
            if (selected == null)
            {
                ShowMessage("Silakan pilih data gudang di tabel terlebih dahulu.", "Peringatan", false);
                return;
            }
            using (var frm = new FrmWarehouseInput(selected))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadWarehousesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteWarehouse_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedWarehouse();
            if (selected == null)
            {
                ShowMessage("Silakan pilih data gudang di tabel terlebih dahulu.", "Peringatan", false);
                return;
            }
            var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus lokasi gudang '{selected.Name}'?",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                await _presenter.DeleteWarehouseAsync(selected.Id);
            }
        }

        // Fungsi pengendali logika DgvWarehouses_CellContentClick
        private async void DgvWarehouses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var wh = (WarehouseModel)dgvWarehouses.Rows[e.RowIndex].DataBoundItem;
                if (dgvWarehouses.Columns[e.ColumnIndex].Name == "ColEditWh")
                {
                    using (var frm = new FrmWarehouseInput(wh))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            await _presenter.LoadWarehousesAsync();
                        }
                    }
                }
                else if (dgvWarehouses.Columns[e.ColumnIndex].Name == "ColDelWh")
                {
                    var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus lokasi gudang '{wh.Name}'?",
                        "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        await _presenter.DeleteWarehouseAsync(wh.Id);
                    }
                }
            }
        }
    }
}
